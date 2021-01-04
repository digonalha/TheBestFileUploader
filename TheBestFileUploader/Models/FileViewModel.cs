using System.Collections.Generic;
using System.Linq;

namespace TheBestFileUploader.Models
{
    public class FileViewModel
    {        
        public IEnumerable<string> Files { get; private set; }

        public FileViewModel(IEnumerable<string> files)
        {
            Files = files;
        }
    }
}
