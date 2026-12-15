using System;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver
{
    [Serializable]
    [XmlType(AnonymousType = true)]
    public class vehicleVin7ResolverVehicleBasicType
    {
        [XmlAttribute]
        public string basicTypeNo { get; set; }

        [XmlText]
        public string Value { get; set; }
    }
}
