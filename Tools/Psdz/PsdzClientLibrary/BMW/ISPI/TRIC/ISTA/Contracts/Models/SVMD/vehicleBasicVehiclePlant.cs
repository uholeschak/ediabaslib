using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehiclePlant
    {
        private string plantCodeField;

        private string valueField;

        public string plantCode
        {
            get
            {
                return plantCodeField;
            }
            set
            {
                plantCodeField = value;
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
