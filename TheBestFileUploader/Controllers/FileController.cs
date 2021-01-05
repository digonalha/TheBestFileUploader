using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using TheBestFileUploader.Models;

namespace TheBestFileUploader.Controllers
{
    public class FileController : Controller
    {
        const string TEMP_PATH = @"D:\repos\TheBestFileUploader\TheBestFileUploader\temp\";

        private readonly ILogger<FileController> _logger;

        public FileController(ILogger<FileController> logger) => _logger = logger;

        public IActionResult Index() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        [HttpGet]
        public IActionResult FileList()
        {
            if (!Directory.Exists(TEMP_PATH)) Directory.CreateDirectory(TEMP_PATH);

            var listFilePath = Directory.EnumerateFiles(TEMP_PATH).Select(f => Path.GetFileName(f));
            var fvm = new FileViewModel(listFilePath);

            return PartialView("_FileList", fvm);
        }

        [HttpDelete]
        public IActionResult DeleteFile(string fileName)
        {
            try
            {
                System.IO.File.Delete($@"{TEMP_PATH}\{fileName}");
                return Ok();
            }
            catch
            {
                return StatusCode(500);
            }
        }

        [HttpPost]
        public IActionResult UploadChunk(string folderUuid, string order)
        {
            var path = $@"{TEMP_PATH}{folderUuid}\";

            try
            {
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                using (var fs = new FileStream(Path.Combine(path, $"{order.PadLeft(5, '0')}.PART"), FileMode.Create)) //System.IO.File.Create($"{path}\\{order}.PART"))
                {
                    var input = Request.Form.Files["chunk"];

                    using (MemoryStream ms = new MemoryStream())
                    {
                        input.CopyTo(ms);
                        var chunk = ms.ToArray();
                        fs.Write(chunk, 0, chunk.Length);
                    }
                }

                return Ok();
            }
            catch
            {
                Directory.Delete(path, true);
                return StatusCode(500);
            }
        }

        [HttpPost]
        public IActionResult UploadComplete(string folderUuid, string fileName)
        {
            var path = $@"{TEMP_PATH}{folderUuid}\";
            try
            {
                List<string> filePaths = Directory.GetFiles(path).Where(i => !i.EndsWith(fileName)).ToList();

                foreach (string item in filePaths)
                    MergeFiles($"{TEMP_PATH}{fileName}", item); 

                return Ok();
            }
            catch
            {
                return StatusCode(500);
            }
            finally { Directory.Delete(path, true); }
        }

        private void MergeFiles(string mainFile, string part)
        {
            FileStream fs1 = null;
            FileStream fs2 = null;
            try
            {
                fs1 = System.IO.File.Open(mainFile, FileMode.Append);
                fs2 = System.IO.File.Open(part, FileMode.Open);
                byte[] fs2Content = new byte[fs2.Length];
                fs2.Read(fs2Content, 0, (int)fs2.Length);
                fs1.Write(fs2Content, 0, (int)fs2.Length);
            }
            catch
            {
                throw;
            }
            finally
            {
                fs1.Close();
                fs2.Close();
                System.IO.File.Delete(part);
            }
        }
    }
}
