using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class typeServiceHistoryDetailEntry : INotifyPropertyChanged
    {
        private string positionNumberField;

        private string jobNumberField;

        private string flatRateTextField;

        private string flatRateField;

        private string flatRateValueField;

        private string localFlatRateField;

        private string partField;

        private string localPartField;

        private string partTextField;

        public string PositionNumber
        {
            get
            {
                return positionNumberField;
            }
            set
            {
                if (positionNumberField != null)
                {
                    if (!positionNumberField.Equals(value))
                    {
                        positionNumberField = value;
                        OnPropertyChanged("PositionNumber");
                    }
                }
                else
                {
                    positionNumberField = value;
                    OnPropertyChanged("PositionNumber");
                }
            }
        }

        public string JobNumber
        {
            get
            {
                return jobNumberField;
            }
            set
            {
                if (jobNumberField != null)
                {
                    if (!jobNumberField.Equals(value))
                    {
                        jobNumberField = value;
                        OnPropertyChanged("JobNumber");
                    }
                }
                else
                {
                    jobNumberField = value;
                    OnPropertyChanged("JobNumber");
                }
            }
        }

        public string FlatRateText
        {
            get
            {
                return flatRateTextField;
            }
            set
            {
                if (flatRateTextField != null)
                {
                    if (!flatRateTextField.Equals(value))
                    {
                        flatRateTextField = value;
                        OnPropertyChanged("FlatRateText");
                    }
                }
                else
                {
                    flatRateTextField = value;
                    OnPropertyChanged("FlatRateText");
                }
            }
        }

        public string FlatRate
        {
            get
            {
                return flatRateField;
            }
            set
            {
                if (flatRateField != null)
                {
                    if (!flatRateField.Equals(value))
                    {
                        flatRateField = value;
                        OnPropertyChanged("FlatRate");
                    }
                }
                else
                {
                    flatRateField = value;
                    OnPropertyChanged("FlatRate");
                }
            }
        }

        public string FlatRateValue
        {
            get
            {
                return flatRateValueField;
            }
            set
            {
                if (flatRateValueField != null)
                {
                    if (!flatRateValueField.Equals(value))
                    {
                        flatRateValueField = value;
                        OnPropertyChanged("FlatRateValue");
                    }
                }
                else
                {
                    flatRateValueField = value;
                    OnPropertyChanged("FlatRateValue");
                }
            }
        }

        public string LocalFlatRate
        {
            get
            {
                return localFlatRateField;
            }
            set
            {
                if (localFlatRateField != null)
                {
                    if (!localFlatRateField.Equals(value))
                    {
                        localFlatRateField = value;
                        OnPropertyChanged("LocalFlatRate");
                    }
                }
                else
                {
                    localFlatRateField = value;
                    OnPropertyChanged("LocalFlatRate");
                }
            }
        }

        public string Part
        {
            get
            {
                return partField;
            }
            set
            {
                if (partField != null)
                {
                    if (!partField.Equals(value))
                    {
                        partField = value;
                        OnPropertyChanged("Part");
                    }
                }
                else
                {
                    partField = value;
                    OnPropertyChanged("Part");
                }
            }
        }

        public string LocalPart
        {
            get
            {
                return localPartField;
            }
            set
            {
                if (localPartField != null)
                {
                    if (!localPartField.Equals(value))
                    {
                        localPartField = value;
                        OnPropertyChanged("LocalPart");
                    }
                }
                else
                {
                    localPartField = value;
                    OnPropertyChanged("LocalPart");
                }
            }
        }

        public string PartText
        {
            get
            {
                return partTextField;
            }
            set
            {
                if (partTextField != null)
                {
                    if (!partTextField.Equals(value))
                    {
                        partTextField = value;
                        OnPropertyChanged("PartText");
                    }
                }
                else
                {
                    partTextField = value;
                    OnPropertyChanged("PartText");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void SetFlatRate(bool local, string number)
        {
            if (local)
            {
                LocalFlatRate = number;
            }
            else
            {
                FlatRate = number;
            }
        }

        public void SetPart(bool local, string number)
        {
            if (local)
            {
                LocalPart = number;
            }
            else
            {
                Part = number;
            }
        }
    }
}
