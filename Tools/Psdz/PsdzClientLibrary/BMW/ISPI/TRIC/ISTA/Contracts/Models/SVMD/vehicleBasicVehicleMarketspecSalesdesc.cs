namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicleMarketspecSalesdesc
    {
        private string langcodeField;

        private string subsidField;

        private string paknrField;

        private string salesdescField;

        public string langcode
        {
            get
            {
                return langcodeField;
            }
            set
            {
                langcodeField = value;
            }
        }

        public string subsid
        {
            get
            {
                return subsidField;
            }
            set
            {
                subsidField = value;
            }
        }

        public string paknr
        {
            get
            {
                return paknrField;
            }
            set
            {
                paknrField = value;
            }
        }

        public string salesdesc
        {
            get
            {
                return salesdescField;
            }
            set
            {
                salesdescField = value;
            }
        }
    }
}
