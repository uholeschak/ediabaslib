using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.Programming;
using System.Collections.Generic;
using BMW.Rheingold.FASTA.Scheme2;

namespace BMW.Rheingold.FASTA.Model
{
    internal class TherapyPlan : FastaProtocoler, BMW.Rheingold.CoreFramework.Contracts.FASTA.ITherapyPlan, IProtocolTransaction
    {
        private readonly object sycronisationVariable;

        private readonly TherapyPlanType therapyPlanType;

        public string BasedOnTherapyPlan
        {
            get
            {
                return therapyPlanType.References.BasedOnTherapyPlanId;
            }
            set
            {
                therapyPlanType.References.BasedOnTherapyPlanId = value;
            }
        }

        public string BasedOnCurrentContext
        {
            get
            {
                return therapyPlanType.References.BasedOnCurrentContext;
            }
            set
            {
                therapyPlanType.References.BasedOnCurrentContext = value;
            }
        }

        public string BasedOnTargetContext
        {
            get
            {
                return therapyPlanType.References.BasedOnTargetContext;
            }
            set
            {
                therapyPlanType.References.BasedOnTargetContext = value;
            }
        }

        public string FinalContext
        {
            get
            {
                return therapyPlanType.References.FinalContext;
            }
            set
            {
                therapyPlanType.References.FinalContext = value;
            }
        }

        public string TherapyPlanId
        {
            get
            {
                return therapyPlanType.TherapyPlanId;
            }
            set
            {
                therapyPlanType.TherapyPlanId = value;
            }
        }

        public string PlanType
        {
            get
            {
                return therapyPlanType.PlanType;
            }
            set
            {
                therapyPlanType.PlanType = value;
            }
        }

        public ActionResult Result
        {
            get
            {
                return ActionResult.None;
            }
            set
            {
            }
        }

        internal TherapyPlan(object sycronisationVariable, TherapyPlanType therapyPlanType)
        {
            this.sycronisationVariable = sycronisationVariable;
            this.therapyPlanType = therapyPlanType;
        }

        public void Init(string therapyPlanId, StateTypeOfTherapyPlan? stateType, TypeOfTherapyPlan? planType, string basedOnCurrentContext, string basedOnTherapyPlanId, string basedOnTargetContext, string finalContext)
        {
            therapyPlanType.TherapyPlanId = therapyPlanId;
            therapyPlanType.PlanType = Convert(stateType, planType);
            therapyPlanType.References.BasedOnCurrentContext = (string.IsNullOrEmpty(basedOnCurrentContext) ? "n/a" : basedOnCurrentContext);
            therapyPlanType.References.BasedOnTherapyPlanId = basedOnTherapyPlanId;
            therapyPlanType.References.BasedOnTargetContext = (string.IsNullOrEmpty(basedOnTargetContext) ? "n/a" : basedOnTargetContext);
            therapyPlanType.References.FinalContext = finalContext;
        }

        public void AddVehicleOrderChange(IList<string> added, IList<string> removed)
        {
            added.ForEach(delegate (string x)
            {
                therapyPlanType.VehicleOrderChange.Add.Add(x);
            });
            removed.ForEach(delegate (string x)
            {
                therapyPlanType.VehicleOrderChange.Delete.Add(x);
            });
        }

        public IProgramingAction AddAction(string name, bool visible, string programmingResult, TherapyPlanItemOrigin actionAdded)
        {
            lock (sycronisationVariable)
            {
                BMW.Rheingold.FASTA.Scheme2.ProgrammingActionType programmingActionType = new BMW.Rheingold.FASTA.Scheme2.ProgrammingActionType();
                ProgramingAction result = new ProgramingAction(programmingActionType, name, visible, programmingResult, actionAdded);
                therapyPlanType.ProgrammingActionList.Add(programmingActionType);
                return result;
            }
        }

        internal static string Convert(StateTypeOfTherapyPlan? stateType, TypeOfTherapyPlan? type)
        {
            string text;
            switch (stateType)
            {
                case StateTypeOfTherapyPlan.EmptyPlan:
                    text = "empty plan";
                    break;
                case StateTypeOfTherapyPlan.ExecutablePlan:
                    text = "executable plan";
                    break;
                case StateTypeOfTherapyPlan.ServiceFunctionPlan:
                    text = "servicefunction plan";
                    break;
                case StateTypeOfTherapyPlan.ServiceFunctionEmptyPlan:
                    text = "servicefunction empty plan";
                    break;
                case StateTypeOfTherapyPlan.FinalReport:
                    text = "final report";
                    break;
                case StateTypeOfTherapyPlan.StatusReport:
                    text = "status report";
                    break;
                default:
                    Log.Warning("PlanType could not be specified clearly. PlanType gets filled with 'n/a'. stateType: '{0}' type: '{1}'", stateType?.ToString(), type?.ToString());
                    return "n/a";
            }
            switch (type)
            {
                case TypeOfTherapyPlan.CodingOnly:
                    return text + " (coding only)";
                case TypeOfTherapyPlan.Extended:
                    return text + " (extended)";
                case TypeOfTherapyPlan.Native:
                    return text + " (native)";
                case TypeOfTherapyPlan.Special:
                    return text + " (special)";
                default:
                    Log.Warning("PlanType could not be specified clearly. PlanType gets filled with 'n/a'. stateType: '{0}' type: '{1}'", stateType?.ToString(), type?.ToString());
                    return "n/a";
            }
        }
    }
}
