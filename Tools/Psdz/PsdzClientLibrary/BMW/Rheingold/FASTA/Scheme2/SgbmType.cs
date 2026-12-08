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
    public class SgbmType : INotifyPropertyChanged
    {
        private string classIdField;

        private string classField;

        private string numberField;

        private string versionField;

        [XmlElement(IsNullable = true)]
        public string ClassId
        {
            get
            {
                return classIdField;
            }
            set
            {
                if (classIdField != null)
                {
                    if (!classIdField.Equals(value))
                    {
                        classIdField = value;
                        OnPropertyChanged("ClassId");
                    }
                }
                else
                {
                    classIdField = value;
                    OnPropertyChanged("ClassId");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string Class
        {
            get
            {
                return classField;
            }
            set
            {
                if (classField != null)
                {
                    if (!classField.Equals(value))
                    {
                        classField = value;
                        OnPropertyChanged("Class");
                    }
                }
                else
                {
                    classField = value;
                    OnPropertyChanged("Class");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string Number
        {
            get
            {
                return numberField;
            }
            set
            {
                if (numberField != null)
                {
                    if (!numberField.Equals(value))
                    {
                        numberField = value;
                        OnPropertyChanged("Number");
                    }
                }
                else
                {
                    numberField = value;
                    OnPropertyChanged("Number");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string Version
        {
            get
            {
                return versionField;
            }
            set
            {
                if (versionField != null)
                {
                    if (!versionField.Equals(value))
                    {
                        versionField = value;
                        OnPropertyChanged("Version");
                    }
                }
                else
                {
                    versionField = value;
                    OnPropertyChanged("Version");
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
