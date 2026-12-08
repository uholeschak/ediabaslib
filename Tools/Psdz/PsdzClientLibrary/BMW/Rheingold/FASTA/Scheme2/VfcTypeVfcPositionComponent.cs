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
    public class VfcTypeVfcPositionComponent : INotifyPropertyChanged
    {
        private string vfcPositionCodeField;

        private string vfcPositionTypeField;

        public string VfcPositionCode
        {
            get
            {
                return vfcPositionCodeField;
            }
            set
            {
                if (vfcPositionCodeField != null)
                {
                    if (!vfcPositionCodeField.Equals(value))
                    {
                        vfcPositionCodeField = value;
                        OnPropertyChanged("VfcPositionCode");
                    }
                }
                else
                {
                    vfcPositionCodeField = value;
                    OnPropertyChanged("VfcPositionCode");
                }
            }
        }

        [XmlAttribute]
        public string VfcPositionType
        {
            get
            {
                return vfcPositionTypeField;
            }
            set
            {
                if (vfcPositionTypeField != null)
                {
                    if (!vfcPositionTypeField.Equals(value))
                    {
                        vfcPositionTypeField = value;
                        OnPropertyChanged("VfcPositionType");
                    }
                }
                else
                {
                    vfcPositionTypeField = value;
                    OnPropertyChanged("VfcPositionType");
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
