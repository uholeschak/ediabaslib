using System;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class TherapyPlanType : INotifyPropertyChanged
    {
        private TherapyPlanTypeReferences referencesField;

        private string therapyPlanIdField;

        private string planTypeField;

        private ObservableCollection<ProgrammingActionType> programmingActionListField;

        private TherapyPlanTypeVehicleOrderChange vehicleOrderChangeField;

        private string currentILevelField;

        private TherapyPlanTypeTAList tAListField;

        public TherapyPlanTypeReferences References
        {
            get
            {
                return referencesField;
            }
            set
            {
                if (referencesField != null)
                {
                    if (!referencesField.Equals(value))
                    {
                        referencesField = value;
                        OnPropertyChanged("References");
                    }
                }
                else
                {
                    referencesField = value;
                    OnPropertyChanged("References");
                }
            }
        }

        public string TherapyPlanId
        {
            get
            {
                return therapyPlanIdField;
            }
            set
            {
                if (therapyPlanIdField != null)
                {
                    if (!therapyPlanIdField.Equals(value))
                    {
                        therapyPlanIdField = value;
                        OnPropertyChanged("TherapyPlanId");
                    }
                }
                else
                {
                    therapyPlanIdField = value;
                    OnPropertyChanged("TherapyPlanId");
                }
            }
        }

        public string PlanType
        {
            get
            {
                return planTypeField;
            }
            set
            {
                if (planTypeField != null)
                {
                    if (!planTypeField.Equals(value))
                    {
                        planTypeField = value;
                        OnPropertyChanged("PlanType");
                    }
                }
                else
                {
                    planTypeField = value;
                    OnPropertyChanged("PlanType");
                }
            }
        }

        [XmlArrayItem("ProgrammingAction", IsNullable = false)]
        public ObservableCollection<ProgrammingActionType> ProgrammingActionList
        {
            get
            {
                return programmingActionListField;
            }
            set
            {
                if (programmingActionListField != null)
                {
                    if (!programmingActionListField.Equals(value))
                    {
                        programmingActionListField = value;
                        OnPropertyChanged("ProgrammingActionList");
                    }
                }
                else
                {
                    programmingActionListField = value;
                    OnPropertyChanged("ProgrammingActionList");
                }
            }
        }

        public TherapyPlanTypeVehicleOrderChange VehicleOrderChange
        {
            get
            {
                return vehicleOrderChangeField;
            }
            set
            {
                if (vehicleOrderChangeField != null)
                {
                    if (!vehicleOrderChangeField.Equals(value))
                    {
                        vehicleOrderChangeField = value;
                        OnPropertyChanged("VehicleOrderChange");
                    }
                }
                else
                {
                    vehicleOrderChangeField = value;
                    OnPropertyChanged("VehicleOrderChange");
                }
            }
        }

        public string CurrentILevel
        {
            get
            {
                return currentILevelField;
            }
            set
            {
                if (currentILevelField != null)
                {
                    if (!currentILevelField.Equals(value))
                    {
                        currentILevelField = value;
                        OnPropertyChanged("CurrentILevel");
                    }
                }
                else
                {
                    currentILevelField = value;
                    OnPropertyChanged("CurrentILevel");
                }
            }
        }

        public TherapyPlanTypeTAList TAList
        {
            get
            {
                return tAListField;
            }
            set
            {
                if (tAListField != null)
                {
                    if (!tAListField.Equals(value))
                    {
                        tAListField = value;
                        OnPropertyChanged("TAList");
                    }
                }
                else
                {
                    tAListField = value;
                    OnPropertyChanged("TAList");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TherapyPlanType()
        {
            tAListField = new TherapyPlanTypeTAList();
            vehicleOrderChangeField = new TherapyPlanTypeVehicleOrderChange();
            programmingActionListField = new ObservableCollection<ProgrammingActionType>();
            referencesField = new TherapyPlanTypeReferences();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
