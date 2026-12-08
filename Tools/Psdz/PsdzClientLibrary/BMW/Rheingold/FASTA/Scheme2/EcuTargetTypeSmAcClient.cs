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
    public class EcuTargetTypeSmAcClient : INotifyPropertyChanged
    {
        private string ecuVariantField;

        private string diagnosticAddressField;

        private ObservableCollection<EcuTargetTypeSmAcClientEcuFullName> ecuFullNameField;

        private ObservableCollection<SgbmType> sgbmIdListField;

        public string EcuVariant
        {
            get
            {
                return ecuVariantField;
            }
            set
            {
                if (ecuVariantField != null)
                {
                    if (!ecuVariantField.Equals(value))
                    {
                        ecuVariantField = value;
                        OnPropertyChanged("EcuVariant");
                    }
                }
                else
                {
                    ecuVariantField = value;
                    OnPropertyChanged("EcuVariant");
                }
            }
        }

        public string DiagnosticAddress
        {
            get
            {
                return diagnosticAddressField;
            }
            set
            {
                if (diagnosticAddressField != null)
                {
                    if (!diagnosticAddressField.Equals(value))
                    {
                        diagnosticAddressField = value;
                        OnPropertyChanged("DiagnosticAddress");
                    }
                }
                else
                {
                    diagnosticAddressField = value;
                    OnPropertyChanged("DiagnosticAddress");
                }
            }
        }

        [XmlElement("EcuFullName")]
        public ObservableCollection<EcuTargetTypeSmAcClientEcuFullName> EcuFullName
        {
            get
            {
                return ecuFullNameField;
            }
            set
            {
                if (ecuFullNameField != null)
                {
                    if (!ecuFullNameField.Equals(value))
                    {
                        ecuFullNameField = value;
                        OnPropertyChanged("EcuFullName");
                    }
                }
                else
                {
                    ecuFullNameField = value;
                    OnPropertyChanged("EcuFullName");
                }
            }
        }

        [XmlArrayItem("SgbmId", IsNullable = false)]
        public ObservableCollection<SgbmType> SgbmIdList
        {
            get
            {
                return sgbmIdListField;
            }
            set
            {
                if (sgbmIdListField != null)
                {
                    if (!sgbmIdListField.Equals(value))
                    {
                        sgbmIdListField = value;
                        OnPropertyChanged("SgbmIdList");
                    }
                }
                else
                {
                    sgbmIdListField = value;
                    OnPropertyChanged("SgbmIdList");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public EcuTargetTypeSmAcClient()
        {
            sgbmIdListField = new ObservableCollection<SgbmType>();
            ecuFullNameField = new ObservableCollection<EcuTargetTypeSmAcClientEcuFullName>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
