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
    public class ServiceFaultType : FaultMemoryType, INotifyPropertyChanged
    {
        private object itemField;

        [XmlElement("Ecu", typeof(EcuIdentShortType))]
        [XmlElement("EcuDFGroup", typeof(string))]
        public object Item
        {
            get
            {
                return itemField;
            }
            set
            {
                if (itemField != null)
                {
                    if (!itemField.Equals(value))
                    {
                        itemField = value;
                        OnPropertyChanged("Item");
                    }
                }
                else
                {
                    itemField = value;
                    OnPropertyChanged("Item");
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
