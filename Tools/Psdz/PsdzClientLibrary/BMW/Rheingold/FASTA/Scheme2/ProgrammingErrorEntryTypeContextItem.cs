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
    public class ProgrammingErrorEntryTypeContextItem : INotifyPropertyChanged
    {
        private string keyField;

        private string valueField;

        [XmlAttribute]
        public string Key
        {
            get
            {
                return keyField;
            }
            set
            {
                if (keyField != null)
                {
                    if (!keyField.Equals(value))
                    {
                        keyField = value;
                        OnPropertyChanged("Key");
                    }
                }
                else
                {
                    keyField = value;
                    OnPropertyChanged("Key");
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
