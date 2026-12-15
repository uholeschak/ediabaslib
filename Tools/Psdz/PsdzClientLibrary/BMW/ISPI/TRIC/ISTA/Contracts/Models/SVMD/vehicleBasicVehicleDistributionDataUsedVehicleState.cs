namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleDistributionDataUsedVehicleState
    {
        private vehicleBasicVehicleDistributionDataUsedVehicleStateOrderingDealer orderingDealerField;

        private vehicleBasicVehicleDistributionDataUsedVehicleStateDestination destinationField;

        private vehicleBasicVehicleDistributionDataUsedVehicleStateCustomer customerField;

        private string revokeDateField;

        private object salesDateField;

        private string statusField;

        private string statusDescriptionField;

        private string statusDateField;

        public vehicleBasicVehicleDistributionDataUsedVehicleStateOrderingDealer orderingDealer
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

        public vehicleBasicVehicleDistributionDataUsedVehicleStateDestination destination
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

        public vehicleBasicVehicleDistributionDataUsedVehicleStateCustomer customer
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

        public string revokeDate
        {
            get
            {
                return revokeDateField;
            }
            set
            {
                revokeDateField = value;
            }
        }

        public object salesDate
        {
            get
            {
                return salesDateField;
            }
            set
            {
                salesDateField = value;
            }
        }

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

        public vehicleBasicVehicleDistributionDataUsedVehicleState()
        {
            customerField = new vehicleBasicVehicleDistributionDataUsedVehicleStateCustomer();
            destinationField = new vehicleBasicVehicleDistributionDataUsedVehicleStateDestination();
            orderingDealerField = new vehicleBasicVehicleDistributionDataUsedVehicleStateOrderingDealer();
        }
    }
}
