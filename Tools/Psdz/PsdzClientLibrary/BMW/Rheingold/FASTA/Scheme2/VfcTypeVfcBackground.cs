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
    public class VfcTypeVfcBackground : INotifyPropertyChanged
    {
        private string vfcBackgroundCodeField;

        private string vfcBackgroundTypeField;

        public string VfcBackgroundCode
        {
            get
            {
                return vfcBackgroundCodeField;
            }
            set
            {
                if (vfcBackgroundCodeField != null)
                {
                    if (!vfcBackgroundCodeField.Equals(value))
                    {
                        vfcBackgroundCodeField = value;
                        OnPropertyChanged("VfcBackgroundCode");
                    }
                }
                else
                {
                    vfcBackgroundCodeField = value;
                    OnPropertyChanged("VfcBackgroundCode");
                }
            }
        }

        [XmlAttribute]
        public string VfcBackgroundType
        {
            get
            {
                return vfcBackgroundTypeField;
            }
            set
            {
                if (vfcBackgroundTypeField != null)
                {
                    if (!vfcBackgroundTypeField.Equals(value))
                    {
                        vfcBackgroundTypeField = value;
                        OnPropertyChanged("VfcBackgroundType");
                    }
                }
                else
                {
                    vfcBackgroundTypeField = value;
                    OnPropertyChanged("VfcBackgroundType");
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
