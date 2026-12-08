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
    public class CurrentContextTypeVehicleDistance : INotifyPropertyChanged
    {
        private string unitField;

        private int valueField;

        [XmlAttribute]
        [DefaultValue("km")]
        public string Unit
        {
            get
            {
                return unitField;
            }
            set
            {
                if (unitField != null)
                {
                    if (!unitField.Equals(value))
                    {
                        unitField = value;
                        OnPropertyChanged("Unit");
                    }
                }
                else
                {
                    unitField = value;
                    OnPropertyChanged("Unit");
                }
            }
        }

        [XmlText]
        public int Value
        {
            get
            {
                return valueField;
            }
            set
            {
                if (!valueField.Equals(value))
                {
                    valueField = value;
                    OnPropertyChanged("Value");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public CurrentContextTypeVehicleDistance()
        {
            unitField = "km";
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
