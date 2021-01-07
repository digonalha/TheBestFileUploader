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
        private readonly IFileService _fileService;

        public FileController(ILogger<FileController> logger, IFileService fileService) 
        { 
            _logger = logger;
            _fileService = fileService;
        } 

        public IActionResult Index() => View();

        [HttpGet]
        public IActionResult FileList() => base.PartialView("_FileList", new FileViewModel { FileList = _fileService.GetFileList() });

        [HttpPost]
        public IActionResult Upload(string folderUuid, string order)
        {
            try
            {
                var input = Request.Form.Files["chunk"];

                if (input is null || string.IsNullOrWhiteSpace(folderUuid) || string.IsNullOrWhiteSpace(order))
                    return BadRequest();

                _fileService.UploadChunk(input, folderUuid, order);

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

                _fileService.UploadComplete(folderUuid, fileName);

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

                return File(_fileService.Download(fileName), "application/octet-stream", fileName);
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
                if (string.IsNullOrWhiteSpace(fileName))
                    return BadRequest();

                _fileService.DeleteFile(fileName);
                return Ok();
            }
            catch
            {
                return StatusCode(500);
            }
        }

        [HttpGet]
        public FileResult Stream([FromQuery] string fileName)
        {
            //aqui é necessário validar se o usuário tem acesso ao video em questão. verificar também se tem acesso ao caminho.

            return PhysicalFile(_fileService.GetFilePath(fileName), "application/octet-stream", enableRangeProcessing: true);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    }
}
