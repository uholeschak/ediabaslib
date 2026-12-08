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
    public class CurrentContextTypeVehicleEngine : EngineType, INotifyPropertyChanged
    {
        private string cubicCapacityField;

        private string fuelField;

        public string CubicCapacity
        {
            get
            {
                return cubicCapacityField;
            }
            set
            {
                if (cubicCapacityField != null)
                {
                    if (!cubicCapacityField.Equals(value))
                    {
                        cubicCapacityField = value;
                        OnPropertyChanged("CubicCapacity");
                    }
                }
                else
                {
                    cubicCapacityField = value;
                    OnPropertyChanged("CubicCapacity");
                }
            }
        }

        public string Fuel
        {
            get
            {
                return fuelField;
            }
            set
            {
                if (fuelField != null)
                {
                    if (!fuelField.Equals(value))
                    {
                        fuelField = value;
                        OnPropertyChanged("Fuel");
                    }
                }
                else
                {
                    fuelField = value;
                    OnPropertyChanged("Fuel");
                }
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        public new virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
