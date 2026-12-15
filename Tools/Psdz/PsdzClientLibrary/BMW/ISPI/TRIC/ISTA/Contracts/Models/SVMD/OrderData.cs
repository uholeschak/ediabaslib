using System.Collections.Generic;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;

[XmlRoot("orderData")]
public class OrderData
{
    [XmlAttribute("wheelAlignmentCode")]
    public string WheelAlignmentCode { get; set; }

    [XmlAttribute("integrationLevel")]
    public string IntegrationLevel { get; set; }

    [XmlElement("plantContainer")]
    public PlantContainer PlantContainer { get; set; }

    [XmlArray("sxCodes")]
    [XmlArrayItem("sxCode")]
    public List<string> SxCodes { get; set; }

    [XmlElement("sgContainer")]
    public SgContainer SgContainer { get; set; }
}
