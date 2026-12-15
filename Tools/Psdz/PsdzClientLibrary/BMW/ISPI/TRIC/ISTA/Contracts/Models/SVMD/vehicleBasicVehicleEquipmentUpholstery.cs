using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleEquipmentUpholstery
    {
        private string upholsteryCodeField;

        private string upholsteryTypeField;

        private string usageTypeField;

        private string valueField;

        public string upholsteryCode
        {
            get
            {
                return upholsteryCodeField;
            }
            set
            {
                upholsteryCodeField = value;
            }
        }

        public string upholsteryType
        {
            get
            {
                return upholsteryTypeField;
            }
            set
            {
                upholsteryTypeField = value;
            }
        }

        public string usageType
        {
            get
            {
                return usageTypeField;
            }
            set
            {
                usageTypeField = value;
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
