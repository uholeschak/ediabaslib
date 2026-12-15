using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleEquipmentColour
    {
        private string colourCodeField;

        private string colourTypeField;

        private string colourTypeTAISField;

        private string usageTypeField;

        private string valueField;

        public string colourCode
        {
            get
            {
                return colourCodeField;
            }
            set
            {
                colourCodeField = value;
            }
        }

        public string colourType
        {
            get
            {
                return colourTypeField;
            }
            set
            {
                colourTypeField = value;
            }
        }

        public string colourTypeTAIS
        {
            get
            {
                return colourTypeTAISField;
            }
            set
            {
                colourTypeTAISField = value;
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
