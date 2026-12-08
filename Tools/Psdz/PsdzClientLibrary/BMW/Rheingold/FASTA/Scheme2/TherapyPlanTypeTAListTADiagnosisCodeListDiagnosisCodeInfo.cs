using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class TherapyPlanTypeTAListTADiagnosisCodeListDiagnosisCodeInfo : INotifyPropertyChanged
    {
        private string diagnosisCodeField;

        private TherapyPlanTypeTAListTADiagnosisCodeListDiagnosisCodeInfoDiagnosisCodeTitle diagnosisCodeTitleField;

        public string DiagnosisCode
        {
            get
            {
                return diagnosisCodeField;
            }
            set
            {
                if (diagnosisCodeField != null)
                {
                    if (!diagnosisCodeField.Equals(value))
                    {
                        diagnosisCodeField = value;
                        OnPropertyChanged("DiagnosisCode");
                    }
                }
                else
                {
                    diagnosisCodeField = value;
                    OnPropertyChanged("DiagnosisCode");
                }
            }
        }

        public TherapyPlanTypeTAListTADiagnosisCodeListDiagnosisCodeInfoDiagnosisCodeTitle DiagnosisCodeTitle
        {
            get
            {
                return diagnosisCodeTitleField;
            }
            set
            {
                if (diagnosisCodeTitleField != null)
                {
                    if (!diagnosisCodeTitleField.Equals(value))
                    {
                        diagnosisCodeTitleField = value;
                        OnPropertyChanged("DiagnosisCodeTitle");
                    }
                }
                else
                {
                    diagnosisCodeTitleField = value;
                    OnPropertyChanged("DiagnosisCodeTitle");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TherapyPlanTypeTAListTADiagnosisCodeListDiagnosisCodeInfo()
        {
            diagnosisCodeTitleField = new TherapyPlanTypeTAListTADiagnosisCodeListDiagnosisCodeInfoDiagnosisCodeTitle();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
