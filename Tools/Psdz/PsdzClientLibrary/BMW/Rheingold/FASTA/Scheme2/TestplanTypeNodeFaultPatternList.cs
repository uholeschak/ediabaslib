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
    public class TestplanTypeNodeFaultPatternList : INotifyPropertyChanged
    {
        private ObservableCollection<FaultPatternTestplanType> faultPatternField;

        [XmlElement("FaultPattern")]
        public ObservableCollection<FaultPatternTestplanType> FaultPattern
        {
            get
            {
                return faultPatternField;
            }
            set
            {
                if (faultPatternField != null)
                {
                    if (!faultPatternField.Equals(value))
                    {
                        faultPatternField = value;
                        OnPropertyChanged("FaultPattern");
                    }
                }
                else
                {
                    faultPatternField = value;
                    OnPropertyChanged("FaultPattern");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TestplanTypeNodeFaultPatternList()
        {
            faultPatternField = new ObservableCollection<FaultPatternTestplanType>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
