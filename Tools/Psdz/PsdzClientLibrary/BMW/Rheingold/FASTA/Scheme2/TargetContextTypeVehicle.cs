using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class TargetContextTypeVehicle : INotifyPropertyChanged
    {
        private string iLevelTargetField;

        private VehicleOrderType vehicleOrderField;

        public string ILevelTarget
        {
            get
            {
                return iLevelTargetField;
            }
            set
            {
                if (iLevelTargetField != null)
                {
                    if (!iLevelTargetField.Equals(value))
                    {
                        iLevelTargetField = value;
                        OnPropertyChanged("ILevelTarget");
                    }
                }
                else
                {
                    iLevelTargetField = value;
                    OnPropertyChanged("ILevelTarget");
                }
            }
        }

        public VehicleOrderType VehicleOrder
        {
            get
            {
                return vehicleOrderField;
            }
            set
            {
                if (vehicleOrderField != null)
                {
                    if (!vehicleOrderField.Equals(value))
                    {
                        vehicleOrderField = value;
                        OnPropertyChanged("VehicleOrder");
                    }
                }
                else
                {
                    vehicleOrderField = value;
                    OnPropertyChanged("VehicleOrder");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TargetContextTypeVehicle()
        {
            vehicleOrderField = new VehicleOrderType();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
