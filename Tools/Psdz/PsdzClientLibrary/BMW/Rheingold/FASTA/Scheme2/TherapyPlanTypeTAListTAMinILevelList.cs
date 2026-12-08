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
    public class TherapyPlanTypeTAListTAMinILevelList : INotifyPropertyChanged
    {
        private ObservableCollection<string> minILevelField;

        [XmlElement("MinILevel")]
        public ObservableCollection<string> MinILevel
        {
            get
            {
                return minILevelField;
            }
            set
            {
                if (minILevelField != null)
                {
                    if (!minILevelField.Equals(value))
                    {
                        minILevelField = value;
                        OnPropertyChanged("MinILevel");
                    }
                }
                else
                {
                    minILevelField = value;
                    OnPropertyChanged("MinILevel");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TherapyPlanTypeTAListTAMinILevelList()
        {
            minILevelField = new ObservableCollection<string>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
