using System.Collections.Generic;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class SgSingleContainer
    {
        [XmlArray("partNos")]
        [XmlArrayItem("partNo")]
        public List<PartNo> PartNos { get; set; }
    }
}
