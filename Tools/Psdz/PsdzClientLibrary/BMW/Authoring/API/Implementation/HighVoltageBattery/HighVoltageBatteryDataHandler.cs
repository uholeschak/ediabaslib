using BMW.Authoring.API.Interface.HighVoltageBattery;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.RheingoldSessionController;
using System;
using System.Net;
using BMW.Rheingold.InfoProvider.HighVoltageBatteryPass;

namespace BMW.Authoring.API.Implementation.HighVoltageBattery
{
    public class HighVoltageBatteryDataHandler : IHighVoltageBatteryDataHandler, IHideObjectMembers
    {
        private readonly IAuthoringModule authoringModule;

        private readonly IHighVoltageBatteryProcessor hightVoltageBatteryService;

        private readonly Lazy<Logic> logic;

        public HighVoltageBatteryDataHandler(IAuthoringModule module, IHighVoltageBatteryProcessor hightVoltageBattery)
        {
            authoringModule = module;
            hightVoltageBatteryService = hightVoltageBattery;
            logic = new Lazy<Logic>(() => (Logic)authoringModule.IstaOperationLogic);
        }

        public IHighVoltageBatteryData GetHightVoltageBatteryPass(string vin)
        {
            HighVoltageBatteryPassResponse response = hightVoltageBatteryService.SendDataToBackend(vin).Response;
            ApiResult apiResult = new ApiResult();
            IBackendCallsWatchDog backendCallWatchDog = logic.Value.BackendCallWatchDog;
            if (backendCallWatchDog != null && backendCallWatchDog.LatestBackendResponse.TryGetValue(BackendServiceType.HighVoltageBatteryPass, out var value))
            {
                apiResult.StatusCode = (int)value;
                if (value == HttpStatusCode.OK)
                {
                    apiResult.State = true;
                    apiResult.StatusCode = (int)value;
                }
                else
                {
                    apiResult.ErrorCode = value.ToString();
                }
            }
            else
            {
                apiResult.ErrorMessage = "No backend call retrieve transmission values was done.";
            }
            return new HighVoltageBatteryData(apiResult)
            {
                HighVoltageBatteryPassData = response
            };
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
