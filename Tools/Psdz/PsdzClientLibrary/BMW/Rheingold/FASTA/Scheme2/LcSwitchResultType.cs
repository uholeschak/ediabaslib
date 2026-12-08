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
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class LcSwitchResultType : INotifyPropertyChanged
    {
        private ObservableCollection<LcSwitchResultTypeEcu> ecuField;

        [XmlElement("Ecu")]
        public ObservableCollection<LcSwitchResultTypeEcu> Ecu
        {
            get
            {
                return ecuField;
            }
            set
            {
                if (ecuField != null)
                {
                    if (!ecuField.Equals(value))
                    {
                        ecuField = value;
                        OnPropertyChanged("Ecu");
                    }
                }
                else
                {
                    ecuField = value;
                    OnPropertyChanged("Ecu");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public LcSwitchResultType()
        {
            ecuField = new ObservableCollection<LcSwitchResultTypeEcu>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
