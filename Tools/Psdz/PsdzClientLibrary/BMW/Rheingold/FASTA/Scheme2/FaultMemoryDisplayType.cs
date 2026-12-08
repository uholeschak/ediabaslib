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
    public class FaultMemoryDisplayType : FaultMemoryType, INotifyPropertyChanged
    {
        private int existsNoField;

        private bool existsNoFieldSpecified;

        private ObservableCollection<FaultMemoryDisplayTypeExistsText> existsTextField;

        private DateTime timestampField;

        private bool timestampFieldSpecified;

        private FaultMemoryDisplayTypeFKB fKBField;

        private ObservableCollection<FaultMemoryDisplayTypeEnvironmentalCondition> environmentalConditionListField;

        private ObservableCollection<FaultMemoryDisplayTypeFaultProperty> faultPropertyListField;

        public int ExistsNo
        {
            get
            {
                return existsNoField;
            }
            set
            {
                if (!existsNoField.Equals(value))
                {
                    existsNoField = value;
                    OnPropertyChanged("ExistsNo");
                }
            }
        }

        [XmlIgnore]
        public bool ExistsNoSpecified
        {
            get
            {
                return existsNoFieldSpecified;
            }
            set
            {
                if (!existsNoFieldSpecified.Equals(value))
                {
                    existsNoFieldSpecified = value;
                    OnPropertyChanged("ExistsNoSpecified");
                }
            }
        }

        [XmlElement("ExistsText")]
        public ObservableCollection<FaultMemoryDisplayTypeExistsText> ExistsText
        {
            get
            {
                return existsTextField;
            }
            set
            {
                if (existsTextField != null)
                {
                    if (!existsTextField.Equals(value))
                    {
                        existsTextField = value;
                        OnPropertyChanged("ExistsText");
                    }
                }
                else
                {
                    existsTextField = value;
                    OnPropertyChanged("ExistsText");
                }
            }
        }

        public DateTime Timestamp
        {
            get
            {
                return timestampField;
            }
            set
            {
                if (!timestampField.Equals(value))
                {
                    timestampField = value;
                    OnPropertyChanged("Timestamp");
                }
            }
        }

        [XmlIgnore]
        public bool TimestampSpecified
        {
            get
            {
                return timestampFieldSpecified;
            }
            set
            {
                if (!timestampFieldSpecified.Equals(value))
                {
                    timestampFieldSpecified = value;
                    OnPropertyChanged("TimestampSpecified");
                }
            }
        }

        public FaultMemoryDisplayTypeFKB FKB
        {
            get
            {
                return fKBField;
            }
            set
            {
                if (fKBField != null)
                {
                    if (!fKBField.Equals(value))
                    {
                        fKBField = value;
                        OnPropertyChanged("FKB");
                    }
                }
                else
                {
                    fKBField = value;
                    OnPropertyChanged("FKB");
                }
            }
        }

        [XmlArrayItem("EnvironmentalCondition", IsNullable = false)]
        public ObservableCollection<FaultMemoryDisplayTypeEnvironmentalCondition> EnvironmentalConditionList
        {
            get
            {
                return environmentalConditionListField;
            }
            set
            {
                if (environmentalConditionListField != null)
                {
                    if (!environmentalConditionListField.Equals(value))
                    {
                        environmentalConditionListField = value;
                        OnPropertyChanged("EnvironmentalConditionList");
                    }
                }
                else
                {
                    environmentalConditionListField = value;
                    OnPropertyChanged("EnvironmentalConditionList");
                }
            }
        }

        [XmlArrayItem("FaultProperty", IsNullable = false)]
        public ObservableCollection<FaultMemoryDisplayTypeFaultProperty> FaultPropertyList
        {
            get
            {
                return faultPropertyListField;
            }
            set
            {
                if (faultPropertyListField != null)
                {
                    if (!faultPropertyListField.Equals(value))
                    {
                        faultPropertyListField = value;
                        OnPropertyChanged("FaultPropertyList");
                    }
                }
                else
                {
                    faultPropertyListField = value;
                    OnPropertyChanged("FaultPropertyList");
                }
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        public FaultMemoryDisplayType()
        {
            faultPropertyListField = new ObservableCollection<FaultMemoryDisplayTypeFaultProperty>();
            environmentalConditionListField = new ObservableCollection<FaultMemoryDisplayTypeEnvironmentalCondition>();
            fKBField = new FaultMemoryDisplayTypeFKB();
            existsTextField = new ObservableCollection<FaultMemoryDisplayTypeExistsText>();
        }

        public new virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
