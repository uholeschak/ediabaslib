using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleDistributionData
    {
        private vehicleBasicVehicleDistributionDataNewVehicleState newVehicleStateField;

        private vehicleBasicVehicleDistributionDataUsedVehicleState usedVehicleStateField;

        private string orderNoField;

        public vehicleBasicVehicleDistributionDataNewVehicleState newVehicleState
        {
            get
            {
                return newVehicleStateField;
            }
            set
            {
                newVehicleStateField = value;
            }
        }

        public vehicleBasicVehicleDistributionDataUsedVehicleState usedVehicleState
        {
            get
            {
                return usedVehicleStateField;
            }
            set
            {
                usedVehicleStateField = value;
            }
        }

        [XmlAttribute("orderNo")]
        public string orderNo
        {
            get
            {
                return orderNoField;
            }
            set
            {
                orderNoField = value;
            }
        }

        public vehicleBasicVehicleDistributionData()
        {
            usedVehicleStateField = new vehicleBasicVehicleDistributionDataUsedVehicleState();
            newVehicleStateField = new vehicleBasicVehicleDistributionDataNewVehicleState();
        }
    }
}
