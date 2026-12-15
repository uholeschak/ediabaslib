using System.Runtime.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    [DataContract]
    public class PukDiagnosisCode
    {
        [DataMember]
        public string Code { get; set; }
    }
}
