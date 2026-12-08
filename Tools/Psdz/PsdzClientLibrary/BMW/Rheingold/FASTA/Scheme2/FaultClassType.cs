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
    public class FaultClassType : INotifyPropertyChanged
    {
        private int faultClassField;

        private int faultGroupField;

        private bool faultGroupFieldSpecified;

        private ObservableCollection<FaultClassTypeFaultGroupDescription> faultGroupDescriptionField;

        public int FaultClass
        {
            get
            {
                return faultClassField;
            }
            set
            {
                if (!faultClassField.Equals(value))
                {
                    faultClassField = value;
                    OnPropertyChanged("FaultClass");
                }
            }
        }

        public int FaultGroup
        {
            get
            {
                return faultGroupField;
            }
            set
            {
                if (!faultGroupField.Equals(value))
                {
                    faultGroupField = value;
                    OnPropertyChanged("FaultGroup");
                }
            }
        }

        [XmlIgnore]
        public bool FaultGroupSpecified
        {
            get
            {
                return faultGroupFieldSpecified;
            }
            set
            {
                if (!faultGroupFieldSpecified.Equals(value))
                {
                    faultGroupFieldSpecified = value;
                    OnPropertyChanged("FaultGroupSpecified");
                }
            }
        }

        [XmlElement("FaultGroupDescription")]
        public ObservableCollection<FaultClassTypeFaultGroupDescription> FaultGroupDescription
        {
            get
            {
                return faultGroupDescriptionField;
            }
            set
            {
                if (faultGroupDescriptionField != null)
                {
                    if (!faultGroupDescriptionField.Equals(value))
                    {
                        faultGroupDescriptionField = value;
                        OnPropertyChanged("FaultGroupDescription");
                    }
                }
                else
                {
                    faultGroupDescriptionField = value;
                    OnPropertyChanged("FaultGroupDescription");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public FaultClassType()
        {
            faultGroupDescriptionField = new ObservableCollection<FaultClassTypeFaultGroupDescription>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
