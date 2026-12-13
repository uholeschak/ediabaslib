using Newtonsoft.Json.Converters;
using System.Runtime.Serialization;
using Windows.Foundation.Diagnostics;
using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.SmartMaintenance.Models.EpmServiceDemand
{
    [DataContract]
    public class Errors
    {
        [DataMember]
        [JsonConverter(typeof(StringEnumConverter))]
        public ErrorTypeEnum ErrorType { get; set; }

        [DataMember]
        public ErrorMessage Message { get; set; }

        [DataMember]
        public ErrorDetails Details { get; set; }
    }
}
