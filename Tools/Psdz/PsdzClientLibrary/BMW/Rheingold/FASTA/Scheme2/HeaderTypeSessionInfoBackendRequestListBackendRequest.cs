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
    public class HeaderTypeSessionInfoBackendRequestListBackendRequest : INotifyPropertyChanged
    {
        private int numberOfCallsField;

        private ObservableCollection<HeaderTypeSessionInfoBackendRequestListBackendRequestStatus> statusField;

        private string useCaseField;

        private HeaderTypeSessionInfoBackendRequestListBackendRequestPatchType patchTypeField;

        private bool patchTypeFieldSpecified;

        private string useCaseVersionField;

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

        [XmlElement("Status")]
        public ObservableCollection<HeaderTypeSessionInfoBackendRequestListBackendRequestStatus> Status
        {
            get
            {
                return statusField;
            }
            set
            {
                if (statusField != null)
                {
                    if (!statusField.Equals(value))
                    {
                        statusField = value;
                        OnPropertyChanged("Status");
                    }
                }
                else
                {
                    statusField = value;
                    OnPropertyChanged("Status");
                }
            }
        }

        [XmlAttribute]
        public string UseCase
        {
            get
            {
                return useCaseField;
            }
            set
            {
                if (useCaseField != null)
                {
                    if (!useCaseField.Equals(value))
                    {
                        useCaseField = value;
                        OnPropertyChanged("UseCase");
                    }
                }
                else
                {
                    useCaseField = value;
                    OnPropertyChanged("UseCase");
                }
            }
        }

        [XmlAttribute]
        public HeaderTypeSessionInfoBackendRequestListBackendRequestPatchType PatchType
        {
            get
            {
                return patchTypeField;
            }
            set
            {
                if (!patchTypeField.Equals(value))
                {
                    patchTypeField = value;
                    OnPropertyChanged("PatchType");
                }
            }
        }

        [XmlIgnore]
        public bool PatchTypeSpecified
        {
            get
            {
                return patchTypeFieldSpecified;
            }
            set
            {
                if (!patchTypeFieldSpecified.Equals(value))
                {
                    patchTypeFieldSpecified = value;
                    OnPropertyChanged("PatchTypeSpecified");
                }
            }
        }

        [XmlAttribute]
        public string UseCaseVersion
        {
            get
            {
                return useCaseVersionField;
            }
            set
            {
                if (useCaseVersionField != null)
                {
                    if (!useCaseVersionField.Equals(value))
                    {
                        useCaseVersionField = value;
                        OnPropertyChanged("UseCaseVersion");
                    }
                }
                else
                {
                    useCaseVersionField = value;
                    OnPropertyChanged("UseCaseVersion");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public HeaderTypeSessionInfoBackendRequestListBackendRequest()
        {
            statusField = new ObservableCollection<HeaderTypeSessionInfoBackendRequestListBackendRequestStatus>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
