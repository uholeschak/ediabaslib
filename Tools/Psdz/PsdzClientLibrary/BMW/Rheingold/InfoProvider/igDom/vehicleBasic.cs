using System.Xml.Serialization;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;

namespace BMW.Rheingold.InfoProvider.igDom
{
    [XmlRoot("vehicleBasic")]
    public class vehicleBasic
    {
        private vehicleBasicVehicle vehicleField;
        private string versionField;
        private string refSchemaField;
        [XmlElement(ElementName = "vehicle", Type = typeof(vehicleBasicVehicle))]
        public vehicleBasicVehicle vehicle
        {
            get
            {
                return vehicleField;
            }

            set
            {
                vehicleField = value;
            }
        }

        [XmlAttribute]
        public string version
        {
            get
            {
                return versionField;
            }

            set
            {
                versionField = value;
            }
        }

        [XmlAttribute]
        public string refSchema
        {
            get
            {
                return refSchemaField;
            }

            set
            {
                refSchemaField = value;
            }
        }

        public vehicleBasic()
        {
            versionField = "";
            refSchemaField = "";
        }
    }
}