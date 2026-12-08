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
    public class EngineType : INotifyPropertyChanged
    {
        private string modellField;

        private string techniqueField;

        private string powerClassField;

        private string versionField;

        private string termField;

        private string positionField;

        public string Modell
        {
            get
            {
                return modellField;
            }
            set
            {
                if (modellField != null)
                {
                    if (!modellField.Equals(value))
                    {
                        modellField = value;
                        OnPropertyChanged("Modell");
                    }
                }
                else
                {
                    modellField = value;
                    OnPropertyChanged("Modell");
                }
            }
        }

        public string Technique
        {
            get
            {
                return techniqueField;
            }
            set
            {
                if (techniqueField != null)
                {
                    if (!techniqueField.Equals(value))
                    {
                        techniqueField = value;
                        OnPropertyChanged("Technique");
                    }
                }
                else
                {
                    techniqueField = value;
                    OnPropertyChanged("Technique");
                }
            }
        }

        public string PowerClass
        {
            get
            {
                return powerClassField;
            }
            set
            {
                if (powerClassField != null)
                {
                    if (!powerClassField.Equals(value))
                    {
                        powerClassField = value;
                        OnPropertyChanged("PowerClass");
                    }
                }
                else
                {
                    powerClassField = value;
                    OnPropertyChanged("PowerClass");
                }
            }
        }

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

        public string Term
        {
            get
            {
                return termField;
            }
            set
            {
                if (termField != null)
                {
                    if (!termField.Equals(value))
                    {
                        termField = value;
                        OnPropertyChanged("Term");
                    }
                }
                else
                {
                    termField = value;
                    OnPropertyChanged("Term");
                }
            }
        }

        public string Position
        {
            get
            {
                return positionField;
            }
            set
            {
                if (positionField != null)
                {
                    if (!positionField.Equals(value))
                    {
                        positionField = value;
                        OnPropertyChanged("Position");
                    }
                }
                else
                {
                    positionField = value;
                    OnPropertyChanged("Position");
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
