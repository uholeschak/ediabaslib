using System;
using BMW.Authoring.API.Interface.HighVoltageBattery;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery;

namespace BMW.Authoring.API.Implementation.HighVoltageBattery
{
    public class HighVoltageBatteryData : IHighVoltageBatteryData, IHideObjectMembers
    {
        public IApiResult ApiResult { get; set; }

        public HighVoltageBatteryPassResponse HighVoltageBatteryPassData { get; set; }

        public HighVoltageBatteryData(IApiResult apiResult)
        {
            ApiResult = apiResult;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
