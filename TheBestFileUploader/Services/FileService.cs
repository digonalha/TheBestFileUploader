using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheBestFileUploader.Models;

namespace TheBestFileUploader.Services
{
    public class FileService : IFileService
    {
        readonly IWebHostEnvironment _appEnvironment;
        string TEMP_PATH;

        public FileService(IWebHostEnvironment appEnvironment)
        {
            _appEnvironment = appEnvironment;
            TEMP_PATH = Path.Combine(_appEnvironment.WebRootPath, @"content\\");
        }

        public List<UploadedFile> GetFileList()
        {
            if (!Directory.Exists(TEMP_PATH)) Directory.CreateDirectory(TEMP_PATH);

            var listFileName = Directory.EnumerateFiles(TEMP_PATH).Select(f => Path.GetFileName(f)).ToList();
            var listUploadedFile = new List<UploadedFile>();

            foreach (var fileName in listFileName)
                listUploadedFile.Add(new UploadedFile(fileName));

            return listUploadedFile;
        }

        public FileStream Download(string file)
        {
            var filePath = $@"{TEMP_PATH}{file}";
            return new FileStream(filePath, FileMode.Open);
        }
        public void DeleteFile(string fileName) => File.Delete($@"{TEMP_PATH}\{fileName}");

        public void UploadChunk(IFormFile input, string folderUuid, string order)
        {
            var path = $@"{TEMP_PATH}{folderUuid}\";

            try
            {
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                using (var fs = new FileStream(Path.Combine(path, $"{order.PadLeft(5, '0')}.PART"), FileMode.Create))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        input.CopyTo(ms);
                        var chunk = ms.ToArray();
                        fs.Write(chunk, 0, chunk.Length);
                    }
                }
            }
            catch
            {
                Directory.Delete(path, true);
            }

        }

        public void UploadComplete(string folderUuid, string fileName)
        {
            var path = $@"{TEMP_PATH}{folderUuid}\";
            FileStream mainFileStream = null;
            FileStream partFileStream = null;

            try
            {
                List<string> filePaths = Directory.GetFiles(path).Where(i => !i.EndsWith(fileName)).ToList();
                mainFileStream = File.Open($"{TEMP_PATH}{fileName}", FileMode.Append);

                foreach (string item in filePaths)
                {
                    try
                    {                        
                        partFileStream = File.Open(item, FileMode.Open);

                        byte[] partContent = new byte[partFileStream.Length];
                        partFileStream.Read(partContent, 0, (int)partFileStream.Length);
                        mainFileStream.Write(partContent, 0, (int)partFileStream.Length);
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                        partFileStream.Close();
                        File.Delete(item);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally 
            {
                mainFileStream.Close();
                Directory.Delete(path, true);
            }
        }

        public string GetFilePath(string fileName) => $"{TEMP_PATH}{fileName}";
    }
}
