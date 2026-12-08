using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using System.Collections.Generic;

namespace BMW.Rheingold.FASTA.Model
{
    public class TherapyPlanNop : BMW.Rheingold.CoreFramework.Contracts.FASTA.ITherapyPlan, IProtocolTransaction
    {
        public string BasedOnTherapyPlan { get; set; }

        public ActionResult Result { get; set; }

        public string TherapyPlanId { get; set; }

        public string PlanType { get; set; }

        public string BasedOnCurrentContext { get; set; }

        public string BasedOnTargetContext { get; set; }

        public string FinalContext { get; set; }

        public void Init(string therapyPlanId, StateTypeOfTherapyPlan? stateType, TypeOfTherapyPlan? planType, string basedOnCurrentContext, string basedOnTherapyPlanId, string basedOnTargetContext, string finalContext)
        {
            TherapyPlanId = therapyPlanId;
            PlanType = TherapyPlan.Convert(stateType, planType);
            BasedOnCurrentContext = (string.IsNullOrEmpty(basedOnCurrentContext) ? "n/a" : basedOnCurrentContext);
            BasedOnTherapyPlan = basedOnTherapyPlanId;
            BasedOnTargetContext = (string.IsNullOrEmpty(basedOnTargetContext) ? "n/a" : basedOnTargetContext);
            FinalContext = finalContext;
            Log.Debug("TherapyPlanNop.Init()", "Not operation executed.");
        }

        public IProgramingAction AddAction(string name, bool visible, string programmingResult, TherapyPlanItemOrigin actionAdded)
        {
            Log.Debug("TherapyPlanNop.AddAction()", "Not operation executed.");
            return new ProgramingActionNop();
        }

        public void AddVehicleOrderChange(IList<string> added, IList<string> removed)
        {
            Log.Debug("TherapyPlanNop.AddVehicleOrderChange()", "Not operation executed.");
        }
    }
}
