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
    public class FaultListType : INotifyPropertyChanged
    {
        private ObservableCollection<FaultListTypeEcu> faultMemoryListField;

        private ObservableCollection<ServiceFaultType> serviceFaultListField;

        private ObservableCollection<FaultPatternFaultlistType> faultPatternListField;

        private ObservableCollection<CcMessageType> ccMessageListField;

        [XmlArrayItem("Ecu", IsNullable = false)]
        public ObservableCollection<FaultListTypeEcu> FaultMemoryList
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

        [XmlArrayItem("ServiceFault", IsNullable = false)]
        public ObservableCollection<ServiceFaultType> ServiceFaultList
        {
            get
            {
                return serviceFaultListField;
            }
            set
            {
                if (serviceFaultListField != null)
                {
                    if (!serviceFaultListField.Equals(value))
                    {
                        serviceFaultListField = value;
                        OnPropertyChanged("ServiceFaultList");
                    }
                }
                else
                {
                    serviceFaultListField = value;
                    OnPropertyChanged("ServiceFaultList");
                }
            }
        }

        [XmlArrayItem("FaultPattern", IsNullable = false)]
        public ObservableCollection<FaultPatternFaultlistType> FaultPatternList
        {
            get
            {
                return faultPatternListField;
            }
            set
            {
                if (faultPatternListField != null)
                {
                    if (!faultPatternListField.Equals(value))
                    {
                        faultPatternListField = value;
                        OnPropertyChanged("FaultPatternList");
                    }
                }
                else
                {
                    faultPatternListField = value;
                    OnPropertyChanged("FaultPatternList");
                }
            }
        }

        [XmlArrayItem("CcMessage", IsNullable = false)]
        public ObservableCollection<CcMessageType> CcMessageList
        {
            get
            {
                return ccMessageListField;
            }
            set
            {
                if (ccMessageListField != null)
                {
                    if (!ccMessageListField.Equals(value))
                    {
                        ccMessageListField = value;
                        OnPropertyChanged("CcMessageList");
                    }
                }
                else
                {
                    ccMessageListField = value;
                    OnPropertyChanged("CcMessageList");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public FaultListType()
        {
            ccMessageListField = new ObservableCollection<CcMessageType>();
            faultPatternListField = new ObservableCollection<FaultPatternFaultlistType>();
            serviceFaultListField = new ObservableCollection<ServiceFaultType>();
            faultMemoryListField = new ObservableCollection<FaultListTypeEcu>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
