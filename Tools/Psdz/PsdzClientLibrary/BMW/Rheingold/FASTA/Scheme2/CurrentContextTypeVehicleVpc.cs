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
    public class CurrentContextTypeVehicleVpc : INotifyPropertyChanged
    {
        private int vpcVersionField;

        private bool vpcVersionFieldSpecified;

        private string vpcChecksumField;

        public int VpcVersion
        {
            get
            {
                return vpcVersionField;
            }
            set
            {
                if (!vpcVersionField.Equals(value))
                {
                    vpcVersionField = value;
                    OnPropertyChanged("VpcVersion");
                }
            }
        }

        [XmlIgnore]
        public bool VpcVersionSpecified
        {
            get
            {
                return vpcVersionFieldSpecified;
            }
            set
            {
                if (!vpcVersionFieldSpecified.Equals(value))
                {
                    vpcVersionFieldSpecified = value;
                    OnPropertyChanged("VpcVersionSpecified");
                }
            }
        }

        public string VpcChecksum
        {
            get
            {
                return vpcChecksumField;
            }
            set
            {
                if (vpcChecksumField != null)
                {
                    if (!vpcChecksumField.Equals(value))
                    {
                        vpcChecksumField = value;
                        OnPropertyChanged("VpcChecksum");
                    }
                }
                else
                {
                    vpcChecksumField = value;
                    OnPropertyChanged("VpcChecksum");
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
