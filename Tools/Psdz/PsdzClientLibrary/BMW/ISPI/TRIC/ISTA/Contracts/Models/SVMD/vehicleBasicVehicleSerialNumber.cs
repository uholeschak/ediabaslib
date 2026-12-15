using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleSerialNumber
    {
        private serialNumberTypeType typeField;

        private string entryDateField;

        private string valueField;

        [XmlAttribute]
        public serialNumberTypeType type
        {
            get
            {
                return typeField;
            }
            set
            {
                typeField = value;
            }
        }

        public string entryDate
        {
            get
            {
                return entryDateField;
            }
            set
            {
                entryDateField = value;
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
