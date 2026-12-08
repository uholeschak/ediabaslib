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
    public class ProgrammingActionTypeDescription : INotifyPropertyChanged
    {
        private string criterionField;

        private string currentField;

        private string targetField;

        [XmlAttribute]
        public string Criterion
        {
            get
            {
                return criterionField;
            }
            set
            {
                if (criterionField != null)
                {
                    if (!criterionField.Equals(value))
                    {
                        criterionField = value;
                        OnPropertyChanged("Criterion");
                    }
                }
                else
                {
                    criterionField = value;
                    OnPropertyChanged("Criterion");
                }
            }
        }

        [XmlAttribute]
        public string Current
        {
            get
            {
                return currentField;
            }
            set
            {
                if (currentField != null)
                {
                    if (!currentField.Equals(value))
                    {
                        currentField = value;
                        OnPropertyChanged("Current");
                    }
                }
                else
                {
                    currentField = value;
                    OnPropertyChanged("Current");
                }
            }
        }

        [XmlAttribute]
        public string Target
        {
            get
            {
                return targetField;
            }
            set
            {
                if (targetField != null)
                {
                    if (!targetField.Equals(value))
                    {
                        targetField = value;
                        OnPropertyChanged("Target");
                    }
                }
                else
                {
                    targetField = value;
                    OnPropertyChanged("Target");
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
