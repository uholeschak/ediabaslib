using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleVehicleTypeEngineType
    {
        private string cylindersField;

        private string fuelTypeField;

        private string valueField;

        public string cylinders
        {
            get
            {
                return cylindersField;
            }
            set
            {
                cylindersField = value;
            }
        }

        public string fuelType
        {
            get
            {
                return fuelTypeField;
            }
            set
            {
                fuelTypeField = value;
            }
        }

        [XmlText]
        public string Value
        {
            get
            {
                return valueField;
            }
            set
            {
                valueField = value;
            }
        }
    }
}
