using System.Runtime.Serialization;

namespace BMW.Rheingold.InfoProvider.SmartMaintenance.Models.EpmServiceDemand
{
    [DataContract]
    public class ErrorDetails
    {
        [DataMember]
        public string Message { get; set; }

        [DataMember]
        public string ExtensionCode { get; set; }
    }
}
