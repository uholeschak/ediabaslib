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
    public class EcuDetailsType : INotifyPropertyChanged
    {
        private string ecuGroupNameField;

        private string baseVariantField;

        private string eccoNameField;

        private string logisticsTypeField;

        private EcuDetailsTypeEnablingCodeList enablingCodeListField;

        private ObservableCollection<LcSwitchListTypeLcSwitch> lcSwitchListField;

        private EcuDetailsTypeEcuType ecuTypeField;

        private string ecuCategoryNameField;

        private string ecuRepresentativeNameField;

        private string diagnosticIndexField;

        private string ecuDFVersionField;

        public string EcuGroupName
        {
            get
            {
                return ecuGroupNameField;
            }
            set
            {
                if (ecuGroupNameField != null)
                {
                    if (!ecuGroupNameField.Equals(value))
                    {
                        ecuGroupNameField = value;
                        OnPropertyChanged("EcuGroupName");
                    }
                }
                else
                {
                    ecuGroupNameField = value;
                    OnPropertyChanged("EcuGroupName");
                }
            }
        }

        public string BaseVariant
        {
            get
            {
                return baseVariantField;
            }
            set
            {
                if (baseVariantField != null)
                {
                    if (!baseVariantField.Equals(value))
                    {
                        baseVariantField = value;
                        OnPropertyChanged("BaseVariant");
                    }
                }
                else
                {
                    baseVariantField = value;
                    OnPropertyChanged("BaseVariant");
                }
            }
        }

        public string EccoName
        {
            get
            {
                return eccoNameField;
            }
            set
            {
                if (eccoNameField != null)
                {
                    if (!eccoNameField.Equals(value))
                    {
                        eccoNameField = value;
                        OnPropertyChanged("EccoName");
                    }
                }
                else
                {
                    eccoNameField = value;
                    OnPropertyChanged("EccoName");
                }
            }
        }

        public string LogisticsType
        {
            get
            {
                return logisticsTypeField;
            }
            set
            {
                if (logisticsTypeField != null)
                {
                    if (!logisticsTypeField.Equals(value))
                    {
                        logisticsTypeField = value;
                        OnPropertyChanged("LogisticsType");
                    }
                }
                else
                {
                    logisticsTypeField = value;
                    OnPropertyChanged("LogisticsType");
                }
            }
        }

        public EcuDetailsTypeEnablingCodeList EnablingCodeList
        {
            get
            {
                return enablingCodeListField;
            }
            set
            {
                if (enablingCodeListField != null)
                {
                    if (!enablingCodeListField.Equals(value))
                    {
                        enablingCodeListField = value;
                        OnPropertyChanged("EnablingCodeList");
                    }
                }
                else
                {
                    enablingCodeListField = value;
                    OnPropertyChanged("EnablingCodeList");
                }
            }
        }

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

        public EcuDetailsTypeEcuType EcuType
        {
            get
            {
                return ecuTypeField;
            }
            set
            {
                if (!ecuTypeField.Equals(value))
                {
                    ecuTypeField = value;
                    OnPropertyChanged("EcuType");
                }
            }
        }

        public string EcuCategoryName
        {
            get
            {
                return ecuCategoryNameField;
            }
            set
            {
                if (ecuCategoryNameField != null)
                {
                    if (!ecuCategoryNameField.Equals(value))
                    {
                        ecuCategoryNameField = value;
                        OnPropertyChanged("EcuCategoryName");
                    }
                }
                else
                {
                    ecuCategoryNameField = value;
                    OnPropertyChanged("EcuCategoryName");
                }
            }
        }

        public string EcuRepresentativeName
        {
            get
            {
                return ecuRepresentativeNameField;
            }
            set
            {
                if (ecuRepresentativeNameField != null)
                {
                    if (!ecuRepresentativeNameField.Equals(value))
                    {
                        ecuRepresentativeNameField = value;
                        OnPropertyChanged("EcuRepresentativeName");
                    }
                }
                else
                {
                    ecuRepresentativeNameField = value;
                    OnPropertyChanged("EcuRepresentativeName");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string DiagnosticIndex
        {
            get
            {
                return diagnosticIndexField;
            }
            set
            {
                if (diagnosticIndexField != null)
                {
                    if (!diagnosticIndexField.Equals(value))
                    {
                        diagnosticIndexField = value;
                        OnPropertyChanged("DiagnosticIndex");
                    }
                }
                else
                {
                    diagnosticIndexField = value;
                    OnPropertyChanged("DiagnosticIndex");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string EcuDFVersion
        {
            get
            {
                return ecuDFVersionField;
            }
            set
            {
                if (ecuDFVersionField != null)
                {
                    if (!ecuDFVersionField.Equals(value))
                    {
                        ecuDFVersionField = value;
                        OnPropertyChanged("EcuDFVersion");
                    }
                }
                else
                {
                    ecuDFVersionField = value;
                    OnPropertyChanged("EcuDFVersion");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public EcuDetailsType()
        {
            lcSwitchListField = new ObservableCollection<LcSwitchListTypeLcSwitch>();
            enablingCodeListField = new EcuDetailsTypeEnablingCodeList();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
