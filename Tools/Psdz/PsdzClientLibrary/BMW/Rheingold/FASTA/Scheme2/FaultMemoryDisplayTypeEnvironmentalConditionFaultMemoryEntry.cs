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
    public class FaultMemoryDisplayTypeEnvironmentalConditionFaultMemoryEntry : INotifyPropertyChanged
    {
        private string recordField;

        private string unitField;

        private string valueField;

        [XmlAttribute]
        public string record
        {
            get
            {
                return recordField;
            }
            set
            {
                if (recordField != null)
                {
                    if (!recordField.Equals(value))
                    {
                        recordField = value;
                        OnPropertyChanged("record");
                    }
                }
                else
                {
                    recordField = value;
                    OnPropertyChanged("record");
                }
            }
        }

        [XmlAttribute]
        public string unit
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
                        OnPropertyChanged("unit");
                    }
                }
                else
                {
                    unitField = value;
                    OnPropertyChanged("unit");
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
