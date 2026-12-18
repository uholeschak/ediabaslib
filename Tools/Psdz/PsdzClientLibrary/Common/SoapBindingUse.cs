using PsdzClient;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
    [PreserveSource(Hint = "Dummy class", SuppressWarning = true)]
    public enum SoapBindingUse
    {
        [XmlIgnore]
        Default,
        [XmlEnum("encoded")]
        Encoded,
        [XmlEnum("literal")]
        Literal
    }
}
