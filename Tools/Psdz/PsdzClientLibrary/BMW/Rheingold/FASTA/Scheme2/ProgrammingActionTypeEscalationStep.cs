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
    public class ProgrammingActionTypeEscalationStep : INotifyPropertyChanged
    {
        private ObservableCollection<ProgrammingErrorEntryType> errorListField;

        private ActionresultType actionresultField;

        private int stepField;

        private DateTime startTimeField;

        private bool startTimeFieldSpecified;

        private DateTime endTimeField;

        private bool endTimeFieldSpecified;

        [XmlArrayItem("Error", IsNullable = false)]
        public ObservableCollection<ProgrammingErrorEntryType> ErrorList
        {
            get
            {
                return errorListField;
            }
            set
            {
                if (errorListField != null)
                {
                    if (!errorListField.Equals(value))
                    {
                        errorListField = value;
                        OnPropertyChanged("ErrorList");
                    }
                }
                else
                {
                    errorListField = value;
                    OnPropertyChanged("ErrorList");
                }
            }
        }

        [XmlAttribute]
        public ActionresultType Actionresult
        {
            get
            {
                return actionresultField;
            }
            set
            {
                if (!actionresultField.Equals(value))
                {
                    actionresultField = value;
                    OnPropertyChanged("Actionresult");
                }
            }
        }

        [XmlAttribute]
        public int Step
        {
            get
            {
                return stepField;
            }
            set
            {
                if (!stepField.Equals(value))
                {
                    stepField = value;
                    OnPropertyChanged("Step");
                }
            }
        }

        [XmlAttribute]
        public DateTime StartTime
        {
            get
            {
                return startTimeField;
            }
            set
            {
                if (!startTimeField.Equals(value))
                {
                    startTimeField = value;
                    OnPropertyChanged("StartTime");
                }
            }
        }

        [XmlIgnore]
        public bool StartTimeSpecified
        {
            get
            {
                return startTimeFieldSpecified;
            }
            set
            {
                if (!startTimeFieldSpecified.Equals(value))
                {
                    startTimeFieldSpecified = value;
                    OnPropertyChanged("StartTimeSpecified");
                }
            }
        }

        [XmlAttribute]
        public DateTime EndTime
        {
            get
            {
                return endTimeField;
            }
            set
            {
                if (!endTimeField.Equals(value))
                {
                    endTimeField = value;
                    OnPropertyChanged("EndTime");
                }
            }
        }

        [XmlIgnore]
        public bool EndTimeSpecified
        {
            get
            {
                return endTimeFieldSpecified;
            }
            set
            {
                if (!endTimeFieldSpecified.Equals(value))
                {
                    endTimeFieldSpecified = value;
                    OnPropertyChanged("EndTimeSpecified");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public ProgrammingActionTypeEscalationStep()
        {
            errorListField = new ObservableCollection<ProgrammingErrorEntryType>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

