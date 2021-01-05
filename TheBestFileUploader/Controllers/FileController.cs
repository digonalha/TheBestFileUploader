using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TheBestFileUploader.Models;
using TheBestFileUploader.Services;

namespace TheBestFileUploader.Controllers
{
    public class FileController : Controller
    {
        const string TEMP_PATH = @"D:\repos\TheBestFileUploader\TheBestFileUploader\temp\";

        private readonly ILogger<FileController> _logger;

        public FileController(ILogger<FileController> logger) => _logger = logger;

        public IActionResult Index() => View();


        [HttpGet]
        public FileResult Download(string fileName)
        {
            fileName = "The.Stand.2020.S01E01.The.End.1080p.WEBMux.ITA.ENG.DD5.1.x264-BlackBit.mkv";
            //if (fileName is null)
            //    return NotFound();

            var filePath = $@"{TEMP_PATH}{fileName}";

            string contentType;
            new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);


            var fs = new FileStream(filePath, FileMode.Open); // convert it to a stream

            // Return the file. A byte array can also be used instead of a stream
            return File(fs, "application/octet-stream", fileName);



            //string contentType;
            //new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);


            //var stream = await new HttpClient().GetStreamAsync(filePath);

            //return new FileStreamResult(stream, contentType)
            //{
            //    FileDownloadName = fileName,
            //};
        }

        [HttpGet]
        public IActionResult FileList()
        {
            if (!Directory.Exists(TEMP_PATH)) Directory.CreateDirectory(TEMP_PATH);

            var listFilePath = Directory.EnumerateFiles(TEMP_PATH).Select(f => Path.GetFileName(f));
            var fvm = new FileViewModel(listFilePath);

            return PartialView("_FileList", fvm);
        }

        [HttpDelete]
        public IActionResult Delete(string fileName)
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
                    FileService.MergeFiles($"{TEMP_PATH}{fileName}", item); 

                return Ok();
            }
            catch
            {
                return StatusCode(500);
            }
            finally { Directory.Delete(path, true); }
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    }
}
