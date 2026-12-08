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
    public class TherapyPlanTypeTAList : INotifyPropertyChanged
    {
        private ObservableCollection<TherapyPlanTypeTAListTA> taField;

        [XmlElement("TA")]
        public ObservableCollection<TherapyPlanTypeTAListTA> TA
        {
            get
            {
                return taField;
            }
            set
            {
                if (taField != null)
                {
                    if (!taField.Equals(value))
                    {
                        taField = value;
                        OnPropertyChanged("TA");
                    }
                }
                else
                {
                    taField = value;
                    OnPropertyChanged("TA");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TherapyPlanTypeTAList()
        {
            taField = new ObservableCollection<TherapyPlanTypeTAListTA>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

