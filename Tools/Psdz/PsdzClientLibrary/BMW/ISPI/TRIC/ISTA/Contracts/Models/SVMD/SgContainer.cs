using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class SgContainer
    {
        [XmlElement("sgSingleContainer")]
        public SgSingleContainer SgSingleContainer { get; set; }
    }
}
