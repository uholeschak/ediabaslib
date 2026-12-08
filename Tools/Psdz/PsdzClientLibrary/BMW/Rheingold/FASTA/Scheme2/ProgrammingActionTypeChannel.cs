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
    public class ProgrammingActionTypeChannel : INotifyPropertyChanged
    {
        private bool usedField;

        private bool usedFieldSpecified;

        private string valueField;

        [XmlAttribute]
        public bool Used
        {
            get
            {
                return usedField;
            }
            set
            {
                if (!usedField.Equals(value))
                {
                    usedField = value;
                    OnPropertyChanged("Used");
                }
            }
        }

        [XmlIgnore]
        public bool UsedSpecified
        {
            get
            {
                return usedFieldSpecified;
            }
            set
            {
                if (!usedFieldSpecified.Equals(value))
                {
                    usedFieldSpecified = value;
                    OnPropertyChanged("UsedSpecified");
                }
            }
        }

        [XmlText]
        public string Value
        {
            get
            {
                return valueField;
            }
            set
            {
                if (valueField != null)
                {
                    if (!valueField.Equals(value))
                    {
                        valueField = value;
                        OnPropertyChanged("Value");
                    }
                }
                else
                {
                    valueField = value;
                    OnPropertyChanged("Value");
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
