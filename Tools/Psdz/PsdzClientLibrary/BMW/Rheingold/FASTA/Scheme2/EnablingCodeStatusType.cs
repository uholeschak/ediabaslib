using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class EnablingCodeStatusType : EnablingCodeType, INotifyPropertyChanged
    {
        private string vinField;

        private string statusHexField;

        private string statusField;

        [XmlAttribute]
        public string Vin
        {
            get
            {
                return vinField;
            }
            set
            {
                if (vinField != null)
                {
                    if (!vinField.Equals(value))
                    {
                        vinField = value;
                        OnPropertyChanged("Vin");
                    }
                }
                else
                {
                    vinField = value;
                    OnPropertyChanged("Vin");
                }
            }
        }

        [XmlAttribute]
        public string StatusHex
        {
            get
            {
                return statusHexField;
            }
            set
            {
                if (statusHexField != null)
                {
                    if (!statusHexField.Equals(value))
                    {
                        statusHexField = value;
                        OnPropertyChanged("StatusHex");
                    }
                }
                else
                {
                    statusHexField = value;
                    OnPropertyChanged("StatusHex");
                }
            }
        }

        [XmlAttribute]
        public string Status
        {
            get
            {
                return statusField;
            }
            set
            {
                if (statusField != null)
                {
                    if (!statusField.Equals(value))
                    {
                        statusField = value;
                        OnPropertyChanged("Status");
                    }
                }
                else
                {
                    statusField = value;
                    OnPropertyChanged("Status");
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
