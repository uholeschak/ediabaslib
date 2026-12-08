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
    public class CurrentContextTypeEcu : EcuType, INotifyPropertyChanged
    {
        private string replyStatusField;

        private string identificationStatusField;

        [XmlAttribute]
        public string ReplyStatus
        {
            get
            {
                return replyStatusField;
            }
            set
            {
                if (replyStatusField != null)
                {
                    if (!replyStatusField.Equals(value))
                    {
                        replyStatusField = value;
                        OnPropertyChanged("ReplyStatus");
                    }
                }
                else
                {
                    replyStatusField = value;
                    OnPropertyChanged("ReplyStatus");
                }
            }
        }

        [XmlAttribute]
        public string IdentificationStatus
        {
            get
            {
                return identificationStatusField;
            }
            set
            {
                if (identificationStatusField != null)
                {
                    if (!identificationStatusField.Equals(value))
                    {
                        identificationStatusField = value;
                        OnPropertyChanged("IdentificationStatus");
                    }
                }
                else
                {
                    identificationStatusField = value;
                    OnPropertyChanged("IdentificationStatus");
                }
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        public new virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
