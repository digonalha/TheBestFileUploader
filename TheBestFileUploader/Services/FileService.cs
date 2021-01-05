using System.IO;

namespace TheBestFileUploader.Services
{
    public class FileService
    {
        public static void MergeFiles(string mainFile, string part)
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
    }
}
