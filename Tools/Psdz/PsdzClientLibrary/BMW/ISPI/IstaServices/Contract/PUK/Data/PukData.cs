using System.Collections.Generic;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    [DataContract]
    public class PukData
    {
        [DataMember]
        public List<FastaPukVfc> FastaPukVfc { get; set; }

        [DataMember]
        public List<ServiceConsultingModel> ServiceOperation { get; set; }

        [DataMember]
        public List<string> PukCaseInfoGuid { get; set; }

        public PukData()
        {
            FastaPukVfc = new List<FastaPukVfc>();
            PukCaseInfoGuid = new List<string>();
            ServiceOperation = new List<ServiceConsultingModel>();
        }
    }
}
