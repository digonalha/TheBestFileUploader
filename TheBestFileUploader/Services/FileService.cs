using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheBestFileUploader.Models;

namespace TheBestFileUploader.Services
{
    public class FileService
    {
        const string TEMP_PATH = @"D:\repos\TheBestFileUploader\TheBestFileUploader\temp\";

        internal static List<UploadedFile> GetFileList()
        {
            if (!Directory.Exists(TEMP_PATH)) Directory.CreateDirectory(TEMP_PATH);

            var listFileName = Directory.EnumerateFiles(TEMP_PATH).Select(f => Path.GetFileName(f)).ToList();
            var listUploadedFile = new List<UploadedFile>();

            foreach (var fileName in listFileName)
                listUploadedFile.Add(new UploadedFile(fileName));

            return listUploadedFile;
        }

        internal static FileStream Download(string file)
        {
            var filePath = $@"{TEMP_PATH}{file}";
            return new FileStream(filePath, FileMode.Open);
        }
        internal static void DeleteFile(string fileName) => File.Delete($@"{TEMP_PATH}\{fileName}");

        internal static void MergeFiles(string mainFile, string part)
        {
            FileStream fs1 = null;
            FileStream fs2 = null;
            try
            {
                fs1 = File.Open(mainFile, FileMode.Append);
                fs2 = File.Open(part, FileMode.Open);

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
                File.Delete(part);
            }
        }

        internal static void UploadChunk(IFormFile input, string folderUuid, string order)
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

        internal static void UploadComplete(string folderUuid, string fileName)
        {
            var path = $@"{TEMP_PATH}{folderUuid}\";

            try
            {
                List<string> filePaths = Directory.GetFiles(path).Where(i => !i.EndsWith(fileName)).ToList();

                foreach (string item in filePaths)
                    FileService.MergeFiles($"{TEMP_PATH}{fileName}", item);
            }
            catch
            {
                throw;
            }
            finally { Directory.Delete(path, true); }
        }
    }
}
