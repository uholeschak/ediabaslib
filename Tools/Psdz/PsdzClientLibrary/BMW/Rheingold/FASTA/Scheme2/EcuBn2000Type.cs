using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class EcuBn2000Type : INotifyPropertyChanged
    {
        private string codingIndexField;

        private string variantIndexField;

        private string hwIdField;

        private string hwPartNumberField;

        private string zusBauNrField;

        private string ecuDataReferenceField;

        private string ecuProgramReferenceField;

        private string swidMcvField;

        private string swidFsvField;

        private string swidOsvField;

        private string swidResField;

        [XmlElement(IsNullable = true)]
        public string CodingIndex
        {
            get
            {
                return codingIndexField;
            }
            set
            {
                if (codingIndexField != null)
                {
                    if (!codingIndexField.Equals(value))
                    {
                        codingIndexField = value;
                        OnPropertyChanged("CodingIndex");
                    }
                }
                else
                {
                    codingIndexField = value;
                    OnPropertyChanged("CodingIndex");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string VariantIndex
        {
            get
            {
                return variantIndexField;
            }
            set
            {
                if (variantIndexField != null)
                {
                    if (!variantIndexField.Equals(value))
                    {
                        variantIndexField = value;
                        OnPropertyChanged("VariantIndex");
                    }
                }
                else
                {
                    variantIndexField = value;
                    OnPropertyChanged("VariantIndex");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string HwId
        {
            get
            {
                return hwIdField;
            }
            set
            {
                if (hwIdField != null)
                {
                    if (!hwIdField.Equals(value))
                    {
                        hwIdField = value;
                        OnPropertyChanged("HwId");
                    }
                }
                else
                {
                    hwIdField = value;
                    OnPropertyChanged("HwId");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string HwPartNumber
        {
            get
            {
                return hwPartNumberField;
            }
            set
            {
                if (hwPartNumberField != null)
                {
                    if (!hwPartNumberField.Equals(value))
                    {
                        hwPartNumberField = value;
                        OnPropertyChanged("HwPartNumber");
                    }
                }
                else
                {
                    hwPartNumberField = value;
                    OnPropertyChanged("HwPartNumber");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string ZusBauNr
        {
            get
            {
                return zusBauNrField;
            }
            set
            {
                if (zusBauNrField != null)
                {
                    if (!zusBauNrField.Equals(value))
                    {
                        zusBauNrField = value;
                        OnPropertyChanged("ZusBauNr");
                    }
                }
                else
                {
                    zusBauNrField = value;
                    OnPropertyChanged("ZusBauNr");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string EcuDataReference
        {
            get
            {
                return ecuDataReferenceField;
            }
            set
            {
                if (ecuDataReferenceField != null)
                {
                    if (!ecuDataReferenceField.Equals(value))
                    {
                        ecuDataReferenceField = value;
                        OnPropertyChanged("EcuDataReference");
                    }
                }
                else
                {
                    ecuDataReferenceField = value;
                    OnPropertyChanged("EcuDataReference");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string EcuProgramReference
        {
            get
            {
                return ecuProgramReferenceField;
            }
            set
            {
                if (ecuProgramReferenceField != null)
                {
                    if (!ecuProgramReferenceField.Equals(value))
                    {
                        ecuProgramReferenceField = value;
                        OnPropertyChanged("EcuProgramReference");
                    }
                }
                else
                {
                    ecuProgramReferenceField = value;
                    OnPropertyChanged("EcuProgramReference");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string SwidMcv
        {
            get
            {
                return swidMcvField;
            }
            set
            {
                if (swidMcvField != null)
                {
                    if (!swidMcvField.Equals(value))
                    {
                        swidMcvField = value;
                        OnPropertyChanged("SwidMcv");
                    }
                }
                else
                {
                    swidMcvField = value;
                    OnPropertyChanged("SwidMcv");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string SwidFsv
        {
            get
            {
                return swidFsvField;
            }
            set
            {
                if (swidFsvField != null)
                {
                    if (!swidFsvField.Equals(value))
                    {
                        swidFsvField = value;
                        OnPropertyChanged("SwidFsv");
                    }
                }
                else
                {
                    swidFsvField = value;
                    OnPropertyChanged("SwidFsv");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string SwidOsv
        {
            get
            {
                return swidOsvField;
            }
            set
            {
                if (swidOsvField != null)
                {
                    if (!swidOsvField.Equals(value))
                    {
                        swidOsvField = value;
                        OnPropertyChanged("SwidOsv");
                    }
                }
                else
                {
                    swidOsvField = value;
                    OnPropertyChanged("SwidOsv");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string SwidRes
        {
            get
            {
                return swidResField;
            }
            set
            {
                if (swidResField != null)
                {
                    if (!swidResField.Equals(value))
                    {
                        swidResField = value;
                        OnPropertyChanged("SwidRes");
                    }
                }
                else
                {
                    swidResField = value;
                    OnPropertyChanged("SwidRes");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
