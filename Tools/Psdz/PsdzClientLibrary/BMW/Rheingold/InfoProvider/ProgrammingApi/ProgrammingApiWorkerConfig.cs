using System.Collections.Generic;
using System.Xml.Serialization;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.Rheingold.InfoProvider.ProgrammingApi;

[XmlRoot("ProgrammingApiWorkerConfig")]
public class ProgrammingApiWorkerConfig
{
    public string ProxyBaseUrl { get; set; }

    public ProxyAuthConfig Auth { get; set; }

    [XmlArray("AllowedServiceTypes")]
    [XmlArrayItem("ServiceType")]
    public List<ProxyServiceTypeConfig> AllowedServiceTypes { get; set; } = new List<ProxyServiceTypeConfig>();
}
