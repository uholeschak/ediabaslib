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
    public class FaultMemoryDisplayTypeEnvironmentalCondition : INotifyPropertyChanged
    {
        private ObservableCollection<FaultMemoryDisplayTypeEnvironmentalConditionCondition> conditionField;

        private ObservableCollection<FaultMemoryDisplayTypeEnvironmentalConditionFaultMemoryEntry> faultMemoryEntryField;

        [XmlElement("Condition")]
        public ObservableCollection<FaultMemoryDisplayTypeEnvironmentalConditionCondition> Condition
        {
            get
            {
                return conditionField;
            }
            set
            {
                if (conditionField != null)
                {
                    if (!conditionField.Equals(value))
                    {
                        conditionField = value;
                        OnPropertyChanged("Condition");
                    }
                }
                else
                {
                    conditionField = value;
                    OnPropertyChanged("Condition");
                }
            }
        }

        [XmlElement("FaultMemoryEntry")]
        public ObservableCollection<FaultMemoryDisplayTypeEnvironmentalConditionFaultMemoryEntry> FaultMemoryEntry
        {
            get
            {
                return faultMemoryEntryField;
            }
            set
            {
                if (faultMemoryEntryField != null)
                {
                    if (!faultMemoryEntryField.Equals(value))
                    {
                        faultMemoryEntryField = value;
                        OnPropertyChanged("FaultMemoryEntry");
                    }
                }
                else
                {
                    faultMemoryEntryField = value;
                    OnPropertyChanged("FaultMemoryEntry");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public FaultMemoryDisplayTypeEnvironmentalCondition()
        {
            faultMemoryEntryField = new ObservableCollection<FaultMemoryDisplayTypeEnvironmentalConditionFaultMemoryEntry>();
            conditionField = new ObservableCollection<FaultMemoryDisplayTypeEnvironmentalConditionCondition>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
