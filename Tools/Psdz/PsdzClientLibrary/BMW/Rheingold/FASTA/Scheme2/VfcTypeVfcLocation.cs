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
    public class VfcTypeVfcLocation : INotifyPropertyChanged
    {
        private string vfcLocationCodeField;

        private string vfcLocationTypeField;

        public string VfcLocationCode
        {
            get
            {
                return vfcLocationCodeField;
            }
            set
            {
                if (vfcLocationCodeField != null)
                {
                    if (!vfcLocationCodeField.Equals(value))
                    {
                        vfcLocationCodeField = value;
                        OnPropertyChanged("VfcLocationCode");
                    }
                }
                else
                {
                    vfcLocationCodeField = value;
                    OnPropertyChanged("VfcLocationCode");
                }
            }
        }

        [XmlAttribute]
        public string VfcLocationType
        {
            get
            {
                return vfcLocationTypeField;
            }
            set
            {
                if (vfcLocationTypeField != null)
                {
                    if (!vfcLocationTypeField.Equals(value))
                    {
                        vfcLocationTypeField = value;
                        OnPropertyChanged("VfcLocationType");
                    }
                }
                else
                {
                    vfcLocationTypeField = value;
                    OnPropertyChanged("VfcLocationType");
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
