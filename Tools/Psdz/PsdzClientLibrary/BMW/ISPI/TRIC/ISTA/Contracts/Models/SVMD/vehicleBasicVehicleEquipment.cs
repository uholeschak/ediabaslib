namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleEquipment
    {
        private vehicleBasicVehicleEquipmentColour colourField;

        private vehicleBasicVehicleEquipmentUpholstery upholsteryField;

        private string specialRequestCodeField;

        private string sABIcodeField;

        public vehicleBasicVehicleEquipmentColour colour
        {
            get
            {
                return colourField;
            }
            set
            {
                colourField = value;
            }
        }

        public vehicleBasicVehicleEquipmentUpholstery upholstery
        {
            get
            {
                return upholsteryField;
            }
            set
            {
                upholsteryField = value;
            }
        }

        public string specialRequestCode
        {
            get
            {
                return specialRequestCodeField;
            }
            set
            {
                specialRequestCodeField = value;
            }
        }

        public string SABIcode
        {
            get
            {
                return sABIcodeField;
            }
            set
            {
                sABIcodeField = value;
            }
        }

        public vehicleBasicVehicleEquipment()
        {
            upholsteryField = new vehicleBasicVehicleEquipmentUpholstery();
            colourField = new vehicleBasicVehicleEquipmentColour();
        }
    }
}
