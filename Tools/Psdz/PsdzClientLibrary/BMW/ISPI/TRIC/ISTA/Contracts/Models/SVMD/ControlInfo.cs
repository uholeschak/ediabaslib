using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class ControlInfo
    {
        [XmlAttribute("controlInfoName")]
        public string ControlInfoName { get; set; }

        [XmlAttribute("controlInfoValue")]
        public string ControlInfoValue { get; set; }
    }
}
