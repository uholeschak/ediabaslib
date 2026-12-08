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
    public class CurrentContextType : INotifyPropertyChanged
    {
        private CurrentContextTypeVehicle vehicleField;

        private ObservableCollection<CurrentContextTypeEcu> ecuListField;

        private ObservableCollection<ServiceFaultType> serviceFaultListField;

        private ObservableCollection<FaultPatternFaultlistType> faultPatternListField;

        private ObservableCollection<CcMessageType> ccMessageListField;

        private string ecuScopeField;

        private string backendConnectionField;

        public CurrentContextTypeVehicle Vehicle
        {
            get
            {
                return vehicleField;
            }
            set
            {
                if (vehicleField != null)
                {
                    if (!vehicleField.Equals(value))
                    {
                        vehicleField = value;
                        OnPropertyChanged("Vehicle");
                    }
                }
                else
                {
                    vehicleField = value;
                    OnPropertyChanged("Vehicle");
                }
            }
        }

        [XmlArrayItem("Ecu", IsNullable = false)]
        public ObservableCollection<CurrentContextTypeEcu> EcuList
        {
            get
            {
                return ecuListField;
            }
            set
            {
                if (ecuListField != null)
                {
                    if (!ecuListField.Equals(value))
                    {
                        ecuListField = value;
                        OnPropertyChanged("EcuList");
                    }
                }
                else
                {
                    ecuListField = value;
                    OnPropertyChanged("EcuList");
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

        [XmlAttribute]
        public string EcuScope
        {
            get
            {
                return ecuScopeField;
            }
            set
            {
                if (ecuScopeField != null)
                {
                    if (!ecuScopeField.Equals(value))
                    {
                        ecuScopeField = value;
                        OnPropertyChanged("EcuScope");
                    }
                }
                else
                {
                    ecuScopeField = value;
                    OnPropertyChanged("EcuScope");
                }
            }
        }

        [XmlAttribute]
        public string BackendConnection
        {
            get
            {
                return backendConnectionField;
            }
            set
            {
                if (backendConnectionField != null)
                {
                    if (!backendConnectionField.Equals(value))
                    {
                        backendConnectionField = value;
                        OnPropertyChanged("BackendConnection");
                    }
                }
                else
                {
                    backendConnectionField = value;
                    OnPropertyChanged("BackendConnection");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public CurrentContextType()
        {
            ccMessageListField = new ObservableCollection<CcMessageType>();
            faultPatternListField = new ObservableCollection<FaultPatternFaultlistType>();
            serviceFaultListField = new ObservableCollection<ServiceFaultType>();
            ecuListField = new ObservableCollection<CurrentContextTypeEcu>();
            vehicleField = new CurrentContextTypeVehicle();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
