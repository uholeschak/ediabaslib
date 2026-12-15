using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    [XmlRoot(ElementName = "error")]
    public class SvmdError
    {
        [XmlElement(ElementName = "ecode")]
        public string Ecode { get; set; }

        [XmlElement(ElementName = "errorText")]
        public string ErrorText { get; set; }
    }
}
