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
    public class VfcTypeVfcObservation : INotifyPropertyChanged
    {
        private string vfcObservationCodeField;

        private string vfcObservationTypeField;

        public string VfcObservationCode
        {
            get
            {
                return vfcObservationCodeField;
            }
            set
            {
                if (vfcObservationCodeField != null)
                {
                    if (!vfcObservationCodeField.Equals(value))
                    {
                        vfcObservationCodeField = value;
                        OnPropertyChanged("VfcObservationCode");
                    }
                }
                else
                {
                    vfcObservationCodeField = value;
                    OnPropertyChanged("VfcObservationCode");
                }
            }
        }

        [XmlAttribute]
        public string VfcObservationType
        {
            get
            {
                return vfcObservationTypeField;
            }
            set
            {
                if (vfcObservationTypeField != null)
                {
                    if (!vfcObservationTypeField.Equals(value))
                    {
                        vfcObservationTypeField = value;
                        OnPropertyChanged("VfcObservationType");
                    }
                }
                else
                {
                    vfcObservationTypeField = value;
                    OnPropertyChanged("VfcObservationType");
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
