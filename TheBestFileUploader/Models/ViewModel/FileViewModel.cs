using System.Collections.Generic;

namespace TheBestFileUploader.Models.ViewModel
{
    public class FileViewModel
    {        
        public List<UploadedFile> FileList { get; set; } = new List<UploadedFile>();
    }
}
