using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class JOB : IJob, INotifyPropertyChanged
    {
        private string jobNameField;

        private ObservableCollection<string> jobArgumentsField;

        private ObservableCollection<string> jobResultsField;

        [XmlIgnore]
        IEnumerable<string> IJob.jobArguments => jobArguments;

        [XmlIgnore]
        IEnumerable<string> IJob.jobResults => jobResults;

        public string jobName
        {
            get
            {
                return jobNameField;
            }
            set
            {
                if (jobNameField != null)
                {
                    if (!jobNameField.Equals(value))
                    {
                        jobNameField = value;
                        OnPropertyChanged("jobName");
                    }
                }
                else
                {
                    jobNameField = value;
                    OnPropertyChanged("jobName");
                }
            }
        }

        public ObservableCollection<string> jobArguments
        {
            get
            {
                return jobArgumentsField;
            }
            set
            {
                if (jobArgumentsField != null)
                {
                    if (!jobArgumentsField.Equals(value))
                    {
                        jobArgumentsField = value;
                        OnPropertyChanged("jobArguments");
                    }
                }
                else
                {
                    jobArgumentsField = value;
                    OnPropertyChanged("jobArguments");
                }
            }
        }

        public ObservableCollection<string> jobResults
        {
            get
            {
                return jobResultsField;
            }
            set
            {
                if (jobResultsField != null)
                {
                    if (!jobResultsField.Equals(value))
                    {
                        jobResultsField = value;
                        OnPropertyChanged("jobResults");
                    }
                }
                else
                {
                    jobResultsField = value;
                    OnPropertyChanged("jobResults");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public JOB()
        {
            jobResultsField = new ObservableCollection<string>();
            jobArgumentsField = new ObservableCollection<string>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
