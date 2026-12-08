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
    public class TherapyPlanTypeReferences : INotifyPropertyChanged
    {
        private string basedOnTherapyPlanIdField;

        private string basedOnCurrentContextField;

        private string basedOnTargetContextField;

        private string finalContextField;

        [XmlAttribute]
        public string BasedOnTherapyPlanId
        {
            get
            {
                return basedOnTherapyPlanIdField;
            }
            set
            {
                if (basedOnTherapyPlanIdField != null)
                {
                    if (!basedOnTherapyPlanIdField.Equals(value))
                    {
                        basedOnTherapyPlanIdField = value;
                        OnPropertyChanged("BasedOnTherapyPlanId");
                    }
                }
                else
                {
                    basedOnTherapyPlanIdField = value;
                    OnPropertyChanged("BasedOnTherapyPlanId");
                }
            }
        }

        [XmlAttribute]
        public string BasedOnCurrentContext
        {
            get
            {
                return basedOnCurrentContextField;
            }
            set
            {
                if (basedOnCurrentContextField != null)
                {
                    if (!basedOnCurrentContextField.Equals(value))
                    {
                        basedOnCurrentContextField = value;
                        OnPropertyChanged("BasedOnCurrentContext");
                    }
                }
                else
                {
                    basedOnCurrentContextField = value;
                    OnPropertyChanged("BasedOnCurrentContext");
                }
            }
        }

        [XmlAttribute]
        public string BasedOnTargetContext
        {
            get
            {
                return basedOnTargetContextField;
            }
            set
            {
                if (basedOnTargetContextField != null)
                {
                    if (!basedOnTargetContextField.Equals(value))
                    {
                        basedOnTargetContextField = value;
                        OnPropertyChanged("BasedOnTargetContext");
                    }
                }
                else
                {
                    basedOnTargetContextField = value;
                    OnPropertyChanged("BasedOnTargetContext");
                }
            }
        }

        [XmlAttribute]
        public string FinalContext
        {
            get
            {
                return finalContextField;
            }
            set
            {
                if (finalContextField != null)
                {
                    if (!finalContextField.Equals(value))
                    {
                        finalContextField = value;
                        OnPropertyChanged("FinalContext");
                    }
                }
                else
                {
                    finalContextField = value;
                    OnPropertyChanged("FinalContext");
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
