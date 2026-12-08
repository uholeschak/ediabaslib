using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Xml.Serialization;

namespace BMW.Rheingold.CoreFramework.Operation
{
    public class TestPlanItem : INotifyPropertyChanged
    {
        private InfoObject infoObjectSourceField;
        private decimal parentDiagObjIDField;
        private XEP_DIAGNOSISOBJECTSEX diagParent;
        private string diagnosticPath;
        private ObservableCollection<string> faultCodeDescription;
        private ObservableCollection<double> faultCodeMileage;
        private ObservableCollection<int> warningLights;
        public InfoObject InfoObjectSource
        {
            get
            {
                return infoObjectSourceField;
            }

            set
            {
                if (infoObjectSourceField != null)
                {
                    if (!infoObjectSourceField.Equals(value))
                    {
                        infoObjectSourceField = value;
                        OnPropertyChanged("InfoObjectSource");
                    }
                }
                else
                {
                    infoObjectSourceField = value;
                    OnPropertyChanged("InfoObjectSource");
                }
            }
        }

        public decimal ParentDiagObjID
        {
            get
            {
                return parentDiagObjIDField;
            }

            set
            {
                _ = parentDiagObjIDField;
                if (!parentDiagObjIDField.Equals(value))
                {
                    parentDiagObjIDField = value;
                    OnPropertyChanged("ParentDiagObjID");
                }
            }
        }

        [XmlIgnore]
        public XEP_DIAGNOSISOBJECTSEX DiagParent
        {
            get
            {
                return diagParent;
            }

            set
            {
                diagParent = value;
                OnPropertyChanged("DiagParent");
            }
        }

        [XmlIgnore]
        public string DiagnosticPath
        {
            get
            {
                return diagnosticPath;
            }

            set
            {
                if (diagnosticPath != value)
                {
                    diagnosticPath = value;
                    OnPropertyChanged("DiagnosticPath");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<int> WarningLights
        {
            get
            {
                return warningLights;
            }

            set
            {
                warningLights = value;
                OnPropertyChanged("WarningLights");
            }
        }

        [XmlIgnore]
        public int MaxPriorityWarningLight
        {
            get
            {
                return WarningLights.Where((int x) => x >= 2).DefaultIfEmpty(0).Max();
            }

            set
            {
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> FaultCodeDescription
        {
            get
            {
                return faultCodeDescription;
            }

            set
            {
                faultCodeDescription = value;
                OnPropertyChanged("FaultCodeDescription");
            }
        }

        [XmlIgnore]
        public ObservableCollection<double> FaultCodeMileage
        {
            get
            {
                return faultCodeMileage;
            }

            set
            {
                faultCodeMileage = value;
                OnPropertyChanged("FaultCodeMileage");
            }
        }

        [XmlIgnore]
        public double MinFaultCodeMileage
        {
            get
            {
                if (faultCodeMileage == null || faultCodeMileage.Count == 0)
                {
                    return double.MaxValue;
                }

                return faultCodeMileage.Min();
            }
        }

        public string ParentMainPriority { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        public TestPlanItem()
        {
            infoObjectSourceField = new InfoObject();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public TestPlanItem(InfoObject infoObj, XEP_DIAGNOSISOBJECTSEX parent, ObservableCollection<string> faultCodeDescription, ObservableCollection<double> faultCodeMileage = null) : this()
        {
            if (infoObj == null)
            {
                throw new ArgumentNullException("infoObj");
            }

            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (faultCodeDescription == null && parent.Id != -1m)
            {
                throw new ArgumentNullException("faultCodeDescription");
            }

            InfoObjectSource = infoObj;
            DiagParent = parent;
            ParentDiagObjID = parent.Id;
            FaultCodeDescription = faultCodeDescription;
            FaultCodeMileage = faultCodeMileage;
            warningLights = new ObservableCollection<int>();
            warningLights.CollectionChanged += (object s, NotifyCollectionChangedEventArgs o) =>
            {
                OnPropertyChanged("MaxPriorityWarningLight");
            };
        }

        public TestPlanItem(InfoObject infoObj)
        {
            InfoObjectSource = infoObj;
            warningLights = new ObservableCollection<int>();
        }
    }
}