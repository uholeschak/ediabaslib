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
    public class CurrentContextTypeVehicleTransmissionData : INotifyPropertyChanged
    {
        private CurrentContextTypeVehicleTransmissionDataTransmissionClass transmissionClassField;

        private string serialNumberField;

        private int numberOfRecalibrationsField;

        private bool numberOfRecalibrationsFieldSpecified;

        public CurrentContextTypeVehicleTransmissionDataTransmissionClass TransmissionClass
        {
            get
            {
                return transmissionClassField;
            }
            set
            {
                if (transmissionClassField != null)
                {
                    if (!transmissionClassField.Equals(value))
                    {
                        transmissionClassField = value;
                        OnPropertyChanged("TransmissionClass");
                    }
                }
                else
                {
                    transmissionClassField = value;
                    OnPropertyChanged("TransmissionClass");
                }
            }
        }

        public string SerialNumber
        {
            get
            {
                return serialNumberField;
            }
            set
            {
                if (serialNumberField != null)
                {
                    if (!serialNumberField.Equals(value))
                    {
                        serialNumberField = value;
                        OnPropertyChanged("SerialNumber");
                    }
                }
                else
                {
                    serialNumberField = value;
                    OnPropertyChanged("SerialNumber");
                }
            }
        }

        public int NumberOfRecalibrations
        {
            get
            {
                return numberOfRecalibrationsField;
            }
            set
            {
                if (!numberOfRecalibrationsField.Equals(value))
                {
                    numberOfRecalibrationsField = value;
                    OnPropertyChanged("NumberOfRecalibrations");
                }
            }
        }

        [XmlIgnore]
        public bool NumberOfRecalibrationsSpecified
        {
            get
            {
                return numberOfRecalibrationsFieldSpecified;
            }
            set
            {
                if (!numberOfRecalibrationsFieldSpecified.Equals(value))
                {
                    numberOfRecalibrationsFieldSpecified = value;
                    OnPropertyChanged("NumberOfRecalibrationsSpecified");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public CurrentContextTypeVehicleTransmissionData()
        {
            transmissionClassField = new CurrentContextTypeVehicleTransmissionDataTransmissionClass();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
