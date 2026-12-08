using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.CoreFramework.Operation
{
    public class TestPlanItemDiagObject : INotifyPropertyChanged
    {
        private ObservableCollection<string> faultCodeDescriptionField;

        private string mainPriorityField;

        private decimal idField;

        private bool isSuspiciousField;

        private List<XEP_PERCEIVEDSYMPTOMSEX> symptoms = new List<XEP_PERCEIVEDSYMPTOMSEX>();

        private Collection<Fault> faults = new Collection<Fault>();

        private ObservableCollection<double> faultCodeMileageField = new ObservableCollection<double>();

        private object lockObj = new object();

        public ObservableCollection<string> FaultCodeDescription
        {
            get
            {
                return faultCodeDescriptionField;
            }
            set
            {
                if (faultCodeDescriptionField != null)
                {
                    if (!faultCodeDescriptionField.Equals(value))
                    {
                        faultCodeDescriptionField = value;
                        OnPropertyChanged("FaultCodeDescription");
                    }
                }
                else
                {
                    faultCodeDescriptionField = value;
                    OnPropertyChanged("FaultCodeDescription");
                }
            }
        }

        public string MainPriority
        {
            get
            {
                return mainPriorityField;
            }
            set
            {
                if (mainPriorityField != null)
                {
                    if (!mainPriorityField.Equals(value))
                    {
                        mainPriorityField = value;
                        OnPropertyChanged("MainPriority");
                    }
                }
                else
                {
                    mainPriorityField = value;
                    OnPropertyChanged("MainPriority");
                }
            }
        }

        public decimal ID
        {
            get
            {
                return idField;
            }
            set
            {
                _ = idField;
                if (!idField.Equals(value))
                {
                    idField = value;
                    OnPropertyChanged("ID");
                }
            }
        }

        [DefaultValue(false)]
        public bool IsSuspicious
        {
            get
            {
                return isSuspiciousField;
            }
            set
            {
                if (!isSuspiciousField.Equals(value))
                {
                    isSuspiciousField = value;
                    OnPropertyChanged("IsSuspicious");
                }
            }
        }

        public object LockObj => lockObj;

        [XmlIgnore]
        public IList<XEP_PERCEIVEDSYMPTOMSEX> Symptoms => symptoms;

        [XmlIgnore]
        public Collection<Fault> Faults => faults;

        public ObservableCollection<double> FaultCodeMileage
        {
            get
            {
                return faultCodeMileageField;
            }
            set
            {
                if (faultCodeMileageField != null)
                {
                    if (!faultCodeMileageField.Equals(value))
                    {
                        faultCodeMileageField = value;
                        OnPropertyChanged("FaultCodeMileage");
                    }
                }
                else
                {
                    faultCodeMileageField = value;
                    OnPropertyChanged("FaultCodeMileage");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TestPlanItemDiagObject()
        {
            faultCodeDescriptionField = new ObservableCollection<string>();
            isSuspiciousField = false;
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public TestPlanItemDiagObject(decimal id)
            : this()
        {
            idField = id;
        }

        public override bool Equals(object obj)
        {
            if (obj is TestPlanItemDiagObject testPlanItemDiagObject)
            {
                return testPlanItemDiagObject.ID == ID;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (ID.ToString() ?? "").GetHashCode();
        }
    }
}
