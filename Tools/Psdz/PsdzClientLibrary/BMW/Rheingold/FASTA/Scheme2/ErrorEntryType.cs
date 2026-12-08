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
    public class ErrorEntryType : INotifyPropertyChanged
    {
        private string textField;

        private string sourceField;

        private string unitField;

        private DateTime timestampField;

        private bool timestampFieldSpecified;

        private string codeField;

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

        public string Unit
        {
            get
            {
                return unitField;
            }
            set
            {
                if (unitField != null)
                {
                    if (!unitField.Equals(value))
                    {
                        unitField = value;
                        OnPropertyChanged("Unit");
                    }
                }
                else
                {
                    unitField = value;
                    OnPropertyChanged("Unit");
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

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
