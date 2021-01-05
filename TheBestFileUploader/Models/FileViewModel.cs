using System.Collections.Generic;

namespace TheBestFileUploader.Models
{
    public class FileViewModel
    {        
        public string Path { get; set; }
        public int ChunkSizeMB { get; set; }
        public IEnumerable<string> Files { get; private set; }

        public FileViewModel(IEnumerable<string> files)
        {
            Files = files;
        }
    }
}
