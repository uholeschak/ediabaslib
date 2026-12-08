using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [XmlInclude(typeof(ServiceFaultType))]
    [XmlInclude(typeof(FaultMemoryDisplayType))]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class FaultMemoryType : INotifyPropertyChanged
    {
        private string errorCodeField;

        private ObservableCollection<FaultMemoryTypeDescription> descriptionField;

        private decimal distanceField;

        private bool distanceFieldSpecified;

        private string faultClassField;

        private FaultClassType faultClassificationField;

        private bool visibleField;

        private bool visibleFieldSpecified;

        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                if (errorCodeField != null)
                {
                    if (!errorCodeField.Equals(value))
                    {
                        errorCodeField = value;
                        OnPropertyChanged("ErrorCode");
                    }
                }
                else
                {
                    errorCodeField = value;
                    OnPropertyChanged("ErrorCode");
                }
            }
        }

        [XmlElement("Description")]
        public ObservableCollection<FaultMemoryTypeDescription> Description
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

        public string FaultClass
        {
            get
            {
                return faultClassField;
            }
            set
            {
                if (faultClassField != null)
                {
                    if (!faultClassField.Equals(value))
                    {
                        faultClassField = value;
                        OnPropertyChanged("FaultClass");
                    }
                }
                else
                {
                    faultClassField = value;
                    OnPropertyChanged("FaultClass");
                }
            }
        }

        public FaultClassType FaultClassification
        {
            get
            {
                return faultClassificationField;
            }
            set
            {
                if (faultClassificationField != null)
                {
                    if (!faultClassificationField.Equals(value))
                    {
                        faultClassificationField = value;
                        OnPropertyChanged("FaultClassification");
                    }
                }
                else
                {
                    faultClassificationField = value;
                    OnPropertyChanged("FaultClassification");
                }
            }
        }

        [XmlAttribute]
        public bool Visible
        {
            get
            {
                return visibleField;
            }
            set
            {
                if (!visibleField.Equals(value))
                {
                    visibleField = value;
                    OnPropertyChanged("Visible");
                }
            }
        }

        [XmlIgnore]
        public bool VisibleSpecified
        {
            get
            {
                return visibleFieldSpecified;
            }
            set
            {
                if (!visibleFieldSpecified.Equals(value))
                {
                    visibleFieldSpecified = value;
                    OnPropertyChanged("VisibleSpecified");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public FaultMemoryType()
        {
            faultClassificationField = new FaultClassType();
            descriptionField = new ObservableCollection<FaultMemoryTypeDescription>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
