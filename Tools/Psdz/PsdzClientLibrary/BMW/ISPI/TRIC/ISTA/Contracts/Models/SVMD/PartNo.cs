using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class PartNo
    {
        [XmlAttribute("partName")]
        public string PartName { get; set; }

        [XmlAttribute("partNumber")]
        public string PartNumber { get; set; }
    }
}
