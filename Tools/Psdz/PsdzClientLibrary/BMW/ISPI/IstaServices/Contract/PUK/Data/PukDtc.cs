using System.Runtime.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    [DataContract]
    public class PukDtc
    {
        [DataMember]
        public bool IsCombined { get; set; }

        [DataMember]
        public bool IsVirtual { get; set; }

        [DataMember]
        public bool? IsRelevant { get; set; }

        [DataMember]
        public bool IsDisabledByUser { get; set; }

        [DataMember]
        public decimal? Id { get; set; }

        [DataMember]
        public long? No { get; set; }
    }
}
