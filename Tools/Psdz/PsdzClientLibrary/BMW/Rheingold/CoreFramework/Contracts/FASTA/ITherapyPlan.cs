using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.Programming;
using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.Contracts.FASTA
{
    public interface ITherapyPlan : IProtocolTransaction
    {
        string BasedOnTherapyPlan { get; set; }

        string BasedOnCurrentContext { get; set; }

        string BasedOnTargetContext { get; set; }

        string FinalContext { get; set; }

        string TherapyPlanId { get; set; }

        string PlanType { get; set; }

        void Init(string therapyPlanId, StateTypeOfTherapyPlan? stateType, TypeOfTherapyPlan? planType, string basedOnCurrentContext, string basedOnTherapyPlanId, string basedOnTargetContext, string finalContext);

        IProgramingAction AddAction(string name, bool visible, string programmingResult, TherapyPlanItemOrigin actionAdded);

        void AddVehicleOrderChange(IList<string> added, IList<string> removed);
    }
}
