using System.Runtime.Serialization;

namespace BMW.Rheingold.InfoProvider.SmartMaintenance.Models.EpmServiceDemand
{
    [DataContract]
    public class ErrorMessage
    {
        [DataMember]
        public string Language { get; set; }

        [DataMember]
        public string Description { get; set; }
    }
}
