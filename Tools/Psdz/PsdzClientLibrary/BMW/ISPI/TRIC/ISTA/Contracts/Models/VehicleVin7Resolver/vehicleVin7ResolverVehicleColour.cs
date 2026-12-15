using System;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver
{
    [Serializable]
    [XmlType(AnonymousType = true)]
    public class vehicleVin7ResolverVehicleColour
    {
        [XmlAttribute]
        public string colourType { get; set; }

        [XmlAttribute]
        public string colourCode { get; set; }

        [XmlText]
        public string Value { get; set; }
    }
}
