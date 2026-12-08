using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class FaultPatternFaultlistType : INotifyPropertyChanged
    {
        private ObservableCollection<FaultPatternFaultlistTypeCode> codeField;

        private FaultPatternFaultlistTypeVfc vfcField;

        private string categoryField;

        [XmlElement("Code")]
        public ObservableCollection<FaultPatternFaultlistTypeCode> Code
        {
            get
            {
                return codeField;
            }
            set
            {
                if (codeField != null)
                {
                    if (!codeField.Equals(value))
                    {
                        codeField = value;
                        OnPropertyChanged("Code");
                    }
                }
                else
                {
                    codeField = value;
                    OnPropertyChanged("Code");
                }
            }
        }

        public FaultPatternFaultlistTypeVfc Vfc
        {
            get
            {
                return vfcField;
            }
            set
            {
                if (vfcField != null)
                {
                    if (!vfcField.Equals(value))
                    {
                        vfcField = value;
                        OnPropertyChanged("Vfc");
                    }
                }
                else
                {
                    vfcField = value;
                    OnPropertyChanged("Vfc");
                }
            }
        }

        [XmlAttribute]
        public string Category
        {
            get
            {
                return categoryField;
            }
            set
            {
                if (categoryField != null)
                {
                    if (!categoryField.Equals(value))
                    {
                        categoryField = value;
                        OnPropertyChanged("Category");
                    }
                }
                else
                {
                    categoryField = value;
                    OnPropertyChanged("Category");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public FaultPatternFaultlistType()
        {
            vfcField = new FaultPatternFaultlistTypeVfc();
            codeField = new ObservableCollection<FaultPatternFaultlistTypeCode>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
