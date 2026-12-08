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
    public class EcuTypeExtendedDetailsCarbUnit : INotifyPropertyChanged
    {
        private string cvnField;

        private string calIdField;

        [XmlAttribute]
        public string Cvn
        {
            get
            {
                return cvnField;
            }
            set
            {
                if (cvnField != null)
                {
                    if (!cvnField.Equals(value))
                    {
                        cvnField = value;
                        OnPropertyChanged("Cvn");
                    }
                }
                else
                {
                    cvnField = value;
                    OnPropertyChanged("Cvn");
                }
            }
        }

        [XmlAttribute]
        public string CalId
        {
            get
            {
                return calIdField;
            }
            set
            {
                if (calIdField != null)
                {
                    if (!calIdField.Equals(value))
                    {
                        calIdField = value;
                        OnPropertyChanged("CalId");
                    }
                }
                else
                {
                    calIdField = value;
                    OnPropertyChanged("CalId");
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
