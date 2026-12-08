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
    public class LcSwitchResultTypeEcu : EcuIdentShortType, INotifyPropertyChanged
    {
        private ObservableCollection<LcSwitchListTypeLcSwitch> lcSwitchListField;

        [XmlArrayItem("LcSwitch", IsNullable = false)]
        public ObservableCollection<LcSwitchListTypeLcSwitch> LcSwitchList
        {
            get
            {
                return lcSwitchListField;
            }
            set
            {
                if (lcSwitchListField != null)
                {
                    if (!lcSwitchListField.Equals(value))
                    {
                        lcSwitchListField = value;
                        OnPropertyChanged("LcSwitchList");
                    }
                }
                else
                {
                    lcSwitchListField = value;
                    OnPropertyChanged("LcSwitchList");
                }
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        public LcSwitchResultTypeEcu()
        {
            lcSwitchListField = new ObservableCollection<LcSwitchListTypeLcSwitch>();
        }

        public new virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
