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
    public class CurrentContextTypeVehicleBatteryInfoBattery : INotifyPropertyChanged
    {
        private CurrentContextTypeVehicleBatteryInfoBatteryBatteryType batteryTypeField;

        private CurrentContextTypeVehicleBatteryInfoBatteryBatteryVoltage batteryVoltageField;

        private string batterySoCField;

        private string batterySoCEField;

        public CurrentContextTypeVehicleBatteryInfoBatteryBatteryType BatteryType
        {
            get
            {
                return batteryTypeField;
            }
            set
            {
                if (!batteryTypeField.Equals(value))
                {
                    batteryTypeField = value;
                    OnPropertyChanged("BatteryType");
                }
            }
        }

        public CurrentContextTypeVehicleBatteryInfoBatteryBatteryVoltage BatteryVoltage
        {
            get
            {
                return batteryVoltageField;
            }
            set
            {
                if (batteryVoltageField != null)
                {
                    if (!batteryVoltageField.Equals(value))
                    {
                        batteryVoltageField = value;
                        OnPropertyChanged("BatteryVoltage");
                    }
                }
                else
                {
                    batteryVoltageField = value;
                    OnPropertyChanged("BatteryVoltage");
                }
            }
        }

        public string BatterySoC
        {
            get
            {
                return batterySoCField;
            }
            set
            {
                if (batterySoCField != null)
                {
                    if (!batterySoCField.Equals(value))
                    {
                        batterySoCField = value;
                        OnPropertyChanged("BatterySoC");
                    }
                }
                else
                {
                    batterySoCField = value;
                    OnPropertyChanged("BatterySoC");
                }
            }
        }

        public string BatterySoCE
        {
            get
            {
                return batterySoCEField;
            }
            set
            {
                if (batterySoCEField != null)
                {
                    if (!batterySoCEField.Equals(value))
                    {
                        batterySoCEField = value;
                        OnPropertyChanged("BatterySoCE");
                    }
                }
                else
                {
                    batterySoCEField = value;
                    OnPropertyChanged("BatterySoCE");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public CurrentContextTypeVehicleBatteryInfoBattery()
        {
            batteryVoltageField = new CurrentContextTypeVehicleBatteryInfoBatteryBatteryVoltage();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
