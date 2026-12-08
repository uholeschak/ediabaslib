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
    public class CurrentContextTypeVehicleTransmissionDataTransmissionClass : INotifyPropertyChanged
    {
        private int transmissionClassValueField;

        private bool transmissionClassValueFieldSpecified;

        private int transmissionClassVersionField;

        private bool transmissionClassVersionFieldSpecified;

        public int TransmissionClassValue
        {
            get
            {
                return transmissionClassValueField;
            }
            set
            {
                if (!transmissionClassValueField.Equals(value))
                {
                    transmissionClassValueField = value;
                    OnPropertyChanged("TransmissionClassValue");
                }
            }
        }

        [XmlIgnore]
        public bool TransmissionClassValueSpecified
        {
            get
            {
                return transmissionClassValueFieldSpecified;
            }
            set
            {
                if (!transmissionClassValueFieldSpecified.Equals(value))
                {
                    transmissionClassValueFieldSpecified = value;
                    OnPropertyChanged("TransmissionClassValueSpecified");
                }
            }
        }

        public int TransmissionClassVersion
        {
            get
            {
                return transmissionClassVersionField;
            }
            set
            {
                if (!transmissionClassVersionField.Equals(value))
                {
                    transmissionClassVersionField = value;
                    OnPropertyChanged("TransmissionClassVersion");
                }
            }
        }

        [XmlIgnore]
        public bool TransmissionClassVersionSpecified
        {
            get
            {
                return transmissionClassVersionFieldSpecified;
            }
            set
            {
                if (!transmissionClassVersionFieldSpecified.Equals(value))
                {
                    transmissionClassVersionFieldSpecified = value;
                    OnPropertyChanged("TransmissionClassVersionSpecified");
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
