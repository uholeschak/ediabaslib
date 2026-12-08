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
    public class LcSwitchListTypeLcSwitch : INotifyPropertyChanged
    {
        private string lcsNumberField;

        private string lcsNumberTextField;

        private string lcsValueField;

        private string lcsValueTextField;

        public string LcsNumber
        {
            get
            {
                return lcsNumberField;
            }
            set
            {
                if (lcsNumberField != null)
                {
                    if (!lcsNumberField.Equals(value))
                    {
                        lcsNumberField = value;
                        OnPropertyChanged("LcsNumber");
                    }
                }
                else
                {
                    lcsNumberField = value;
                    OnPropertyChanged("LcsNumber");
                }
            }
        }

        public string LcsNumberText
        {
            get
            {
                return lcsNumberTextField;
            }
            set
            {
                if (lcsNumberTextField != null)
                {
                    if (!lcsNumberTextField.Equals(value))
                    {
                        lcsNumberTextField = value;
                        OnPropertyChanged("LcsNumberText");
                    }
                }
                else
                {
                    lcsNumberTextField = value;
                    OnPropertyChanged("LcsNumberText");
                }
            }
        }

        public string LcsValue
        {
            get
            {
                return lcsValueField;
            }
            set
            {
                if (lcsValueField != null)
                {
                    if (!lcsValueField.Equals(value))
                    {
                        lcsValueField = value;
                        OnPropertyChanged("LcsValue");
                    }
                }
                else
                {
                    lcsValueField = value;
                    OnPropertyChanged("LcsValue");
                }
            }
        }

        public string LcsValueText
        {
            get
            {
                return lcsValueTextField;
            }
            set
            {
                if (lcsValueTextField != null)
                {
                    if (!lcsValueTextField.Equals(value))
                    {
                        lcsValueTextField = value;
                        OnPropertyChanged("LcsValueText");
                    }
                }
                else
                {
                    lcsValueTextField = value;
                    OnPropertyChanged("LcsValueText");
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
