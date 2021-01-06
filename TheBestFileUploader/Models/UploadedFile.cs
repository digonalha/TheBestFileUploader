using System;

namespace TheBestFileUploader.Models
{
    public class UploadedFile
    {
        public Guid Ide { get; private set; }
        public string Name { get; private set; }

        public UploadedFile(string name)
        {
            Ide = Guid.NewGuid();
            Name = name;
        }
    }
}
