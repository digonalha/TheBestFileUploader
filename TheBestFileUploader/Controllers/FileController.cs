using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using TheBestFileUploader.Models;
using TheBestFileUploader.Models.ViewModel;
using TheBestFileUploader.Services;

namespace TheBestFileUploader.Controllers
{
    public class FileController : Controller
    {
        private readonly ILogger<FileController> _logger;

        public FileController(ILogger<FileController> logger) => _logger = logger;

        public IActionResult Index() => View();

        [HttpGet]
        public IActionResult FileList() => base.PartialView("_FileList", new FileViewModel { FileList = FileService.GetFileList() });

        [HttpPost]
        public IActionResult Upload(string folderUuid, string order)
        {
            try
            {
                var input = Request.Form.Files["chunk"];

                if (input is null)
                    return BadRequest();

                FileService.UploadChunk(input, folderUuid, order);

                return Ok();
            }
            catch
            {
                return StatusCode(500);
            }
        }

        [HttpPost]
        public IActionResult UploadComplete(string folderUuid, string fileName)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(folderUuid) || string.IsNullOrWhiteSpace(fileName))
                    return BadRequest();

                FileService.UploadComplete(folderUuid, fileName);

                return Ok();
            }
            catch
            {
                return StatusCode(500);
            }
        }

        [HttpGet]
        public IActionResult Download([FromQuery] string fileName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileName))
                    return BadRequest();

                return File(FileService.Download(fileName), "application/octet-stream", fileName);
            }
            catch
            {
                return StatusCode(500);
            }

        }

        [HttpDelete]
        public IActionResult Delete(string fileName)
        {
            try
            {
                FileService.DeleteFile(fileName);
                return Ok();
            }
            catch
            {
                return StatusCode(500);
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    }
}
