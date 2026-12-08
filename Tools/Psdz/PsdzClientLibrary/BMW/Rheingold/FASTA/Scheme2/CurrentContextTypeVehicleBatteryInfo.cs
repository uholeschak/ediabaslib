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
    public class CurrentContextTypeVehicleBatteryInfo : INotifyPropertyChanged
    {
        private CurrentContextTypeVehicleBatteryInfoBattery batteryField;

        [XmlElement("Battery")]
        public CurrentContextTypeVehicleBatteryInfoBattery Battery
        {
            get
            {
                return batteryField;
            }
            set
            {
                if (batteryField != null)
                {
                    if (!batteryField.Equals(value))
                    {
                        batteryField = value;
                        OnPropertyChanged("Battery");
                    }
                }
                else
                {
                    batteryField = value;
                    OnPropertyChanged("Battery");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public CurrentContextTypeVehicleBatteryInfo()
        {
            batteryField = new CurrentContextTypeVehicleBatteryInfoBattery();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
