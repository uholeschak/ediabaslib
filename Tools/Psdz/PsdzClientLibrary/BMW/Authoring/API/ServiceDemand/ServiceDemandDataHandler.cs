using BMW.Rheingold.RheingoldSessionController;
using System;
using System.Collections.Generic;

namespace BMW.Authoring.API.ServiceDemand
{
    public class ServiceDemandDataHandler : IServiceDemandDataHandler, IHideObjectMembers
    {
        private readonly Lazy<Logic> logic;

        public ServiceDemandDataHandler(IAuthoringModule authoringModule)
        {
            logic = new Lazy<Logic>(() => (Logic)authoringModule.IstaOperationLogic);
        }

        public IApiResult SendServiceDemandDataToBackend(Dictionary<string, string> pathValuePair)
        {
            return new ApiResult(logic.Value.SendBatteryData(pathValuePair));
        }

        public void SendSpeedlinkDataToBackend()
        {
            logic.Value.SendSpeedlinkDataInBackground();
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
