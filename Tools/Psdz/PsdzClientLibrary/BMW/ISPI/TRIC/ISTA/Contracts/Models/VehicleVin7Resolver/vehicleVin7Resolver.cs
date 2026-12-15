using System;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver
{
    [Serializable]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class vehicleVin7Resolver
    {
        [XmlElement("vehicle")]
        public vehicleVin7ResolverVehicle[] vehicle { get; set; }

        [XmlAttribute]
        public string vinShort { get; set; }
    }
}
