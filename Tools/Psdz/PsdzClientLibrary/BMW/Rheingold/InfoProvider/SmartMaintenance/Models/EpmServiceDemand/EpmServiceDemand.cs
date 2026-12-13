using Newtonsoft.Json.Converters;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.SmartMaintenance.Models.EpmServiceDemand;

[DataContract]
public class EpmServiceDemand
{
    [DataMember]
    public IList<string> CausingDiagnosticTroubleCodes = new List<string>();

    [DataMember]
    public string ExternalID { get; set; }

    [DataMember]
    public string Id { get; set; }

    [DataMember]
    public string Category { get; set; }

    [DataMember]
    [JsonConverter(typeof(StringEnumConverter))]
    public TypeEnum Type { get; set; }

    [DataMember]
    [JsonConverter(typeof(StringEnumConverter))]
    public StatusEnum Status { get; set; }

    [DataMember]
    public string LastUpdatedAt { get; set; }

    [DataMember]
    public string DetectorMaturityLevel { get; set; }

    [DataMember]
    public EslDocument EslDocument { get; set; }
}
