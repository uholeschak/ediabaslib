using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.OnlinePatch;
using BMW.Rheingold.CoreFramework.TableDataHelper;
using BMW.Rheingold.FASTA.Model;
using PsdzClient;
using System;
using System.Collections.Generic;
using System.Xml;
using BMW.Rheingold.CoreFramework.ExecutionBreak;
using BMW.Rheingold.CoreFramework.Operation;
using BMW.Rheingold.CoreFramework.Print;
using BMW.Rheingold.CoreFramework.SessionController;
using BMW.Rheingold.FASTA.Scheme2;

namespace BMW.Rheingold.FASTA
{
    public class Fasta2ServiceNop : IFasta2Service, IFastaSubGroup, IProtocolBasic, IProtocolBasicBase, IFastaGroupingBase, IFastaGrouping, ICyclicJournalizeGroupable
    {
        public IAction<IObjectCalculation> CurrentTestPlan { get; set; }

        public object CyclicalJournalizingDifferentiator => GetType();

        public DateTime EndTime { get; set; }

        public bool HasFeedback { get; set; }

        public string Identifier { get; set; }

        public bool IsValid { get; set; }

        public IList<string> Lang { get; private set; }

        public bool Pannenfall { get; set; }

        public FbmPingData PingData { get; set; }

        public IProtocolBasic ProtocolingInstance => this;

        public DateTime StartTime { get; set; }

        public string Title { get; set; }

        internal ActionNop<IObjectCalculation> CurrentTherapyPlanCalculation { get; private set; }

        internal ActionNop<BMW.Rheingold.CoreFramework.Contracts.FASTA.ITherapyPlan> CurrentTherapyPlanExecution { get; private set; }

        public string MacAddressForRequests
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public Fasta2ServiceNop()
        {
            Lang = new string[1] { "de-DE" };
        }

        public void AddAddedEcu(IEcu ecu)
        {
            Log.Debug("Fasta2ServiceNop.AddAddedEcu()", "Not implemented.");
        }

        public void AddBatteryAlertEvent(string upperThreshold, string actualLevel, string lowerThreshold, BatteryAlertSeverity? severity)
        {
            Log.Debug("Fasta2ServiceNop.AddBatteryAlertEvent()", "Not implemented.");
        }

        public void AddButtonPressedEvent(IList<LocalizedText> buttonText, string maskName, string maskIdent, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.AddButtonPressedEvent()", "Not implemented.");
        }

        public void AddConnectionEvent(BMW.Rheingold.CoreFramework.Contracts.FASTA.DeviceType deviceType, string deviceIdent, string statusChange, string newStatus, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.AddConnectionEvent()", "Not implemented.");
        }

        public void AddDocument(DateTime start, DateTime end, IList<InfoObject> documentInfos, IList<string> lang, LayoutGroup layoutGroup, bool addContent = false)
        {
            Log.Debug("Fasta2ServiceNop.AddDocument()", "Not operation executed.");
        }

        public void AddECUValidationAction(object ecuValidationAction)
        {
            Log.Debug(string.Format("{0}.{1}()", GetType().Name, "AddECUValidationAction"), "Not implemented.");
        }

        public void AddException(string description, string errorCode, string errorLocation, string snapshot, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.AddException()", "Not operation executed.");
        }

        public void AddFeedback(string message, string user, string eMail, IDictionary<string, string> informationObjectConcernToMessage)
        {
            Log.Debug("Fasta2ServiceNop.AddFeedback()", "Not operation executed.");
        }

        public void AddNewFeedback(string message, string user, string eMail, KeyValuePair<string, string> errorLocation, string typeOfMessage)
        {
            Log.Debug("Fasta2ServiceNop.AddFeedback()", "Not operation executed");
        }

        public void AddIfIsNotInLoopOrDoLoopHandling(IAction<object> action, bool verboseLoopLog, bool doLoopHandling)
        {
            Log.Debug("Fasta2ServiceNop.AddIfLastDontFit()", "Not implemented.");
        }

        public void AddLogStatement(string headlineValue, Dictionary<string, string> logStatementEntries, DateTime startTime)
        {
            Log.Debug("Fasta2ServiceNop.AddLogStatement()", "Not operation executed.");
        }

        public void AddInfoLogStatementWhithTitle(bool removePreviousInfoLog, string infoTitle, Dictionary<string, string> logInfoEntries)
        {
            Log.Debug("Fasta2ServiceNop.AddInfoLogStatementWhithTitle()", "Not operation executed.");
        }

        public void AddMaskChangedEvent(string maskName, int maskId)
        {
            Log.Debug(Log.CurrentMethod(), "Not implemented");
        }

        public void AddMaskChangedEvent(string maskName, string maskId)
        {
            Log.Debug(Log.CurrentMethod(), "Not implemented");
        }

        public virtual bool AddMeasuringAction(DateTime start, DateTime end, ActionResult result, string measuredVariable, string actualValue, string actualValueUnit, string desiredValue, string desiredValueUnit, string adaption, string signalName, string deviceIdentification, IList<string> lang)
        {
            Log.Debug("Fasta2ServiceNop.AddMeasuringAction()", "Not operation executed.");
            return false;
        }

        public IMethodCall AddMethodCall(string name, IDictionary<string, string> parameter = null, DateTime? startTime = null)
        {
            Log.Debug("Fasta2ServiceNop.AddMethodCall()", "Not implemented.");
            return new MethodCall(new ActionType
            {
                Item = new MethodCallType()
            });
        }

        public void AddPowerSupplyEvent(string actualPowerSupply)
        {
            Log.Debug("Fasta2ServiceNop.AddPowerSupplyEvent()", "Not implemented.");
        }

        public bool AddServiceCode(string name, string value, LayoutGroup layoutGroup, bool allowMultipleEntries = false, bool bufferIfSessionNotStarted = false, DateTime? timeStamp = null, bool? isSystemTime = null)
        {
            Log.Debug("Fasta2ServiceNop.AddServiceCode()", "Not operation executed.");
            return false;
        }

        public void AddSwtDeactivation(IEnumerable<SwtDeactivation> swtDeactivationData, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.AddSwtDeactivation()", "Not implemented.");
        }

        public string AddTestPlanFaultPattern(string actionId, string structureNodeName, string code, string vfcLocationType, string vfcLocationCode, string layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.AddTestPlanFaultPattern()", "Not operation executed.");
            return string.Empty;
        }

        public void AddUiObjectDisplay(string objectType, string id, string selectedElement, string selectedElementType, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.AddUiObjectDisplay()", "Not operation executed.");
        }

        public void AddVehicleTest(DateTime startTime, DateTime endTime, KindOfVehicleTestType type, IVehicle vehicle, bool filterRelevantOnly, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.AddVehicleTest()", "Not operation executed.");
        }

        public void BeginSession(IdentificationLevel idLev, VersionInformation vi, string langMarket)
        {
            Log.Debug("Fasta2ServiceNop.BeginSession()", "Not operation executed.");
        }

        public void CheckCyclicRestriction(IFastaSubGroup subgroup)
        {
            Log.Debug("Fasta2ServiceNop.CheckCyclicRestriction()", "Not implemented.");
        }

        public void Connect(IVciDevice device)
        {
            Log.Debug("Fasta2ServiceNop.Connect()", "Not operation executed.");
        }

        public IAction<IEcuCommunication> CreateAndAddEcuCommunication(string ecuName, IEnumerable<IEcuJob> ecuJobs, bool doFastaRelevantFiltering, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateAndAddEcuCommunication()", "Not operation executed.");
            return new ActionNop<IEcuCommunication>
            {
                SpecialAction = new EcuCommunicationNop()
            };
        }

        public IAction<IEcuCommunication> CreateAndAddEcuCommunication(IEcu ecu, IEnumerable<IEcuJob> ecuJobs, bool doFastaRelevantFiltering, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateAndAddEcuCommunication()", "Not operation executed.");
            return new ActionNop<IEcuCommunication>
            {
                SpecialAction = new EcuCommunicationNop()
            };
        }

        public void CreateAndAddEcuCommunications(IEnumerable<IEcuJob> ecuJobs, bool doFastaRelevantFiltering, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateAndAddEcuCommunications()", "Not implemented.");
        }

        public IAction<IObjectCalculation> CreateAndAddObjectCalculation(ObjectCalculationObjectType objectType, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateAndAddObjectCalculation()", "Not operation executed.");
            ActionNop<IObjectCalculation> actionNop = new ActionNop<IObjectCalculation>();
            actionNop.SpecialAction = new ObjectCalculationNop();
            if (objectType == ObjectCalculationObjectType.Massnahmenplanberechnung)
            {
                CurrentTherapyPlanCalculation = actionNop;
            }
            return actionNop;
        }

        public IAction<BMW.Rheingold.CoreFramework.Contracts.FASTA.ITherapyPlan> CreateAndAddTherapyPlanExecution(DateTime startTimeTP, DateTime endTimeTP, string reason, ITherapyPlanReport report)
        {
            ActionNop<BMW.Rheingold.CoreFramework.Contracts.FASTA.ITherapyPlan> actionNop = new ActionNop<BMW.Rheingold.CoreFramework.Contracts.FASTA.ITherapyPlan>();
            actionNop.SpecialAction = new TherapyPlanNop();
            CurrentTherapyPlanExecution = actionNop;
            return actionNop;
        }

        public IAction<IUiDiagnosisCode> CreateAndAddUiDiagnosis(LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateAndAddUiDiagnosis()", "Not operation executed.");
            return new ActionNop<IUiDiagnosisCode>
            {
                SpecialAction = new UiDiagnosisCodeNop()
            };
        }

        public IAction<IUiDialog> CreateAndAddUiDialog(string type, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateAndAddUiDialog()", "Not operation executed.");
            return new ActionNop<IUiDialog>
            {
                SpecialAction = new UiDialogNop()
            };
        }

        public IAction<IUiDialog> CreateAndAddUiDialogFromServiceProgram(string type, string methodName)
        {
            Log.Debug("Fasta2ServiceNop.CreateAndAddUiDialogFromServiceProgram()", "Not operation executed.");
            return new ActionNop<IUiDialog>
            {
                SpecialAction = new UiDialogNop()
            };
        }

        public void CreateAndAddVoChange(DateTime startTime, ITherapyPlanReport therapyPlanReport, string faCurrent, string faTarget, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateAndAddVoChange()", "Not implemented.");
        }

        public IAction<IEcuCommunication> CreateEcuCommunication(string ecuName, IEnumerable<IEcuJob> ecuJobs, bool doFastaRelevantFiltering, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateEcuCommunication()", "Not implemented.");
            return new ActionNop<IEcuCommunication>
            {
                SpecialAction = new EcuCommunicationNop()
            };
        }

        public IAction<IEcuCommunication> CreateEcuCommunication(IEcu ecu, IEnumerable<IEcuJob> ecuJobs, bool doFastaRelevantFiltering, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateEcuCommunication()", "Not implemented.");
            return new ActionNop<IEcuCommunication>
            {
                SpecialAction = new EcuCommunicationNop()
            };
        }

        public IFastaSubGroup CreateSubGroup(BMW.Rheingold.CoreFramework.Contracts.FASTA.GroupingType goupType, string title, decimal textId, string layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.CreateSubGroup()", "Not operation executed.");
            return new Fasta2ServiceNop();
        }

        public IFastaGrouping CreateSubGroup(BMW.Rheingold.CoreFramework.Contracts.FASTA.GroupingType groupingType, IList<LocalizedText> subgroupTitleList)
        {
            switch (groupingType)
            {
                case BMW.Rheingold.CoreFramework.Contracts.FASTA.GroupingType.Testmodul:
                    return new TestModuleNop();
                case BMW.Rheingold.CoreFramework.Contracts.FASTA.GroupingType.Servicefunktion:
                case BMW.Rheingold.CoreFramework.Contracts.FASTA.GroupingType.Sonstige:
                    return new Fasta2ServiceNop();
                case BMW.Rheingold.CoreFramework.Contracts.FASTA.GroupingType.Ablaufschritt:
                    Log.Debug("Fasta2ServiceNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new ModuleStepNop();
                case BMW.Rheingold.CoreFramework.Contracts.FASTA.GroupingType.Unterablauf:
                    Log.Debug("Fasta2ServiceNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new SubModuleNop();
                default:
                    Log.Debug("Fasta2ServiceNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return null;
            }
        }

        public IAction<IUiDialog> CreateUiDialog(string type, LayoutGroup layoutGroup, string methodName = null)
        {
            Log.Debug("Fasta2Service.CreateUiDialog()", "Not implemented.");
            return new ActionNop<IUiDialog>
            {
                SpecialAction = new UiDialogNop()
            };
        }

        public bool CyclicJournalizeGroupingComparer(ICyclicJournalizeGroupable obj)
        {
            return Equals(obj);
        }

        public int CyclicJournalizeHashCode()
        {
            return GetHashCode();
        }

        public void Disconnect(IVciDevice device, string reasonDisconnect)
        {
            Log.Debug("Fasta2ServiceNop.Disconnect()", "Not operation executed.");
        }

        public string EndSession(Vehicle vehicle, string istaCaseId)
        {
            Log.Debug("Fasta2ServiceNop.EndSession()", "Not operation executed.");
            return string.Empty;
        }

        public void FillTherapyPlanExecution(string therapyPlanId, StateTypeOfTherapyPlan? stateType, TypeOfTherapyPlan? planType, string basedOnTherapyPlanId, ActionResult result, IEnumerable<ITherapyPlanEntry> therapyPlanEntries, ITherapyPlanReport report, IList<string> lang, IList<SecureFeatureData> sfaTarget = null, IList<SecureFeatureData> sfaCurrent = null, IEnumerable<EnablingCodeData> enablingCodes = null)
        {
            CurrentTherapyPlanExecution.SpecialAction.Init(therapyPlanId, stateType, planType, null, basedOnTherapyPlanId, null, null);
        }

        public void HandOverData()
        {
            Log.Debug("Fasta2ServiceNop.HandOverData()", "Not operation executed.");
        }

        public void InitializeOnlinePatchIfNeeded()
        {
            Log.Debug("Fasta2ServiceNop.InitializeOnlinePatchIfNeeded()", "Not operation executed.");
        }

        public void JournalizeTestplan(DateTime start, DateTime end, TestPlanType testplan)
        {
            Log.Debug("Fasta2ServiceNop.ProtocolTestplanIfNecessary()", "Not implemented.");
        }

        public void ProtocolDialog(DateTime start, string dialog, IList<LocalizedText> titleTextList, IList<LocalizedText> messageTextList, string[] buttonId, string buttonPressed, LayoutGroup layoutGroup, IList<LocalizedText> answerList = null, bool display = true)
        {
            Log.Debug("Fasta2ServiceNop.ProtocolDialog()", "Not operation executed.");
        }

        public void ProtocolEcuTest(DateTime startTime, IEnumerable<JobResultData> formatedJobResults, IEcu ecu, IEnumerable<IEcuJob> ecuJobs, bool doFastaRelevantFiltering, LayoutGroup layoutGroup)
        {
            Log.Debug("Fasta2ServiceNop.ProtocolEcuTest()", "Not implemented.");
        }

        public void ProtocolNetworkchange()
        {
            Log.Debug("Fasta2ServiceNop.ProtocolNetworkchange()", "Not implemented.");
        }

        public void ProtocolOnlinePatch(string patchType, string patchVersion, List<OnlinePatchDownloadStatus> onlinePatchFiles, int countServiceType)
        {
            throw new NotImplementedException();
        }

        public void ProtocolRsuStartFailed(string identifier, string title, string language)
        {
            Log.Debug("Fasta2ServiceNop.ProtocolRsuStartFailed()", "Not operation executed.");
        }

        public void RemoveIfDouble(IFastaSubGroup subgroup)
        {
            Log.Debug("Fasta2ServiceNop.RemoveIfDouble()", "Not implemented.");
        }

        public void ResetCyclicJournalize()
        {
            Log.Debug("Fasta2ServiceNop.ResetCyclicCounter()", "Not implemented.");
        }

        public string SaveBehdat(string fileName, bool sendFastaDataForbidden)
        {
            Log.Debug("Fasta2ServiceNop.SaveBehdat()", "Not implemented.");
            return null;
        }

        public string SaveFstdat(KindOfVehicleTestType type, DateTime startTime, DateTime endTime, Vehicle vehicle, IEnumerable<IEcuJob> ecuJobList, IDictionary<IEcu, IEnumerable<IEcuJob>> missingEcusToEcujobs, bool filterRelevantOnly, string istaCaseId)
        {
            Log.Debug("Fasta2ServiceNop.SaveFstdat()", "Not operation executed.");
            return null;
        }

        public XmlDocument Serialize()
        {
            Log.Debug("Fasta2ServiceNop.Serialize()", "Not implemented.");
            return new XmlDocument();
        }

        public void SetStatus(IList<LocalizedText> statusNameList, IList<LocalizedText> statusValueList)
        {
            Log.Debug("Fasta2ServiceNop.SetStatus()", "Not implemented.");
        }

        public void SetStatus(IEnumerable<JobResultData> jobResults)
        {
            Log.Debug("Fasta2ServiceNop.SetStatus()", "Not implemented.");
        }

        public void SetTitle(IList<LocalizedText> messageTextList)
        {
            Log.Debug("Fasta2ServiceNop.SetTitle()", "Not implemented.");
        }

        public void UpdateProtocolTypeItemToPerformed(ITherapyPlanEntry entry)
        {
            throw new NotImplementedException();
        }

        public void UpdateSessionHeader(Vehicle vecInfo)
        {
            Log.Debug("Fasta2ServiceNop.UpdateSessionHeader()", "Not implemented.");
        }

        public void UpdateSessionHeader(VehicleTestResult vehicleTestResult)
        {
            Log.Debug("Fasta2ServiceNop.UpdateSessionHeader()", "Not implemented.");
        }

        public void UpdateSessionHeader(string istaCaseId)
        {
            Log.Debug("Fasta2ServiceNop.UpdateSessionHeader()", "Not implemented.");
        }

        public void UpdateSessionHeader(FastaExecutionBreak fastaExecutionBreak)
        {
            Log.Debug("Fasta2ServiceNop.UpdateSessionHeader()", "Not implemented.");
        }

        public void WriteLoopEntriesToLog(bool verboseLoop)
        {
            Log.Debug("Fasta2ServiceNop.WriteLoopEntriesToLog()", "Not implemented.");
        }

        public void ProtocolPrintouts(IEnumerable<PrintServiceCode> values)
        {
            Log.Debug(Log.CurrentMethod(), "Not implemented");
        }

        public void ProtocolBackendCalls(Dictionary<BackendServiceType, HeaderTypeSessionInfoBackendRequestListBackendRequest> values)
        {
        }

        public object AddMultiLanguageEFuseInfoTable(string infoTitle, Dictionary<string, TableData> multiLanguageData, DateTime now)
        {
            Log.Debug(Log.CurrentMethod(), "Not implemented");
            return null;
        }
    }
}
