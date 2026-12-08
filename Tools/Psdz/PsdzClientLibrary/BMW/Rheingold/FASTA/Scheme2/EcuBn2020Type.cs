using System;
using BMW.Rheingold.InfoProvider.HDD.HDDLookup;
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
    public class EcuBn2020Type : INotifyPropertyChanged
    {
        private string busField;

        private string fingerprintField;

        private ObservableCollection<SgbmType> sgbmIdListField;

        [XmlElement(IsNullable = true)]
        public string Bus
        {
            get
            {
                return busField;
            }
            set
            {
                if (busField != null)
                {
                    if (!busField.Equals(value))
                    {
                        busField = value;
                        OnPropertyChanged("Bus");
                    }
                }
                else
                {
                    busField = value;
                    OnPropertyChanged("Bus");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public string Fingerprint
        {
            get
            {
                return fingerprintField;
            }
            set
            {
                if (fingerprintField != null)
                {
                    if (!fingerprintField.Equals(value))
                    {
                        fingerprintField = value;
                        OnPropertyChanged("Fingerprint");
                    }
                }
                else
                {
                    fingerprintField = value;
                    OnPropertyChanged("Fingerprint");
                }
            }
        }

        [XmlArrayItem("SgbmId", IsNullable = false)]
        public ObservableCollection<SgbmType> SgbmIdList
        {
            get
            {
                return sgbmIdListField;
            }
            set
            {
                if (sgbmIdListField != null)
                {
                    if (!sgbmIdListField.Equals(value))
                    {
                        sgbmIdListField = value;
                        OnPropertyChanged("SgbmIdList");
                    }
                }
                else
                {
                    sgbmIdListField = value;
                    OnPropertyChanged("SgbmIdList");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public EcuBn2020Type()
        {
            sgbmIdListField = new ObservableCollection<SgbmType>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
