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
    public class EcuType : EcuTargetType, INotifyPropertyChanged
    {
        private EcuUifType uifField;

        private bool kisuField;

        private bool kisuFieldSpecified;

        private ObservableCollection<FaultMemoryDisplayType> faultMemoryListField;

        private EcuTypeExtendedDetails extendedDetailsField;

        public EcuUifType Uif
        {
            get
            {
                return uifField;
            }
            set
            {
                if (uifField != null)
                {
                    if (!uifField.Equals(value))
                    {
                        uifField = value;
                        OnPropertyChanged("Uif");
                    }
                }
                else
                {
                    uifField = value;
                    OnPropertyChanged("Uif");
                }
            }
        }

        public bool Kisu
        {
            get
            {
                return kisuField;
            }
            set
            {
                if (!kisuField.Equals(value))
                {
                    kisuField = value;
                    OnPropertyChanged("Kisu");
                }
            }
        }

        [XmlIgnore]
        public bool KisuSpecified
        {
            get
            {
                return kisuFieldSpecified;
            }
            set
            {
                if (!kisuFieldSpecified.Equals(value))
                {
                    kisuFieldSpecified = value;
                    OnPropertyChanged("KisuSpecified");
                }
            }
        }

        [XmlArrayItem("FaultMemory", IsNullable = false)]
        public ObservableCollection<FaultMemoryDisplayType> FaultMemoryList
        {
            get
            {
                return faultMemoryListField;
            }
            set
            {
                if (faultMemoryListField != null)
                {
                    if (!faultMemoryListField.Equals(value))
                    {
                        faultMemoryListField = value;
                        OnPropertyChanged("FaultMemoryList");
                    }
                }
                else
                {
                    faultMemoryListField = value;
                    OnPropertyChanged("FaultMemoryList");
                }
            }
        }

        public EcuTypeExtendedDetails ExtendedDetails
        {
            get
            {
                return extendedDetailsField;
            }
            set
            {
                if (extendedDetailsField != null)
                {
                    if (!extendedDetailsField.Equals(value))
                    {
                        extendedDetailsField = value;
                        OnPropertyChanged("ExtendedDetails");
                    }
                }
                else
                {
                    extendedDetailsField = value;
                    OnPropertyChanged("ExtendedDetails");
                }
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        public EcuType()
        {
            extendedDetailsField = new EcuTypeExtendedDetails();
            faultMemoryListField = new ObservableCollection<FaultMemoryDisplayType>();
            uifField = new EcuUifType();
        }

        public new virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
