using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class technicalCampaignType : INotifyPropertyChanged, ITechnicalCampaign
    {
        private string specialDefectCodeField;

        private string descriptionField;

        private technicalCampaignTypeState stateField;

        private uint minFlatRateField;

        private bool minFlatRateFieldSpecified;

        private uint maxFlatRateField;

        private bool maxFlatRateFieldSpecified;

        private string serviceInformationNumberField;

        private string labelCodeField;

        private string localCampaignNumberField;

        private bool ctordoneField;

        private typeTechnicalCampaignRecallType recallTypeField;

        private bool isSalesStop;

        private bool isSoftwareCampaign;

        private ObservableCollection<string> _softwareVersions;

        public string specialDefectCode
        {
            get
            {
                return specialDefectCodeField;
            }
            set
            {
                if (specialDefectCodeField != null)
                {
                    if (!specialDefectCodeField.Equals(value))
                    {
                        specialDefectCodeField = value;
                        OnPropertyChanged("specialDefectCode");
                    }
                }
                else
                {
                    specialDefectCodeField = value;
                    OnPropertyChanged("specialDefectCode");
                }
            }
        }

        public string description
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
                        OnPropertyChanged("description");
                    }
                }
                else
                {
                    descriptionField = value;
                    OnPropertyChanged("description");
                }
            }
        }

        public technicalCampaignTypeState state
        {
            get
            {
                return stateField;
            }
            set
            {
                if (!stateField.Equals(value))
                {
                    stateField = value;
                    OnPropertyChanged("state");
                }
            }
        }

        public typeTechnicalCampaignRecallType RecallType
        {
            get
            {
                return recallTypeField;
            }
            set
            {
                if (!recallTypeField.Equals(value))
                {
                    recallTypeField = value;
                    OnPropertyChanged("RecallType");
                }
            }
        }

        public bool IsSalesStop
        {
            get
            {
                return isSalesStop;
            }
            set
            {
                if (isSalesStop != value)
                {
                    isSalesStop = value;
                    OnPropertyChanged("IsSalesStop");
                }
            }
        }

        public bool IsSoftwareCampaign
        {
            get
            {
                return isSoftwareCampaign;
            }
            set
            {
                if (isSoftwareCampaign != value)
                {
                    isSoftwareCampaign = value;
                    OnPropertyChanged("IsSoftwareCampaign");
                }
            }
        }

        public ObservableCollection<string> SoftwareVersions
        {
            get
            {
                return _softwareVersions;
            }
            set
            {
                if (_softwareVersions != null)
                {
                    if (!_softwareVersions.Equals(value))
                    {
                        _softwareVersions = value;
                        OnPropertyChanged("SoftwareVersions");
                    }
                }
                else
                {
                    _softwareVersions = value;
                    OnPropertyChanged("SoftwareVersions");
                }
            }
        }

        public uint minFlatRate
        {
            get
            {
                return minFlatRateField;
            }
            set
            {
                _ = minFlatRateField;
                if (!minFlatRateField.Equals(value))
                {
                    minFlatRateField = value;
                    OnPropertyChanged("minFlatRate");
                }
            }
        }

        [XmlIgnore]
        public bool minFlatRateSpecified
        {
            get
            {
                return minFlatRateFieldSpecified;
            }
            set
            {
                if (!minFlatRateFieldSpecified.Equals(value))
                {
                    minFlatRateFieldSpecified = value;
                    OnPropertyChanged("minFlatRateSpecified");
                }
            }
        }

        public uint maxFlatRate
        {
            get
            {
                return maxFlatRateField;
            }
            set
            {
                _ = maxFlatRateField;
                if (!maxFlatRateField.Equals(value))
                {
                    maxFlatRateField = value;
                    OnPropertyChanged("maxFlatRate");
                }
            }
        }

        [XmlIgnore]
        public bool maxFlatRateSpecified
        {
            get
            {
                return maxFlatRateFieldSpecified;
            }
            set
            {
                if (!maxFlatRateFieldSpecified.Equals(value))
                {
                    maxFlatRateFieldSpecified = value;
                    OnPropertyChanged("maxFlatRateSpecified");
                }
            }
        }

        public string serviceInformationNumber
        {
            get
            {
                return serviceInformationNumberField;
            }
            set
            {
                if (serviceInformationNumberField != null)
                {
                    if (!serviceInformationNumberField.Equals(value))
                    {
                        serviceInformationNumberField = value;
                        OnPropertyChanged("serviceInformationNumber");
                    }
                }
                else
                {
                    serviceInformationNumberField = value;
                    OnPropertyChanged("serviceInformationNumber");
                }
            }
        }

        public string labelCode
        {
            get
            {
                return labelCodeField;
            }
            set
            {
                if (labelCodeField != null)
                {
                    if (!labelCodeField.Equals(value))
                    {
                        labelCodeField = value;
                        OnPropertyChanged("labelCode");
                    }
                }
                else
                {
                    labelCodeField = value;
                    OnPropertyChanged("labelCode");
                }
            }
        }

        public string localCampaignNumber
        {
            get
            {
                return localCampaignNumberField;
            }
            set
            {
                if (localCampaignNumberField != null)
                {
                    if (!localCampaignNumberField.Equals(value))
                    {
                        localCampaignNumberField = value;
                        OnPropertyChanged("localCampaignNumber");
                    }
                }
                else
                {
                    localCampaignNumberField = value;
                    OnPropertyChanged("localCampaignNumber");
                }
            }
        }

        [DefaultValue(true)]
        public bool ctordone
        {
            get
            {
                return ctordoneField;
            }
            set
            {
                if (!ctordoneField.Equals(value))
                {
                    ctordoneField = value;
                    OnPropertyChanged("ctordone");
                }
            }
        }

        [XmlIgnore]
        IEnumerable<string> ITechnicalCampaign.SoftwareVersions => SoftwareVersions;

        public event PropertyChangedEventHandler PropertyChanged;

        public technicalCampaignType()
        {
            ctordoneField = true;
            _softwareVersions = new ObservableCollection<string>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
