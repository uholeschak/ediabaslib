using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleDistributionDataNewVehicleStateDestination
    {
        private string dealerClassField;

        private string valueField;

        public string dealerClass
        {
            get
            {
                return dealerClassField;
            }
            set
            {
                dealerClassField = value;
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
