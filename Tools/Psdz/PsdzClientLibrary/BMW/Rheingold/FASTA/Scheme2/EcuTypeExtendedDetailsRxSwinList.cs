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
    public class EcuTypeExtendedDetailsRxSwinList : INotifyPropertyChanged
    {
        private ObservableCollection<string> rxSwinField;

        [XmlElement("RxSwin")]
        public ObservableCollection<string> RxSwin
        {
            get
            {
                return rxSwinField;
            }
            set
            {
                if (rxSwinField != null)
                {
                    if (!rxSwinField.Equals(value))
                    {
                        rxSwinField = value;
                        OnPropertyChanged("RxSwin");
                    }
                }
                else
                {
                    rxSwinField = value;
                    OnPropertyChanged("RxSwin");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public EcuTypeExtendedDetailsRxSwinList()
        {
            rxSwinField = new ObservableCollection<string>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

