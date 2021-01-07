using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using TheBestFileUploader.Models;

namespace TheBestFileUploader.Services
{
    public interface IFileService
    {
        List<UploadedFile> GetFileList();
        FileStream Download(string file);
        void DeleteFile(string fileName);
        void UploadChunk(IFormFile input, string folderUuid, string order);
        void UploadComplete(string folderUuid, string fileName);
        string GetFilePath(string fileName);
    }
}
