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
    public class FaultListTypeEcu : EcuIdentShortType, INotifyPropertyChanged
    {
        private ObservableCollection<FaultMemoryDisplayType> faultMemoryField;

        [XmlElement("FaultMemory")]
        public ObservableCollection<FaultMemoryDisplayType> FaultMemory
        {
            get
            {
                return faultMemoryField;
            }
            set
            {
                if (faultMemoryField != null)
                {
                    if (!faultMemoryField.Equals(value))
                    {
                        faultMemoryField = value;
                        OnPropertyChanged("FaultMemory");
                    }
                }
                else
                {
                    faultMemoryField = value;
                    OnPropertyChanged("FaultMemory");
                }
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        public FaultListTypeEcu()
        {
            faultMemoryField = new ObservableCollection<FaultMemoryDisplayType>();
        }

        public new virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

