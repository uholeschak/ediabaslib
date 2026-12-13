using System.Collections.Generic;
using System.Runtime.Serialization;

namespace BMW.Rheingold.InfoProvider.SmartMaintenance.Models.EpmServiceDemand
{
    [DataContract]
    public class EpmServiceDemandResponse
    {
        [DataMember]
        public IList<EpmServiceDemand> EpmServiceDemands = new List<EpmServiceDemand>();

        [DataMember]
        public IList<Errors> Errors = new List<Errors>();
    }
}
