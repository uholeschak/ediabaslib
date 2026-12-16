using System.Xml.Serialization;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.Rheingold.InfoProvider.ProgrammingApi
{
    public class ProxyServiceTypeConfig
    {
        [XmlAttribute("type")]
        public BackendServiceType BackendServiceType { get; set; }

        [XmlAttribute("endpoint")]
        public string Endpoint { get; set; }
    }
}
