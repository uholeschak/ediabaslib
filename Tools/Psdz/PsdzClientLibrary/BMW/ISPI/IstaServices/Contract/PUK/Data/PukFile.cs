using System.Runtime.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    [DataContract]
    public class PukFile
    {
        [DataMember]
        public string FilePath { get; set; }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public string FileType { get; set; }

        public PukFile(string filePath)
        {
            FilePath = filePath;
            Description = string.Empty;
        }

        public PukFile(string fileName, string description)
            : this(fileName)
        {
            Description = description;
        }

        public PukFile(string fileName, string description, string fileType)
            : this(fileName, description)
        {
            FileType = fileType;
        }

        public override string ToString()
        {
            string text = FilePath;
            if (!string.IsNullOrEmpty(Description))
            {
                text = text + " [" + Description + "]";
            }
            return text;
        }
    }
}
