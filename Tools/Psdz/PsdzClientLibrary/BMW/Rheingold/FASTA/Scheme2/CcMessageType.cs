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
    public class CcMessageType : INotifyPropertyChanged
    {
        private string ccmIdField;

        private ObservableCollection<CcMessageTypeDescription> descriptionField;

        private ObservableCollection<CcMessageTypeDescriptionLong> descriptionLongField;

        private decimal distanceField;

        private bool distanceFieldSpecified;

        private bool existentField;

        private bool existentFieldSpecified;

        private string occurrenceField;

        private DateTime timestampField;

        private bool timestampFieldSpecified;

        public string CcmId
        {
            get
            {
                return ccmIdField;
            }
            set
            {
                if (ccmIdField != null)
                {
                    if (!ccmIdField.Equals(value))
                    {
                        ccmIdField = value;
                        OnPropertyChanged("CcmId");
                    }
                }
                else
                {
                    ccmIdField = value;
                    OnPropertyChanged("CcmId");
                }
            }
        }

        [XmlElement("Description")]
        public ObservableCollection<CcMessageTypeDescription> Description
        {
            get
            {
                return descriptionField;
            }
            set
            {
                if (descriptionField != null)
                {
                    if (!descriptionField.Equals(value))
                    {
                        descriptionField = value;
                        OnPropertyChanged("Description");
                    }
                }
                else
                {
                    descriptionField = value;
                    OnPropertyChanged("Description");
                }
            }
        }

        [XmlElement("DescriptionLong")]
        public ObservableCollection<CcMessageTypeDescriptionLong> DescriptionLong
        {
            get
            {
                return descriptionLongField;
            }
            set
            {
                if (descriptionLongField != null)
                {
                    if (!descriptionLongField.Equals(value))
                    {
                        descriptionLongField = value;
                        OnPropertyChanged("DescriptionLong");
                    }
                }
                else
                {
                    descriptionLongField = value;
                    OnPropertyChanged("DescriptionLong");
                }
            }
        }

        public decimal Distance
        {
            get
            {
                return distanceField;
            }
            set
            {
                _ = distanceField;
                if (!distanceField.Equals(value))
                {
                    distanceField = value;
                    OnPropertyChanged("Distance");
                }
            }
        }

        [XmlIgnore]
        public bool DistanceSpecified
        {
            get
            {
                return distanceFieldSpecified;
            }
            set
            {
                if (!distanceFieldSpecified.Equals(value))
                {
                    distanceFieldSpecified = value;
                    OnPropertyChanged("DistanceSpecified");
                }
            }
        }

        public bool Existent
        {
            get
            {
                return existentField;
            }
            set
            {
                if (!existentField.Equals(value))
                {
                    existentField = value;
                    OnPropertyChanged("Existent");
                }
            }
        }

        [XmlIgnore]
        public bool ExistentSpecified
        {
            get
            {
                return existentFieldSpecified;
            }
            set
            {
                if (!existentFieldSpecified.Equals(value))
                {
                    existentFieldSpecified = value;
                    OnPropertyChanged("ExistentSpecified");
                }
            }
        }

        public string Occurrence
        {
            get
            {
                return occurrenceField;
            }
            set
            {
                if (occurrenceField != null)
                {
                    if (!occurrenceField.Equals(value))
                    {
                        occurrenceField = value;
                        OnPropertyChanged("Occurrence");
                    }
                }
                else
                {
                    occurrenceField = value;
                    OnPropertyChanged("Occurrence");
                }
            }
        }

        public DateTime Timestamp
        {
            get
            {
                return timestampField;
            }
            set
            {
                if (!timestampField.Equals(value))
                {
                    timestampField = value;
                    OnPropertyChanged("Timestamp");
                }
            }
        }

        [XmlIgnore]
        public bool TimestampSpecified
        {
            get
            {
                return timestampFieldSpecified;
            }
            set
            {
                if (!timestampFieldSpecified.Equals(value))
                {
                    timestampFieldSpecified = value;
                    OnPropertyChanged("TimestampSpecified");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public CcMessageType()
        {
            descriptionLongField = new ObservableCollection<CcMessageTypeDescriptionLong>();
            descriptionField = new ObservableCollection<CcMessageTypeDescription>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
