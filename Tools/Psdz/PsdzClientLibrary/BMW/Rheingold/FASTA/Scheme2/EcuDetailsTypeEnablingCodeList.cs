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
    public class EcuDetailsTypeEnablingCodeList : INotifyPropertyChanged
    {
        private ObservableCollection<EnablingCodeStatusType> enablingCodeField;

        private string rootCertStatusField;

        private string sigCertStatusField;

        private string swSigStatusField;

        [XmlElement("EnablingCode")]
        public ObservableCollection<EnablingCodeStatusType> EnablingCode
        {
            get
            {
                return enablingCodeField;
            }
            set
            {
                if (enablingCodeField != null)
                {
                    if (!enablingCodeField.Equals(value))
                    {
                        enablingCodeField = value;
                        OnPropertyChanged("EnablingCode");
                    }
                }
                else
                {
                    enablingCodeField = value;
                    OnPropertyChanged("EnablingCode");
                }
            }
        }

        [XmlAttribute]
        public string RootCertStatus
        {
            get
            {
                return rootCertStatusField;
            }
            set
            {
                if (rootCertStatusField != null)
                {
                    if (!rootCertStatusField.Equals(value))
                    {
                        rootCertStatusField = value;
                        OnPropertyChanged("RootCertStatus");
                    }
                }
                else
                {
                    rootCertStatusField = value;
                    OnPropertyChanged("RootCertStatus");
                }
            }
        }

        [XmlAttribute]
        public string SigCertStatus
        {
            get
            {
                return sigCertStatusField;
            }
            set
            {
                if (sigCertStatusField != null)
                {
                    if (!sigCertStatusField.Equals(value))
                    {
                        sigCertStatusField = value;
                        OnPropertyChanged("SigCertStatus");
                    }
                }
                else
                {
                    sigCertStatusField = value;
                    OnPropertyChanged("SigCertStatus");
                }
            }
        }

        [XmlAttribute]
        public string SwSigStatus
        {
            get
            {
                return swSigStatusField;
            }
            set
            {
                if (swSigStatusField != null)
                {
                    if (!swSigStatusField.Equals(value))
                    {
                        swSigStatusField = value;
                        OnPropertyChanged("SwSigStatus");
                    }
                }
                else
                {
                    swSigStatusField = value;
                    OnPropertyChanged("SwSigStatus");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public EcuDetailsTypeEnablingCodeList()
        {
            enablingCodeField = new ObservableCollection<EnablingCodeStatusType>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
