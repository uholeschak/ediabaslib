using System;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver
{
    [Serializable]
    [XmlType(AnonymousType = true)]
    public class vehicleVin7ResolverVehicleType
    {
        [XmlAttribute]
        public string typeNo { get; set; }
    }
}
