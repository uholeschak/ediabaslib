using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class FaultMemoryDisplayTypeFaultProperty : INotifyPropertyChanged
    {
        private ObservableCollection<FaultMemoryDisplayTypeFaultPropertyName> nameField;

        private ObservableCollection<FaultMemoryDisplayTypeFaultPropertyValue> valueField;

        [XmlElement("name")]
        public ObservableCollection<FaultMemoryDisplayTypeFaultPropertyName> name
        {
            get
            {
                return nameField;
            }
            set
            {
                if (nameField != null)
                {
                    if (!nameField.Equals(value))
                    {
                        nameField = value;
                        OnPropertyChanged("name");
                    }
                }
                else
                {
                    nameField = value;
                    OnPropertyChanged("name");
                }
            }
        }

        [XmlElement("value")]
        public ObservableCollection<FaultMemoryDisplayTypeFaultPropertyValue> value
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
                        OnPropertyChanged("value");
                    }
                }
                else
                {
                    valueField = value;
                    OnPropertyChanged("value");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public FaultMemoryDisplayTypeFaultProperty()
        {
            valueField = new ObservableCollection<FaultMemoryDisplayTypeFaultPropertyValue>();
            nameField = new ObservableCollection<FaultMemoryDisplayTypeFaultPropertyName>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
