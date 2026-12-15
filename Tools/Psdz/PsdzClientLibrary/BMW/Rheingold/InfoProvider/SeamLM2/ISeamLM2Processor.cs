using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SeamLM2;

namespace BMW.Rheingold.InfoProvider.SeamLM2
{
    public interface ISeamLM2Processor
    {
        BackendData<SeamLM2DemandByCategoryResponse> GetDemandsByVinAndDemandCategory(string vin, string demandCategory);
    }
}
