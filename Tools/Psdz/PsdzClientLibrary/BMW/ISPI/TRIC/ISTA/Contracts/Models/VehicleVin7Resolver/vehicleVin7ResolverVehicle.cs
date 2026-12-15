using System;
using System.Xml;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver
{
    [Serializable]
    [XmlType(AnonymousType = true)]
    public class vehicleVin7ResolverVehicle
    {
        [XmlIgnore]
        public DateTime? deliveryDate { get; set; }

        [XmlElement("deliveryDate")]
        public string deliveryDateString
        {
            get
            {
                if (!deliveryDate.HasValue)
                {
                    return string.Empty;
                }
                return XmlConvert.ToString(deliveryDate.Value, XmlDateTimeSerializationMode.Unspecified);
            }
            set
            {
                deliveryDate = ((!string.IsNullOrEmpty(value)) ? new DateTime?(XmlConvert.ToDateTime(value, XmlDateTimeSerializationMode.Unspecified)) : ((DateTime?)null));
            }
        }

        public vehicleVin7ResolverVehicleColour colour { get; set; }

        public vehicleVin7ResolverVehicleType type { get; set; }

        public vehicleVin7ResolverVehicleBasicType basicType { get; set; }

        public string bodyType { get; set; }

        [XmlAttribute]
        public string prodType { get; set; }

        [XmlAttribute]
        public string vinLong { get; set; }
    }
}
