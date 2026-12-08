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
    public class WarningType : INotifyPropertyChanged
    {
        private string sourceField;

        private string categoryField;

        private string textField;

        private string originalValueField;

        private string substituteValueField;

        private string xLinkField;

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

        public string Category
        {
            get
            {
                return categoryField;
            }
            set
            {
                if (categoryField != null)
                {
                    if (!categoryField.Equals(value))
                    {
                        categoryField = value;
                        OnPropertyChanged("Category");
                    }
                }
                else
                {
                    categoryField = value;
                    OnPropertyChanged("Category");
                }
            }
        }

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

        public string OriginalValue
        {
            get
            {
                return originalValueField;
            }
            set
            {
                if (originalValueField != null)
                {
                    if (!originalValueField.Equals(value))
                    {
                        originalValueField = value;
                        OnPropertyChanged("OriginalValue");
                    }
                }
                else
                {
                    originalValueField = value;
                    OnPropertyChanged("OriginalValue");
                }
            }
        }

        public string SubstituteValue
        {
            get
            {
                return substituteValueField;
            }
            set
            {
                if (substituteValueField != null)
                {
                    if (!substituteValueField.Equals(value))
                    {
                        substituteValueField = value;
                        OnPropertyChanged("SubstituteValue");
                    }
                }
                else
                {
                    substituteValueField = value;
                    OnPropertyChanged("SubstituteValue");
                }
            }
        }

        [XmlAttribute]
        public string XLink
        {
            get
            {
                return xLinkField;
            }
            set
            {
                if (xLinkField != null)
                {
                    if (!xLinkField.Equals(value))
                    {
                        xLinkField = value;
                        OnPropertyChanged("XLink");
                    }
                }
                else
                {
                    xLinkField = value;
                    OnPropertyChanged("XLink");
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
