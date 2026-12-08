using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [XmlInclude(typeof(EcuTargetType))]
    [XmlInclude(typeof(EcuType))]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class EcuIdentShortType : INotifyPropertyChanged
    {
        private string ecuDFVariantField;

        private string ecuVariantField;

        private string diagnosticAddressField;

        private string diagnosticSubAddressField;

        private ObservableCollection<EcuIdentShortTypeEcuFullName> ecuFullNameField;

        public string EcuDFVariant
        {
            get
            {
                return ecuDFVariantField;
            }
            set
            {
                if (ecuDFVariantField != null)
                {
                    if (!ecuDFVariantField.Equals(value))
                    {
                        ecuDFVariantField = value;
                        OnPropertyChanged("EcuDFVariant");
                    }
                }
                else
                {
                    ecuDFVariantField = value;
                    OnPropertyChanged("EcuDFVariant");
                }
            }
        }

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

        public string DiagnosticSubAddress
        {
            get
            {
                return diagnosticSubAddressField;
            }
            set
            {
                if (diagnosticSubAddressField != null)
                {
                    if (!diagnosticSubAddressField.Equals(value))
                    {
                        diagnosticSubAddressField = value;
                        OnPropertyChanged("DiagnosticSubAddress");
                    }
                }
                else
                {
                    diagnosticSubAddressField = value;
                    OnPropertyChanged("DiagnosticSubAddress");
                }
            }
        }

        [XmlElement("EcuFullName")]
        public ObservableCollection<EcuIdentShortTypeEcuFullName> EcuFullName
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

        public event PropertyChangedEventHandler PropertyChanged;

        public EcuIdentShortType()
        {
            ecuFullNameField = new ObservableCollection<EcuIdentShortTypeEcuFullName>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
