using BMW.Authoring.API;
using BMW.Authoring.API.Interface.SeamLM2Demand;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SeamLM2;

namespace BMW.Authoring.API.Implementation.SeamLM2Demand
{
    public class SeamLM2BatteryData : ISeamLM2BatteryData
    {
        public IApiResult ApiResult { get; set; }

        public SeamLM2DemandByCategoryResponse BatteryDemandData { get; set; }

        public SeamLM2BatteryData(IApiResult apiResult)
        {
            ApiResult = apiResult;
        }
    }
}
