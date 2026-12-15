using System.Runtime.Serialization;

namespace BMW.Rheingold.CoreFramework
{
    [DataContract]
    public class FbmTransferException
    {
        [DataMember]
        public string Message { get; set; }
    }
}
