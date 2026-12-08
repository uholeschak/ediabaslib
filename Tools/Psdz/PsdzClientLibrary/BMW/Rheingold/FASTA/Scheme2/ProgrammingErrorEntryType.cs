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
    public class ProgrammingErrorEntryType : INotifyPropertyChanged
    {
        private string textField;

        private string sourceField;

        private ObservableCollection<ProgrammingErrorEntryTypeContextItem> contextInfoField;

        private string codeField;

        private string errorIdField;

        private string causeField;

        public string Text
        {
            get
            {
                return textField;
            }
            set
            {
                if (textField != null)
                {
                    if (!textField.Equals(value))
                    {
                        textField = value;
                        OnPropertyChanged("Text");
                    }
                }
                else
                {
                    textField = value;
                    OnPropertyChanged("Text");
                }
            }
        }

        public string Source
        {
            get
            {
                return sourceField;
            }
            set
            {
                if (sourceField != null)
                {
                    if (!sourceField.Equals(value))
                    {
                        sourceField = value;
                        OnPropertyChanged("Source");
                    }
                }
                else
                {
                    sourceField = value;
                    OnPropertyChanged("Source");
                }
            }
        }

        [XmlArrayItem("ContextItem", IsNullable = false)]
        public ObservableCollection<ProgrammingErrorEntryTypeContextItem> ContextInfo
        {
            get
            {
                return contextInfoField;
            }
            set
            {
                if (contextInfoField != null)
                {
                    if (!contextInfoField.Equals(value))
                    {
                        contextInfoField = value;
                        OnPropertyChanged("ContextInfo");
                    }
                }
                else
                {
                    contextInfoField = value;
                    OnPropertyChanged("ContextInfo");
                }
            }
        }

        [XmlAttribute]
        public string Code
        {
            get
            {
                return codeField;
            }
            set
            {
                if (codeField != null)
                {
                    if (!codeField.Equals(value))
                    {
                        codeField = value;
                        OnPropertyChanged("Code");
                    }
                }
                else
                {
                    codeField = value;
                    OnPropertyChanged("Code");
                }
            }
        }

        [XmlAttribute]
        public string ErrorId
        {
            get
            {
                return errorIdField;
            }
            set
            {
                if (errorIdField != null)
                {
                    if (!errorIdField.Equals(value))
                    {
                        errorIdField = value;
                        OnPropertyChanged("ErrorId");
                    }
                }
                else
                {
                    errorIdField = value;
                    OnPropertyChanged("ErrorId");
                }
            }
        }

        [XmlAttribute]
        public string Cause
        {
            get
            {
                return causeField;
            }
            set
            {
                if (causeField != null)
                {
                    if (!causeField.Equals(value))
                    {
                        causeField = value;
                        OnPropertyChanged("Cause");
                    }
                }
                else
                {
                    causeField = value;
                    OnPropertyChanged("Cause");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public ProgrammingErrorEntryType()
        {
            contextInfoField = new ObservableCollection<ProgrammingErrorEntryTypeContextItem>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
