using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [XmlInclude(typeof(EcuType))]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class EcuTargetType : EcuIdentShortType, INotifyPropertyChanged
    {
        private EcuDetailsType detailField;

        private EcuElectricSystemType electricSystemField;

        private bool isSmAcArchitectureField;

        private bool isSmAcArchitectureFieldSpecified;

        private ObservableCollection<EcuTargetTypeSmAcClient> smAcClientListField;

        public EcuDetailsType Detail
        {
            get
            {
                return detailField;
            }
            set
            {
                if (detailField != null)
                {
                    if (!detailField.Equals(value))
                    {
                        detailField = value;
                        OnPropertyChanged("Detail");
                    }
                }
                else
                {
                    detailField = value;
                    OnPropertyChanged("Detail");
                }
            }
        }

        public EcuElectricSystemType ElectricSystem
        {
            get
            {
                return electricSystemField;
            }
            set
            {
                if (electricSystemField != null)
                {
                    if (!electricSystemField.Equals(value))
                    {
                        electricSystemField = value;
                        OnPropertyChanged("ElectricSystem");
                    }
                }
                else
                {
                    electricSystemField = value;
                    OnPropertyChanged("ElectricSystem");
                }
            }
        }

        public bool IsSmAcArchitecture
        {
            get
            {
                return isSmAcArchitectureField;
            }
            set
            {
                if (!isSmAcArchitectureField.Equals(value))
                {
                    isSmAcArchitectureField = value;
                    OnPropertyChanged("IsSmAcArchitecture");
                }
            }
        }

        [XmlIgnore]
        public bool IsSmAcArchitectureSpecified
        {
            get
            {
                return isSmAcArchitectureFieldSpecified;
            }
            set
            {
                if (!isSmAcArchitectureFieldSpecified.Equals(value))
                {
                    isSmAcArchitectureFieldSpecified = value;
                    OnPropertyChanged("IsSmAcArchitectureSpecified");
                }
            }
        }

        [XmlArrayItem("SmAcClient", IsNullable = false)]
        public ObservableCollection<EcuTargetTypeSmAcClient> SmAcClientList
        {
            get
            {
                return smAcClientListField;
            }
            set
            {
                if (smAcClientListField != null)
                {
                    if (!smAcClientListField.Equals(value))
                    {
                        smAcClientListField = value;
                        OnPropertyChanged("SmAcClientList");
                    }
                }
                else
                {
                    smAcClientListField = value;
                    OnPropertyChanged("SmAcClientList");
                }
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        public EcuTargetType()
        {
            smAcClientListField = new ObservableCollection<EcuTargetTypeSmAcClient>();
            electricSystemField = new EcuElectricSystemType();
            detailField = new EcuDetailsType();
        }

        public new virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
