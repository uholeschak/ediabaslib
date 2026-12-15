using System.Collections.Generic;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class PlantContainer
    {
        [XmlArray("plantInfos")]
        [XmlArrayItem("plantInfo")]
        public List<string> PlantInfos { get; set; }

        [XmlArray("controlInfos")]
        [XmlArrayItem("controlInfo")]
        public List<ControlInfo> ControlInfos { get; set; }
    }
}
