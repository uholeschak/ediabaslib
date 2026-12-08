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
    public class FaultPatternFaultlistTypeVfc : VfcType, INotifyPropertyChanged
    {
        private string sourceField;

        [XmlAttribute]
        public string Source
        {
            get
            {
                return sourceField;
            }
            set
            {
                if (sourceField != null)
                {
                    if (!sourceField.Equals(value))
                    {
                        sourceField = value;
                        OnPropertyChanged("Source");
                    }
                }
                else
                {
                    sourceField = value;
                    OnPropertyChanged("Source");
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
