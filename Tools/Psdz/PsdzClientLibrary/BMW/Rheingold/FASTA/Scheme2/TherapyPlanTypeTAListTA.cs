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
    public class TherapyPlanTypeTAListTA : INotifyPropertyChanged
    {
        private string tANumberField;

        private TherapyPlanTypeTAListTATATitle tATitleField;

        private bool isDoneField;

        private TherapyPlanTypeTAListTAMinILevelList minILevelListField;

        private TherapyPlanTypeTAListTADiagnosisCodeList diagnosisCodeListField;

        public string TANumber
        {
            get
            {
                return tANumberField;
            }
            set
            {
                if (tANumberField != null)
                {
                    if (!tANumberField.Equals(value))
                    {
                        tANumberField = value;
                        OnPropertyChanged("TANumber");
                    }
                }
                else
                {
                    tANumberField = value;
                    OnPropertyChanged("TANumber");
                }
            }
        }

        public TherapyPlanTypeTAListTATATitle TATitle
        {
            get
            {
                return tATitleField;
            }
            set
            {
                if (tATitleField != null)
                {
                    if (!tATitleField.Equals(value))
                    {
                        tATitleField = value;
                        OnPropertyChanged("TATitle");
                    }
                }
                else
                {
                    tATitleField = value;
                    OnPropertyChanged("TATitle");
                }
            }
        }

        public bool IsDone
        {
            get
            {
                return isDoneField;
            }
            set
            {
                if (!isDoneField.Equals(value))
                {
                    isDoneField = value;
                    OnPropertyChanged("IsDone");
                }
            }
        }

        public TherapyPlanTypeTAListTAMinILevelList MinILevelList
        {
            get
            {
                return minILevelListField;
            }
            set
            {
                if (minILevelListField != null)
                {
                    if (!minILevelListField.Equals(value))
                    {
                        minILevelListField = value;
                        OnPropertyChanged("MinILevelList");
                    }
                }
                else
                {
                    minILevelListField = value;
                    OnPropertyChanged("MinILevelList");
                }
            }
        }

        public TherapyPlanTypeTAListTADiagnosisCodeList DiagnosisCodeList
        {
            get
            {
                return diagnosisCodeListField;
            }
            set
            {
                if (diagnosisCodeListField != null)
                {
                    if (!diagnosisCodeListField.Equals(value))
                    {
                        diagnosisCodeListField = value;
                        OnPropertyChanged("DiagnosisCodeList");
                    }
                }
                else
                {
                    diagnosisCodeListField = value;
                    OnPropertyChanged("DiagnosisCodeList");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TherapyPlanTypeTAListTA()
        {
            diagnosisCodeListField = new TherapyPlanTypeTAListTADiagnosisCodeList();
            minILevelListField = new TherapyPlanTypeTAListTAMinILevelList();
            tATitleField = new TherapyPlanTypeTAListTATATitle();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
