using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class EcuUifType : INotifyPropertyChanged
    {
        private DateTime? dateLastProgrammedField;

        private bool dateLastProgrammedFieldSpecified;

        private int? countProgrammedField;

        private int? countFreeField;

        private bool? allowedField;

        [XmlElement(IsNullable = true)]
        public DateTime? DateLastProgrammed
        {
            get
            {
                return dateLastProgrammedField;
            }
            set
            {
                if (dateLastProgrammedField.HasValue)
                {
                    if (!dateLastProgrammedField.Equals(value))
                    {
                        dateLastProgrammedField = value;
                        OnPropertyChanged("DateLastProgrammed");
                    }
                }
                else
                {
                    dateLastProgrammedField = value;
                    OnPropertyChanged("DateLastProgrammed");
                }
            }
        }

        [XmlIgnore]
        public bool DateLastProgrammedSpecified
        {
            get
            {
                return dateLastProgrammedFieldSpecified;
            }
            set
            {
                if (!dateLastProgrammedFieldSpecified.Equals(value))
                {
                    dateLastProgrammedFieldSpecified = value;
                    OnPropertyChanged("DateLastProgrammedSpecified");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public int? CountProgrammed
        {
            get
            {
                return countProgrammedField;
            }
            set
            {
                if (countProgrammedField.HasValue)
                {
                    if (!countProgrammedField.Equals(value))
                    {
                        countProgrammedField = value;
                        OnPropertyChanged("CountProgrammed");
                    }
                }
                else
                {
                    countProgrammedField = value;
                    OnPropertyChanged("CountProgrammed");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public int? CountFree
        {
            get
            {
                return countFreeField;
            }
            set
            {
                if (countFreeField.HasValue)
                {
                    if (!countFreeField.Equals(value))
                    {
                        countFreeField = value;
                        OnPropertyChanged("CountFree");
                    }
                }
                else
                {
                    countFreeField = value;
                    OnPropertyChanged("CountFree");
                }
            }
        }

        [XmlElement(IsNullable = true)]
        public bool? Allowed
        {
            get
            {
                return allowedField;
            }
            set
            {
                if (allowedField.HasValue)
                {
                    if (!allowedField.Equals(value))
                    {
                        allowedField = value;
                        OnPropertyChanged("Allowed");
                    }
                }
                else
                {
                    allowedField = value;
                    OnPropertyChanged("Allowed");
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
