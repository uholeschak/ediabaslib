using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;

namespace BMW.Rheingold.InfoProvider.igDom
{
    public class vehicleBasic
    {
        private vehicleBasicVehicle vehicleField;

        private string versionField;

        private string refSchemaField;

        public vehicleBasicVehicle vehicle
        {
            get
            {
                return vehicleField;
            }
            set
            {
                vehicleField = value;
            }
        }

        public string version
        {
            get
            {
                return versionField;
            }
            set
            {
                versionField = value;
            }
        }

        public string refSchema
        {
            get
            {
                return refSchemaField;
            }
            set
            {
                refSchemaField = value;
            }
        }

        public vehicleBasic()
        {
            vehicleField = new vehicleBasicVehicle();
        }
    }
}
