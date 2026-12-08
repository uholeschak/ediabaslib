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
    public class FaultMemoryDisplayTypeFKB : INotifyPropertyChanged
    {
        private string identifierField;

        private string versionField;

        [XmlAttribute]
        public string Identifier
        {
            get
            {
                return identifierField;
            }
            set
            {
                if (identifierField != null)
                {
                    if (!identifierField.Equals(value))
                    {
                        identifierField = value;
                        OnPropertyChanged("Identifier");
                    }
                }
                else
                {
                    identifierField = value;
                    OnPropertyChanged("Identifier");
                }
            }
        }

        [XmlAttribute]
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
