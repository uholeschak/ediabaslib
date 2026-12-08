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
    public class CurrentContextTypeVehicleFuelTankInfo : INotifyPropertyChanged
    {
        private CurrentContextTypeVehicleFuelTankInfoFuelLevel fuelLevelField;

        private string fuelLevelInPercentField;

        public CurrentContextTypeVehicleFuelTankInfoFuelLevel FuelLevel
        {
            get
            {
                return fuelLevelField;
            }
            set
            {
                if (fuelLevelField != null)
                {
                    if (!fuelLevelField.Equals(value))
                    {
                        fuelLevelField = value;
                        OnPropertyChanged("FuelLevel");
                    }
                }
                else
                {
                    fuelLevelField = value;
                    OnPropertyChanged("FuelLevel");
                }
            }
        }

        public string FuelLevelInPercent
        {
            get
            {
                return fuelLevelInPercentField;
            }
            set
            {
                if (fuelLevelInPercentField != null)
                {
                    if (!fuelLevelInPercentField.Equals(value))
                    {
                        fuelLevelInPercentField = value;
                        OnPropertyChanged("FuelLevelInPercent");
                    }
                }
                else
                {
                    fuelLevelInPercentField = value;
                    OnPropertyChanged("FuelLevelInPercent");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public CurrentContextTypeVehicleFuelTankInfo()
        {
            fuelLevelField = new CurrentContextTypeVehicleFuelTankInfoFuelLevel();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
