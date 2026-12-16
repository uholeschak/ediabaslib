using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SeamLM2;

namespace BMW.Rheingold.InfoProvider.SeamLM2
{
    public class SeamLM2Processor : ISeamLM2Processor
    {
        private readonly ISeamLM2ProcessorImpl seamLM2ProcessorImpl;

        public SeamLM2Processor(ISeamLM2ProcessorImpl seamLM2ProcessorImplIn = null)
        {
            seamLM2ProcessorImpl = seamLM2ProcessorImplIn;
        }

        public BackendData<SeamLM2DemandByCategoryResponse> GetDemandsByVinAndDemandCategory(string vin, string demandCategory)
        {
            return seamLM2ProcessorImpl.GetDemandsByVinAndDemandCategory(vin, demandCategory);
        }
    }
}
