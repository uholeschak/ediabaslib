using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleDistributionDataNewVehicleState
    {
        private vehicleBasicVehicleDistributionDataNewVehicleStateOrderingDealer orderingDealerField;

        private vehicleBasicVehicleDistributionDataNewVehicleStateVendorDealer vendorDealerField;

        private vehicleBasicVehicleDistributionDataNewVehicleStateDestination destinationField;

        private vehicleBasicVehicleDistributionDataNewVehicleStateCustomer customerField;

        private string deliveryDateField;

        private string shipmentTypeField;

        private string statusField;

        private string statusDescriptionField;

        private string statusDateField;

        public vehicleBasicVehicleDistributionDataNewVehicleStateOrderingDealer orderingDealer
        {
            get
            {
                return orderingDealerField;
            }
            set
            {
                orderingDealerField = value;
            }
        }

        public vehicleBasicVehicleDistributionDataNewVehicleStateVendorDealer vendorDealer
        {
            get
            {
                return vendorDealerField;
            }
            set
            {
                vendorDealerField = value;
            }
        }

        public vehicleBasicVehicleDistributionDataNewVehicleStateDestination destination
        {
            get
            {
                return destinationField;
            }
            set
            {
                destinationField = value;
            }
        }

        public vehicleBasicVehicleDistributionDataNewVehicleStateCustomer customer
        {
            get
            {
                return customerField;
            }
            set
            {
                customerField = value;
            }
        }

        public string deliveryDate
        {
            get
            {
                return deliveryDateField;
            }
            set
            {
                deliveryDateField = value;
            }
        }

        public string shipmentType
        {
            get
            {
                return shipmentTypeField;
            }
            set
            {
                shipmentTypeField = value;
            }
        }

        [XmlAttribute("status")]
        public string status
        {
            get
            {
                return statusField;
            }
            set
            {
                statusField = value;
            }
        }

        [XmlAttribute("statusDescription")]
        public string statusDescription
        {
            get
            {
                return statusDescriptionField;
            }
            set
            {
                statusDescriptionField = value;
            }
        }

        public string statusDate
        {
            get
            {
                return statusDateField;
            }
            set
            {
                statusDateField = value;
            }
        }

        public vehicleBasicVehicleDistributionDataNewVehicleState()
        {
            customerField = new vehicleBasicVehicleDistributionDataNewVehicleStateCustomer();
            destinationField = new vehicleBasicVehicleDistributionDataNewVehicleStateDestination();
            vendorDealerField = new vehicleBasicVehicleDistributionDataNewVehicleStateVendorDealer();
            orderingDealerField = new vehicleBasicVehicleDistributionDataNewVehicleStateOrderingDealer();
        }
    }
}
