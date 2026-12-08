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
    public class CurrentContextTypeVehicleTvvData : INotifyPropertyChanged
    {
        private string vehicleVersionField;

        private string vehicleTypField;

        public string VehicleVersion
        {
            get
            {
                return vehicleVersionField;
            }
            set
            {
                if (vehicleVersionField != null)
                {
                    if (!vehicleVersionField.Equals(value))
                    {
                        vehicleVersionField = value;
                        OnPropertyChanged("VehicleVersion");
                    }
                }
                else
                {
                    vehicleVersionField = value;
                    OnPropertyChanged("VehicleVersion");
                }
            }
        }

        public string VehicleTyp
        {
            get
            {
                return vehicleTypField;
            }
            set
            {
                if (vehicleTypField != null)
                {
                    if (!vehicleTypField.Equals(value))
                    {
                        vehicleTypField = value;
                        OnPropertyChanged("VehicleTyp");
                    }
                }
                else
                {
                    vehicleTypField = value;
                    OnPropertyChanged("VehicleTyp");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
