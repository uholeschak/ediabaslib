using BMW.ISPI.TRIC.ISTA.Common.Session;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.CoreFramework.Interaction;
using BMW.Rheingold.CoreFramework.Interaction.Models;
using BMW.Rheingold.Measurement.Common;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using BMW.ISPI.IstaOperation.Contract;
using BMW.ISPI.IstaOperation.Contract.Document;
using BMW.ISPI.IstaOperation.Contract.States;
using BMW.ISPI.IstaServices.Contract.PUK.Data;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.Navigation;

namespace BMW.ISPI.IstaOperation
{
    [DataContract]
    public class IstaOperationDataContext : IIstaOperationDataContext, INotifyPropertyChanged
    {
        [DataMember]
        private SessionInfo sessionInfo;

        [DataMember]
        private IDocumentDataContextModel documentDataContextModel;

        [DataMember]
        private bool isImibConnected;

        [DataMember]
        private bool isConnectionManangerShown;

        [DataMember]
        public bool isBitsQueueFull;

        [DataMember]
        private IVehicle vecInfo;

        [DataMember]
        private IIstaOperationState operationState;

        [DataMember]
        private IInteractionDataContext interactionDataContext;

        [DataMember]
        private IInteractionProgressModel interactionModelBackground;

        [DataMember]
        private IEnumerable<IModule> activeModules;

        [DataMember]
        private IModule currentExecutingModule;

        [DataMember]
        private IIstaNavigationDataContext navigationDataContext;

        [DataMember]
        private IProgrammingSessionData programmingSessionDataContext;

        [DataMember]
        private MeasurementState measurementState;

        [DataMember]
        private readonly ITreeSearchResults treeSearchResults;

        [DataMember]
        private ObservableCollection<ServiceConsultingModel> serviceConsultings;

        [DataMember]
        private StiModel stiModel;

        [DataMember]
        private DmmModel dmmModel;

        [DataMember]
        private CommonMeasurementData commonMeasurementData;

        [DataMember]
        private DsoModel dsoModel;

        [DataMember]
        private bool isProblemHandlingTraceRunning;

        [DataMember]
        private ObservableCollection<string> infoObjIdentifikatorQDM;

        [DataMember]
        private ObservableCollection<int?> infoObjPriorityQDM;

        [DataMember]
        private bool isQDMModeEnabled;

        [DataMember]
        private bool isQDMDataContext;

        [DataMember]
        private bool testPlanUpdateTrigger;

        [DataMember]
        private TestAutomationData testAutomationData;

        [DataMember]
        public SessionInfo SessionInfo
        {
            get
            {
                return sessionInfo;
            }
            set
            {
                sessionInfo = value;
                OnPropertyChanged("SessionInfo");
            }
        }

        public IDocumentDataContextModel DocumentDataContextModel
        {
            get
            {
                return documentDataContextModel;
            }
            set
            {
                documentDataContextModel = value;
                OnPropertyChanged("DocumentDataContextModel");
            }
        }

        public bool IsImibConnected
        {
            get
            {
                return isImibConnected;
            }
            set
            {
                isImibConnected = value;
                OnPropertyChanged("IsImibConnected");
            }
        }

        public bool IsConnectionManangerShown
        {
            get
            {
                return isConnectionManangerShown;
            }
            set
            {
                isConnectionManangerShown = value;
                OnPropertyChanged("IsConnectionManangerShown");
            }
        }

        public bool IsBitsQueueFull
        {
            get
            {
                return isBitsQueueFull;
            }
            set
            {
                isBitsQueueFull = value;
                OnPropertyChanged("IsBitsQueueFull");
            }
        }

        public bool IsProblemHandlingTraceRunning
        {
            get
            {
                return isProblemHandlingTraceRunning;
            }
            set
            {
                isProblemHandlingTraceRunning = value;
                OnPropertyChanged("IsProblemHandlingTraceRunning");
            }
        }

        public bool IsQDMModeEnabled
        {
            get
            {
                return isQDMModeEnabled;
            }
            set
            {
                isQDMModeEnabled = value;
                OnPropertyChanged("IsQDMModeEnabled");
            }
        }

        public bool IsQDMDataContext
        {
            get
            {
                return isQDMDataContext;
            }
            set
            {
                isQDMDataContext = value;
                OnPropertyChanged("IsQDMDataContext");
            }
        }

        public IProgrammingSessionData ProgrammingSessionDataContext
        {
            get
            {
                return programmingSessionDataContext;
            }
            set
            {
                programmingSessionDataContext = value;
                OnPropertyChanged("ProgrammingSessionDataContext");
            }
        }

        public IVehicle VecInfo
        {
            get
            {
                return vecInfo;
            }
            set
            {
                if (vecInfo != value)
                {
                    vecInfo = value;
                    OnPropertyChanged("VecInfo");
                }
            }
        }

        public IIstaOperationState OperationState
        {
            get
            {
                return operationState;
            }
            set
            {
                if (operationState != value)
                {
                    operationState = value;
                    OnPropertyChanged("OperationState");
                }
            }
        }

        public IInteractionDataContext InteractionDataContext
        {
            get
            {
                return interactionDataContext;
            }
            set
            {
                interactionDataContext = value;
                OnPropertyChanged("InteractionDataContext");
            }
        }

        public IInteractionProgressModel InteractionModelBackground
        {
            get
            {
                return interactionModelBackground;
            }
            set
            {
                interactionModelBackground = value;
                OnPropertyChanged("InteractionModelBackground");
            }
        }

        public IEnumerable<IModule> ActiveModules
        {
            get
            {
                return activeModules;
            }
            set
            {
                activeModules = value;
                OnPropertyChanged("ActiveModules");
            }
        }

        public ObservableCollection<ServiceConsultingModel> ServiceConsultings
        {
            get
            {
                return serviceConsultings;
            }
            set
            {
                serviceConsultings = value;
                OnPropertyChanged("ServiceConsultings");
            }
        }

        public IIstaNavigationDataContext NavigationDataContext
        {
            get
            {
                return navigationDataContext;
            }
            set
            {
                navigationDataContext = value;
                OnPropertyChanged("NavigationDataContext");
            }
        }

        public IModule CurrentExecutingModule
        {
            get
            {
                return currentExecutingModule;
            }
            set
            {
                currentExecutingModule = value;
                OnPropertyChanged("CurrentExecutingModule");
            }
        }

        public MeasurementState MeasurementState
        {
            get
            {
                return measurementState;
            }
            set
            {
                measurementState = value;
                OnPropertyChanged("MeasurementState");
            }
        }

        public ITreeSearchResults TreeSearchResults => treeSearchResults;

        public StiModel StiModel
        {
            get
            {
                return stiModel;
            }
            set
            {
                stiModel = value;
                OnPropertyChanged("StiModel");
            }
        }

        public DmmModel DmmModel
        {
            get
            {
                return dmmModel;
            }
            set
            {
                dmmModel = value;
                OnPropertyChanged("DmmModel");
            }
        }

        public CommonMeasurementData CommonMeasurementData
        {
            get
            {
                return commonMeasurementData;
            }
            set
            {
                commonMeasurementData = value;
                OnPropertyChanged("CommonMeasurementData");
            }
        }

        public DsoModel DsoModel
        {
            get
            {
                return dsoModel;
            }
            set
            {
                dsoModel = value;
                OnPropertyChanged("DsoModel");
            }
        }

        public bool TestPlanUpdateTrigger
        {
            get
            {
                return testPlanUpdateTrigger;
            }
            set
            {
                testPlanUpdateTrigger = value;
                OnPropertyChanged("TestPlanUpdateTrigger");
            }
        }

        public TestAutomationData TestAutomationData
        {
            get
            {
                return testAutomationData;
            }
            set
            {
                testAutomationData = value;
                OnPropertyChanged("TestAutomationData");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public IstaOperationDataContext()
        {
            operationState = new IstaOperationIdleState();
            navigationDataContext = new IstaNavigationDataContext();
            measurementState = new MeasurementState();
            treeSearchResults = new TreeSearchResults();
            serviceConsultings = new ObservableCollection<ServiceConsultingModel>();
            stiModel = new StiModel();
            dmmModel = new DmmModel();
            commonMeasurementData = new CommonMeasurementData();
            dsoModel = new DsoModel();
            infoObjIdentifikatorQDM = new ObservableCollection<string>();
            infoObjPriorityQDM = new ObservableCollection<int?>();
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
