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
    [XmlType(AnonymousType = true)]
    public class TestplanTypeNodeSymptom : EcuIdentShortType, INotifyPropertyChanged
    {
        private string errorCodeField;

        private ObservableCollection<TestplanTypeNodeSymptomDescription> descriptionField;

        private string idField;

        private bool wasSelectedForIndTestplanCalculationField;

        private bool wasSelectedForIndTestplanCalculationFieldSpecified;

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
        public ObservableCollection<TestplanTypeNodeSymptomDescription> Description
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

        public string Id
        {
            get
            {
                return idField;
            }
            set
            {
                if (idField != null)
                {
                    if (!idField.Equals(value))
                    {
                        idField = value;
                        OnPropertyChanged("Id");
                    }
                }
                else
                {
                    idField = value;
                    OnPropertyChanged("Id");
                }
            }
        }

        [XmlAttribute]
        public bool WasSelectedForIndTestplanCalculation
        {
            get
            {
                return wasSelectedForIndTestplanCalculationField;
            }
            set
            {
                if (!wasSelectedForIndTestplanCalculationField.Equals(value))
                {
                    wasSelectedForIndTestplanCalculationField = value;
                    OnPropertyChanged("WasSelectedForIndTestplanCalculation");
                }
            }
        }

        [XmlIgnore]
        public bool WasSelectedForIndTestplanCalculationSpecified
        {
            get
            {
                return wasSelectedForIndTestplanCalculationFieldSpecified;
            }
            set
            {
                if (!wasSelectedForIndTestplanCalculationFieldSpecified.Equals(value))
                {
                    wasSelectedForIndTestplanCalculationFieldSpecified = value;
                    OnPropertyChanged("WasSelectedForIndTestplanCalculationSpecified");
                }
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        public TestplanTypeNodeSymptom()
        {
            descriptionField = new ObservableCollection<TestplanTypeNodeSymptomDescription>();
        }

        public new virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
