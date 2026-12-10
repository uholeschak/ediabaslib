using System.Collections.Generic;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;

namespace BMW.Rheingold.CoreFramework.Contracts.KMM
{
    [AuthorAPI(SelectableTypeDeclaration = true)]
    public interface IKmmService
    {
        IList<IKmmPlanElement> CalculateActionPlan(IVehicle vehicle, string goalLevel);

        IKmmModule CreateKmmModule();

        IKmmPlanElement CreateKmmPlanElement(short diagAddr, string oldZbNr, string newZbNr, KmmPlanElementAction action, KmmFlashFlags flashFlags, int flashIndex, int flashSort, string info);

        IList<short> GetExpectedEcuAddresses(IKmmModule kmmModule);
    }
}
