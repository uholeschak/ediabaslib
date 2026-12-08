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
    public class EcuIdentForActionType : INotifyPropertyChanged
    {
        private string ecuDFVariantField;

        private string ecuVariantField;

        private string diagnosticAddressField;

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

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
