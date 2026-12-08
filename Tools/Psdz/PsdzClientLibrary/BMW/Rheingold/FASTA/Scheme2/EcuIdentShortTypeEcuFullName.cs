using System;
using BMW.Rheingold.CoreFramework;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class EcuIdentShortTypeEcuFullName : INotifyPropertyChanged
    {
        private string languageField = ConfigSettings.CurrentUICulture;

        private string valueField;

        [XmlAttribute(DataType = "language")]
        public string Language
        {
            get
            {
                return languageField;
            }
            set
            {
                if (languageField != null)
                {
                    if (!languageField.Equals(value))
                    {
                        languageField = value;
                        OnPropertyChanged("Language");
                    }
                }
                else
                {
                    languageField = value;
                    OnPropertyChanged("Language");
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
