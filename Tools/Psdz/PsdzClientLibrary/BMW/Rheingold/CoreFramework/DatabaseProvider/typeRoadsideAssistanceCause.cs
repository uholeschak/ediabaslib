using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class typeRoadsideAssistanceCause : INotifyPropertyChanged, IRoadsideAssistanceCause
    {
        private uint? causeField;

        private uint? towedAwayField;

        private uint? repairedField;

        private uint? completedField;

        public uint? Cause
        {
            get
            {
                return causeField;
            }
            set
            {
                if (causeField.HasValue)
                {
                    if (!causeField.Equals(value))
                    {
                        causeField = value;
                        OnPropertyChanged("Cause");
                    }
                }
                else
                {
                    causeField = value;
                    OnPropertyChanged("Cause");
                }
            }
        }

        public uint? TowedAway
        {
            get
            {
                return towedAwayField;
            }
            set
            {
                if (towedAwayField.HasValue)
                {
                    if (!towedAwayField.Equals(value))
                    {
                        towedAwayField = value;
                        OnPropertyChanged("TowedAway");
                    }
                }
                else
                {
                    towedAwayField = value;
                    OnPropertyChanged("TowedAway");
                }
            }
        }

        public uint? Repaired
        {
            get
            {
                return repairedField;
            }
            set
            {
                if (repairedField.HasValue)
                {
                    if (!repairedField.Equals(value))
                    {
                        repairedField = value;
                        OnPropertyChanged("Repaired");
                    }
                }
                else
                {
                    repairedField = value;
                    OnPropertyChanged("Repaired");
                }
            }
        }

        public uint? Completed
        {
            get
            {
                return completedField;
            }
            set
            {
                if (completedField.HasValue)
                {
                    if (!completedField.Equals(value))
                    {
                        completedField = value;
                        OnPropertyChanged("Completed");
                    }
                }
                else
                {
                    completedField = value;
                    OnPropertyChanged("Completed");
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
