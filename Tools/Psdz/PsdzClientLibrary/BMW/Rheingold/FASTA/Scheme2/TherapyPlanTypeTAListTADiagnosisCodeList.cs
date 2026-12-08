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
    public class TherapyPlanTypeTAListTADiagnosisCodeList : INotifyPropertyChanged
    {
        private ObservableCollection<TherapyPlanTypeTAListTADiagnosisCodeListDiagnosisCodeInfo> diagnosisCodeInfoField;

        [XmlElement("DiagnosisCodeInfo")]
        public ObservableCollection<TherapyPlanTypeTAListTADiagnosisCodeListDiagnosisCodeInfo> DiagnosisCodeInfo
        {
            get
            {
                return diagnosisCodeInfoField;
            }
            set
            {
                if (diagnosisCodeInfoField != null)
                {
                    if (!diagnosisCodeInfoField.Equals(value))
                    {
                        diagnosisCodeInfoField = value;
                        OnPropertyChanged("DiagnosisCodeInfo");
                    }
                }
                else
                {
                    diagnosisCodeInfoField = value;
                    OnPropertyChanged("DiagnosisCodeInfo");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TherapyPlanTypeTAListTADiagnosisCodeList()
        {
            diagnosisCodeInfoField = new ObservableCollection<TherapyPlanTypeTAListTADiagnosisCodeListDiagnosisCodeInfo>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
