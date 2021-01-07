using Microsoft.AspNetCore.StaticFiles;
using System;
using System.Linq;

namespace TheBestFileUploader.Models
{
    public class UploadedFile
    {
        public Guid Ide { get; private set; }
        public string Name { get; private set; }

        public string GetContentType()
        {
            new FileExtensionContentTypeProvider().TryGetContentType(Name, out string contentType);
            return string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType;
        }

        public bool IsVideo()
        {
            string[] videoExtensions = { ".AVI", ".MP4", ".DIVX", ".WMV" };
            return videoExtensions.Any(i => Name.ToUpper().Contains(i));
        }

        public UploadedFile(string name)
        {
            Ide = Guid.NewGuid();
            Name = name;
        }
    }
}
