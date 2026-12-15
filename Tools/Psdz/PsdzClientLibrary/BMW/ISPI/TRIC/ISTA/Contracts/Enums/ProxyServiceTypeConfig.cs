using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Enums
{
    public class ProxyServiceTypeConfig
    {
        [XmlAttribute("type")]
        public BackendServiceType BackendServiceType { get; set; }

        [XmlAttribute("endpoint")]
        public string Endpoint { get; set; }
    }
}
