using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.FASTA.Scheme2;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

#pragma warning disable CS0618, CS0219
namespace BMW.Rheingold.FASTA.Model
{
    internal class ProgramingAction : FastaProtocoler, IProgramingAction, IProtocolTransaction
    {
        private static readonly Dictionary<string, string> ProgrammingActionType2Name;

        private static readonly string[] NotPerformedResult;

        private readonly BMW.Rheingold.FASTA.Scheme2.ProgrammingActionType fastaProgrammingActionType;

        public string ActionAdded
        {
            get
            {
                return fastaProgrammingActionType.ActionAdded;
            }
            set
            {
                fastaProgrammingActionType.ActionAdded = value;
            }
        }

        public string Comment
        {
            get
            {
                return fastaProgrammingActionType.Comment;
            }
            set
            {
                fastaProgrammingActionType.Comment = value;
            }
        }

        public DateTime End
        {
            get
            {
                return fastaProgrammingActionType.EndTime;
            }
            set
            {
                fastaProgrammingActionType.EndTime = value;
                fastaProgrammingActionType.EndTimeSpecified = true;
            }
        }

        public string Id
        {
            get
            {
                return fastaProgrammingActionType.Id;
            }
            set
            {
                fastaProgrammingActionType.Id = value;
            }
        }

        public string IsarId
        {
            get
            {
                return fastaProgrammingActionType.IsarId;
            }
            set
            {
                fastaProgrammingActionType.IsarId = value;
            }
        }

        public string Name
        {
            get
            {
                return fastaProgrammingActionType.Name;
            }
            set
            {
                fastaProgrammingActionType.Name = value;
            }
        }

        public string ProgrammingResult
        {
            get
            {
                return fastaProgrammingActionType.Actionresult.ToString();
            }
            set
            {
                string value2 = ConvertActionResultType(value);
                fastaProgrammingActionType.Actionresult = value2.ParseEnum<ActionresultType>();
            }
        }

        public string Protocol
        {
            get
            {
                return fastaProgrammingActionType.Protocol;
            }
            set
            {
                fastaProgrammingActionType.Protocol = value;
            }
        }

        public string Reason
        {
            get
            {
                return fastaProgrammingActionType.Reason;
            }
            set
            {
                fastaProgrammingActionType.Reason = value;
            }
        }

        public ActionResult Result
        {
            get
            {
                return ActionResultMapper(fastaProgrammingActionType.Actionresult);
            }
            set
            {
                fastaProgrammingActionType.Actionresult = ActionResultMapper(value);
            }
        }

        public DateTime Start
        {
            get
            {
                return fastaProgrammingActionType.StartTime;
            }
            set
            {
                fastaProgrammingActionType.StartTime = value;
                fastaProgrammingActionType.StartTimeSpecified = true;
            }
        }

        public IList<LocalizedText> Text
        {
            get
            {
                return new List<LocalizedText>(fastaProgrammingActionType.Text.Select((ProgrammingActionTypeText x) => new LocalizedText(x.Value, x.Language)));
            }
            set
            {
                if (value != null)
                {
                    fastaProgrammingActionType.Text.AddRangeIfNotContains(value.Select((LocalizedText x) => new ProgrammingActionTypeText
                    {
                        Value = x.TextItem,
                        Language = x.Language
                    }));
                }
            }
        }

        public int Tries
        {
            get
            {
                return int.Parse(fastaProgrammingActionType.Tries, CultureInfo.InvariantCulture);
            }
            set
            {
                fastaProgrammingActionType.Tries = value.ToString(CultureInfo.InvariantCulture);
            }
        }

        public bool Visible
        {
            get
            {
                return fastaProgrammingActionType.Visible;
            }
            set
            {
                fastaProgrammingActionType.Visible = value;
            }
        }

        public object HandleSwiEcuActionsState { get; private set; }

        static ProgramingAction()
        {
            NotPerformedResult = new string[3]
            {
            ActionresultType.TODO.ToString(),
            ActionresultType.Suspected.ToString(),
            ActionresultType.SKIPPED.ToString()
            };
            ProgrammingActionType2Name = new Dictionary<string, string>();
            ProgrammingActionType2Name.Add("PRG", "Flash");
            ProgrammingActionType2Name.Add("COD", "Code");
            ProgrammingActionType2Name.Add("FCA", "FscActivate");
            ProgrammingActionType2Name.Add("FCB", "FscBackup");
            ProgrammingActionType2Name.Add("FCD", "FscDeactivate");
            ProgrammingActionType2Name.Add("FCS", "FscStore");
            ProgrammingActionType2Name.Add("HDD", "HddUpdate");
            ProgrammingActionType2Name.Add("IBD", "IbaDeploy");
            ProgrammingActionType2Name.Add("IDS", "BackupIndivData");
            ProgrammingActionType2Name.Add("IDR", "RestoreIndivData");
            ProgrammingActionType2Name.Add("MNT", "Mount");
            ProgrammingActionType2Name.Add("UNM", "Unmount");
            ProgrammingActionType2Name.Add("UPD", "Update");
            ProgrammingActionType2Name.Add("HWA", "Replace");
            ProgrammingActionType2Name.Add("SFW", "SFAWrite");
            ProgrammingActionType2Name.Add("SFD", "SFADelete");
            ProgrammingActionType2Name.Add("SFV", "SFAVerify");
        }

        public ProgramingAction(BMW.Rheingold.FASTA.Scheme2.ProgrammingActionType fastaProgrammingActionType, string programmingActionType, bool visible, string programmingResult, TherapyPlanItemOrigin actionAdded)
        {
            this.fastaProgrammingActionType = fastaProgrammingActionType;
            if (ProgrammingActionType2Name.ContainsKey(programmingActionType))
            {
                Name = ProgrammingActionType2Name[programmingActionType];
            }
            else
            {
                Log.Warning("ProgramingAction.ProgramingAction()", "Unsupported programming action type \"{0}\".", programmingActionType);
                Name = programmingActionType;
            }
            Tries = 0;
            ProgrammingResult = programmingResult;
            ActionAdded = Convert(actionAdded);
            Visible = visible;
        }

        public void AddChannel(string channel)
        {
            ProgrammingActionTypeChannel programmingActionTypeChannel = new ProgrammingActionTypeChannel();
            programmingActionTypeChannel.UsedSpecified = false;
            programmingActionTypeChannel.Value = channel;
            fastaProgrammingActionType.IChannelList.Add(programmingActionTypeChannel);
        }

        private ProgrammingActionTypeCategory Convert(TherapyPlanItemCategory origCategory)
        {
            ProgrammingActionTypeCategory programmingActionTypeCategory = ProgrammingActionTypeCategory.Hardware;
            switch (origCategory)
            {
                case TherapyPlanItemCategory.Hardware:
                    return ProgrammingActionTypeCategory.Hardware;
                case TherapyPlanItemCategory.PostProcessing:
                    return ProgrammingActionTypeCategory.PostProcessing;
                case TherapyPlanItemCategory.ServiceFunctions:
                    return ProgrammingActionTypeCategory.ServiceFunctions;
                case TherapyPlanItemCategory.Software:
                    return ProgrammingActionTypeCategory.Software;
                case TherapyPlanItemCategory.VehicleChange:
                    return ProgrammingActionTypeCategory.VehicleChange;
                default:
                    throw new ArgumentException($"Value '{origCategory.ToString()}' isn't supported.", "origCategory");
            }
        }

        public void Fill(ITherapyPlanAction action, TherapyPlanItemCategory category, IList<SecureFeatureData> targetSecureFeatures = null, IList<SecureFeatureData> currentSecureFeatures = null, IEnumerable<EnablingCodeData> enablingCodes = null)
        {
            if (action is ITherapyPlanAction2 therapyPlanAction)
            {
                ProgrammingResult = therapyPlanAction.StateProgramming.ToString();
            }
            Tries = ((!NotPerformedResult.Contains(ProgrammingResult)) ? 1 : 0);
            IProgrammingAction programmingAction = action as IProgrammingAction;
            IServiceProgramProgramming serviceProgramProgramming = action as IServiceProgramProgramming;
            fastaProgrammingActionType.Category = Convert(category);
            if (programmingAction != null)
            {
                Fill(programmingAction, targetSecureFeatures, currentSecureFeatures, enablingCodes);
            }
            else if (serviceProgramProgramming != null)
            {
                Fill(serviceProgramProgramming);
            }
            if (action is BMW.Rheingold.CoreFramework.Contracts.Programming.ISwiAction swiAction)
            {
                fastaProgrammingActionType.Id = swiAction.XepSwiAction.Name;
            }
        }

        public void AddEcuData(IEcuProgrammingInfo ecuProgInfo)
        {
            if (ecuProgInfo != null)
            {
                Fill(ecuProgInfo.Ecu, fastaProgrammingActionType.Ecu);
                fastaProgrammingActionType.Ecu.SetVariantOrDefault(ecuProgInfo.Ecu.ProgrammingVariantName);
            }
            else
            {
                fastaProgrammingActionType.Ecu = null;
            }
        }

        private void Fill(IProgrammingAction programmingAction, IList<SecureFeatureData> targetSecureFeatures, IList<SecureFeatureData> currentSecureFeatures, IEnumerable<EnablingCodeData> enablingCodes)
        {
            IList<ISgbmIdChange> sgbmIds = programmingAction.SgbmIds;
            if (sgbmIds != null)
            {
                foreach (ISgbmIdChange item in sgbmIds)
                {
                    AddDescription("SGBM-ID", item.Actual, item.Target);
                }
            }
            if (programmingAction.Type == BMW.Rheingold.CoreFramework.Contracts.Programming.ProgrammingActionType.FscActivate || programmingAction.Type == BMW.Rheingold.CoreFramework.Contracts.Programming.ProgrammingActionType.FscDeactivate)
            {
                AddFscDescriptionField(programmingAction, enablingCodes);
            }
            if (programmingAction.Type == BMW.Rheingold.CoreFramework.Contracts.Programming.ProgrammingActionType.SFAWrite || programmingAction.Type == BMW.Rheingold.CoreFramework.Contracts.Programming.ProgrammingActionType.SFADelete)
            {
                AddSfaDescriptionField(programmingAction, targetSecureFeatures, currentSecureFeatures);
            }
            Start = programmingAction.StartExecution;
            End = programmingAction.EndExecution;
            ICollection<IEscalationStep> escalationSteps = programmingAction.EscalationSteps;
            if (!escalationSteps.Any())
            {
                return;
            }
            Tries = escalationSteps.Count;
            int num = 0;
            foreach (IEscalationStep item2 in escalationSteps)
            {
                num++;
                if (item2 == null)
                {
                    Log.Error("ProgramingAction.Fill()", "Skip escalation step {1}/{2} of programming action \"{0}\", because it is null.", programmingAction.Title, num, Tries);
                    continue;
                }
                ProgrammingActionTypeEscalationStep programmingActionTypeEscalationStep = new ProgrammingActionTypeEscalationStep();
                programmingActionTypeEscalationStep.ErrorList = FillErrorList(item2);
                programmingActionTypeEscalationStep.StartTime = item2.StartTime;
                programmingActionTypeEscalationStep.EndTime = item2.EndTime;
                programmingActionTypeEscalationStep.Step = item2.Step;
                string value = ConvertActionResultType(item2.State.ToString());
                programmingActionTypeEscalationStep.Actionresult = value.ParseEnum<ActionresultType>();
                fastaProgrammingActionType.Escalation.Add(programmingActionTypeEscalationStep);
            }
        }

        private void AddFscDescriptionField(IProgrammingAction programmingAction, IEnumerable<EnablingCodeData> enablingCodes)
        {
            if (enablingCodes == null)
            {
                Log.Warning(Log.CurrentMethod(), "Protocolling an FSC action, but enablingCodes is null. Skipping SWID description tag.");
                return;
            }
            if (enablingCodes.Count() == 0)
            {
                Log.Warning(Log.CurrentMethod(), "Protocolling an FSC action, but enablingCodes is empty. Skipping SWID description tag.");
                return;
            }
            foreach (EnablingCodeData item in enablingCodes.Where((EnablingCodeData x) => x != null && programmingAction.AffectedEcuDiagAddr.Contains(x.DiagAddrAsInt)))
            {
                string text = string.Format(CultureInfo.InvariantCulture, $"0x{item.ApplicationNumber:X4}{item.SoftwareUpdateIndex:X4}");
                string title = item.Title;
                if (programmingAction.Type == BMW.Rheingold.CoreFramework.Contracts.Programming.ProgrammingActionType.FscActivate)
                {
                    AddDescription("SWID", "--", title + " (" + text + ")");
                }
                else
                {
                    AddDescription("SWID", title + " (" + text + ")", "--");
                }
            }
        }

        private void AddSfaDescriptionField(IProgrammingAction programmingAction, IList<SecureFeatureData> targetSecureFeatures, IList<SecureFeatureData> currentSecureFeatures)
        {
            bool flag = programmingAction is ISystemSfaProgrammingAction;
            if (programmingAction.Type == BMW.Rheingold.CoreFramework.Contracts.Programming.ProgrammingActionType.SFAWrite)
            {
                if (targetSecureFeatures == null)
                {
                    Log.Warning(Log.CurrentMethod(), "Protocolling an SFA action, but targetSecureFeatures is null. Skipping Feature ID description tag.");
                    return;
                }
                if (targetSecureFeatures.Count != 0)
                {
                    foreach (int item in programmingAction.AffectedEcuDiagAddr)
                    {
                        foreach (SecureFeatureData targetSecureFeature in targetSecureFeatures)
                        {
                            if (item == targetSecureFeature.DiagAddrAsInt && flag == SecureFeatureData.IsSystemFeature(targetSecureFeature.FeatureIdAsInt))
                            {
                                if (flag)
                                {
                                    AddDescription("Feature ID", "--", string.Format(CultureInfo.InvariantCulture, "0x{0:X6}", targetSecureFeature.FeatureIdAsInt));
                                }
                                else
                                {
                                    AddDescription("Feature ID", "--", string.Format(CultureInfo.InvariantCulture, "{0} 0x{1:X6}", targetSecureFeature.Description, targetSecureFeature.FeatureIdAsInt));
                                }
                            }
                        }
                    }
                    return;
                }
                Log.Warning(Log.CurrentMethod(), "Protocolling an SFA action, but targetSecureFeatures is empty. Skipping Feature ID description tag.");
            }
            else
            {
                if (programmingAction.Type != BMW.Rheingold.CoreFramework.Contracts.Programming.ProgrammingActionType.SFADelete)
                {
                    return;
                }
                if (currentSecureFeatures == null)
                {
                    Log.Warning(Log.CurrentMethod(), "Protocolling an SFA action, but currentSecureFeatures is null. Skipping Feature ID description tag.");
                    return;
                }
                if (currentSecureFeatures.Count != 0)
                {
                    foreach (int item2 in programmingAction.AffectedEcuDiagAddr)
                    {
                        foreach (SecureFeatureData currentSecureFeature in currentSecureFeatures)
                        {
                            if (item2 == currentSecureFeature.DiagAddrAsInt && flag == SecureFeatureData.IsSystemFeature(currentSecureFeature.FeatureIdAsInt))
                            {
                                if (flag)
                                {
                                    AddDescription("Feature ID", string.Format(CultureInfo.InvariantCulture, "0x{0:X6}", currentSecureFeature.FeatureIdAsInt), "--");
                                }
                                else
                                {
                                    AddDescription("Feature ID", string.Format(CultureInfo.InvariantCulture, "{0} 0x{1:X6}", currentSecureFeature.Description, currentSecureFeature.FeatureIdAsInt), "--");
                                }
                            }
                        }
                    }
                    return;
                }
                Log.Warning(Log.CurrentMethod(), "Protocolling an SFA action, but currentSecureFeatures is empty. Skipping Feature ID description tag.");
            }
        }

        private void AddSwiActions(string linkType, IEnumerable<ISwiActionReport> swiActions)
        {
            if (swiActions != null && swiActions.Any())
            {
                swiActions.ForEach(delegate (ISwiActionReport x)
                {
                    AddSwiAction(linkType, x);
                });
            }
        }

        private void AddSwiAction(string linkType, ISwiActionReport swiAction)
        {
            if (swiAction != null)
            {
                BMW.Rheingold.FASTA.Scheme2.SwiActionType swiActionType = new BMW.Rheingold.FASTA.Scheme2.SwiActionType();
                swiActionType.Link = ContentOrDefault(linkType, "unknown");
                swiActionType.Name = ContentOrDefault(swiAction.Name, "unknown");
                swiActionType.Category = ContentOrDefault(swiAction.Category, "unknown");
                swiActionType.Visible = swiAction.IsVisible;
                swiActionType.LinkedTo.AddRange(swiAction.LinkedTo);
                fastaProgrammingActionType.SwiAction.Add(swiActionType);
            }
        }

        private void Fill(IServiceProgramProgramming serviceProgramProgramming)
        {
            if (serviceProgramProgramming.StartExecution.HasValue)
            {
                Start = serviceProgramProgramming.StartExecution.Value;
            }
            if (serviceProgramProgramming.EndExecution.HasValue)
            {
                End = serviceProgramProgramming.EndExecution.Value;
            }
            fastaProgrammingActionType.Id = serviceProgramProgramming.Identifier;
            AddSwiActions(serviceProgramProgramming.LinkType.ToString(), serviceProgramProgramming.SwiActionReport);
        }

        private string Convert(TherapyPlanItemOrigin actionAdded)
        {
            ActionOrigin actionOrigin;
            switch (actionAdded)
            {
                case TherapyPlanItemOrigin.Diagnosis:
                    actionOrigin = ActionOrigin.diagnosis;
                    break;
                case TherapyPlanItemOrigin.Logistics:
                    actionOrigin = ActionOrigin.logistic;
                    break;
                case TherapyPlanItemOrigin.System:
                    actionOrigin = ActionOrigin.system;
                    break;
                case TherapyPlanItemOrigin.User:
                    actionOrigin = ActionOrigin.manual;
                    break;
                default:
                    actionOrigin = ActionOrigin.unknown;
                    break;
            }
            return actionOrigin.ToString();
        }

        private string ConvertActionResultType(string from)
        {
            switch (from)
            {
                case "NotCalled":
                case "ActionPlanned":
                    return "TODO";
                case "ActionSuccessful":
                    return "SUCCESS";
                case "Performed":
                    return "Performed";
                case "ActionFailed":
                    return "FAILURE";
                case "Canceled":
                    return "Canceled";
                case "ActionWarning":
                    return "WARNING";
                case "MissingPrerequisitesForAction":
                    return "NotExecutable";
                case "Suspected":
                    return "Suspected";
                default:
                    Log.Error("ProgrammingAction.ConvertActionResultType()", "Unsupported execution state \"{0}\".", from);
                    return "UNKNOWN";
            }
        }

        private void AddDescription(string criterion, string current, string target)
        {
            ProgrammingActionTypeDescription programmingActionTypeDescription = new ProgrammingActionTypeDescription();
            programmingActionTypeDescription.Criterion = ContentOrDefault(criterion);
            programmingActionTypeDescription.Current = ContentOrDefault(current);
            programmingActionTypeDescription.Target = ContentOrDefault(target);
            fastaProgrammingActionType.Descriptions.Add(programmingActionTypeDescription);
        }

        private ObservableCollection<ProgrammingErrorEntryType> FillErrorList(IEscalationStep escalationSteps)
        {
            ObservableCollection<ProgrammingErrorEntryType> observableCollection = null;
            if (escalationSteps.Errors.Any())
            {
                observableCollection = new ObservableCollection<ProgrammingErrorEntryType>();
                foreach (IProgrammingFailure error in escalationSteps.Errors)
                {
                    ProgrammingErrorEntryType programmingErrorEntryType = new ProgrammingErrorEntryType();
                    programmingErrorEntryType.ErrorId = error.Id;
                    programmingErrorEntryType.Code = error.MessageId;
                    programmingErrorEntryType.Text = error.Message;
                    programmingErrorEntryType.ContextInfo = null;
                    observableCollection.Add(programmingErrorEntryType);
                }
            }
            return observableCollection;
        }
    }
}
