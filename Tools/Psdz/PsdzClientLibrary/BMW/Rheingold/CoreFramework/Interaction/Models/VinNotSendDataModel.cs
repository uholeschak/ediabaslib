using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.Interaction.Models
{
    public class VinNotSendDataModel : INotifyPropertyChanged
    {
        private bool isTransferFuelConsumption;

        private bool isTransferVehicleData;

        public string VIN { get; set; }

        public bool IsTransferFuelConsumptionDataForbidden
        {
            get
            {
                return isTransferFuelConsumption;
            }
            set
            {
                if (isTransferFuelConsumption != value)
                {
                    isTransferFuelConsumption = value;
                    OnPropertyChanged("IsTransferFuelConsumptionDataForbidden");
                }
            }
        }

        public bool IsTransferVehicleDataForbidden
        {
            get
            {
                return isTransferVehicleData;
            }
            set
            {
                if (isTransferVehicleData != value)
                {
                    isTransferVehicleData = value;
                    OnPropertyChanged("IsTransferVehicleDataForbidden");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
