using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class CODEASSIGNMENT : INotifyPropertyChanged
    {
        private string pCodeField;
        private decimal? fCodeField;
        private string controlDeviceField;
        private string title_dedeField;
        private string title_engbField;
        public string PCode
        {
            get
            {
                return pCodeField;
            }

            set
            {
                if (pCodeField != null)
                {
                    if (!pCodeField.Equals(value))
                    {
                        pCodeField = value;
                        OnPropertyChanged("PCode");
                    }
                }
                else
                {
                    pCodeField = value;
                    OnPropertyChanged("PCode");
                }
            }
        }

        public decimal? FCode
        {
            get
            {
                return fCodeField;
            }

            set
            {
                if (fCodeField.HasValue)
                {
                    if (!fCodeField.Equals(value))
                    {
                        fCodeField = value;
                        OnPropertyChanged("FCode");
                    }
                }
                else
                {
                    fCodeField = value;
                    OnPropertyChanged("FCode");
                }
            }
        }

        public string ControlDevice
        {
            get
            {
                return controlDeviceField;
            }

            set
            {
                if (controlDeviceField != null)
                {
                    if (!controlDeviceField.Equals(value))
                    {
                        controlDeviceField = value;
                        OnPropertyChanged("ControlDevice");
                    }
                }
                else
                {
                    controlDeviceField = value;
                    OnPropertyChanged("ControlDevice");
                }
            }
        }

        public string Title_dede
        {
            get
            {
                return title_dedeField;
            }

            set
            {
                if (title_dedeField != null)
                {
                    if (!title_dedeField.Equals(value))
                    {
                        title_dedeField = value;
                        OnPropertyChanged("Title_dede");
                    }
                }
                else
                {
                    title_dedeField = value;
                    OnPropertyChanged("Title_dede");
                }
            }
        }

        public string Title_engb
        {
            get
            {
                return title_engbField;
            }

            set
            {
                if (title_engbField != null)
                {
                    if (!title_engbField.Equals(value))
                    {
                        title_engbField = value;
                        OnPropertyChanged("Title_dede");
                    }
                }
                else
                {
                    title_engbField = value;
                    OnPropertyChanged("Title_dede");
                }
            }
        }

        public string Title
        {
            get
            {
                string currentUICulture = ConfigSettings.CurrentUICulture;
                string text;
                if (!(currentUICulture == "de-DE"))
                {
                    if (currentUICulture == "en-GB")
                    {
                        text = Title_engb;
                    }
                    else
                    {
                        Log.Warning("XEP_FAULTMODELABELS.get_Title", "CurrentUICulture {0} not available - language set to enGB", ConfigSettings.CurrentUICulture);
                        text = Title_engb;
                    }
                }
                else
                {
                    text = Title_dede;
                }

                if (string.IsNullOrEmpty(text))
                {
                    return Title_engb;
                }

                return text;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (!(obj is CODEASSIGNMENT cODEASSIGNMENT))
            {
                return false;
            }

            if (string.CompareOrdinal(PCode, cODEASSIGNMENT.PCode) != 0)
            {
                return false;
            }

            if (!(FCode == cODEASSIGNMENT.FCode))
            {
                return false;
            }

            if (string.CompareOrdinal(ControlDevice, cODEASSIGNMENT.ControlDevice) != 0)
            {
                return false;
            }

            return true;
        }

        public override int GetHashCode()
        {
            return (FCode + PCode + ControlDevice).GetHashCode();
        }
    }
}