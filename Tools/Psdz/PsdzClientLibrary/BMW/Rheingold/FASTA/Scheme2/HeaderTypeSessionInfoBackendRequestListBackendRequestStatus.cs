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
    public class HeaderTypeSessionInfoBackendRequestListBackendRequestStatus : INotifyPropertyChanged
    {
        private string statusCodeField;

        private string statusDescriptionField;

        private int numberOfCallsField;

        private string objectField;

        private HeaderTypeSessionInfoBackendRequestListBackendRequestStatusElementList elementListField;

        public string StatusCode
        {
            get
            {
                return statusCodeField;
            }
            set
            {
                if (statusCodeField != null)
                {
                    if (!statusCodeField.Equals(value))
                    {
                        statusCodeField = value;
                        OnPropertyChanged("StatusCode");
                    }
                }
                else
                {
                    statusCodeField = value;
                    OnPropertyChanged("StatusCode");
                }
            }
        }

        public string StatusDescription
        {
            get
            {
                return statusDescriptionField;
            }
            set
            {
                if (statusDescriptionField != null)
                {
                    if (!statusDescriptionField.Equals(value))
                    {
                        statusDescriptionField = value;
                        OnPropertyChanged("StatusDescription");
                    }
                }
                else
                {
                    statusDescriptionField = value;
                    OnPropertyChanged("StatusDescription");
                }
            }
        }

        public int NumberOfCalls
        {
            get
            {
                return numberOfCallsField;
            }
            set
            {
                if (!numberOfCallsField.Equals(value))
                {
                    numberOfCallsField = value;
                    OnPropertyChanged("NumberOfCalls");
                }
            }
        }

        public string Object
        {
            get
            {
                return objectField;
            }
            set
            {
                if (objectField != null)
                {
                    if (!objectField.Equals(value))
                    {
                        objectField = value;
                        OnPropertyChanged("Object");
                    }
                }
                else
                {
                    objectField = value;
                    OnPropertyChanged("Object");
                }
            }
        }

        public HeaderTypeSessionInfoBackendRequestListBackendRequestStatusElementList ElementList
        {
            get
            {
                return elementListField;
            }
            set
            {
                if (elementListField != null)
                {
                    if (!elementListField.Equals(value))
                    {
                        elementListField = value;
                        OnPropertyChanged("ElementList");
                    }
                }
                else
                {
                    elementListField = value;
                    OnPropertyChanged("ElementList");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public HeaderTypeSessionInfoBackendRequestListBackendRequestStatus()
        {
            elementListField = new HeaderTypeSessionInfoBackendRequestListBackendRequestStatusElementList();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
