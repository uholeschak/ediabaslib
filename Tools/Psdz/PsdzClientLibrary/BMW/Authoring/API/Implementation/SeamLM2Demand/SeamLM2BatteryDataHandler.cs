using BMW.Authoring.API.Interface.SeamLM2Demand;
using BMW.Rheingold.RheingoldSessionController;
using System;
using BMW.Rheingold.InfoProvider.SeamLM2;

namespace BMW.Authoring.API.Implementation.SeamLM2Demand
{
    public class SeamLM2BatteryDataHandler : ISeamLM2BatteryDataHandler, IHideObjectMembers
    {
        private readonly IAuthoringModule authoringModule;

        private readonly ISeamLM2Processor seamLM2Processor;

        private readonly Lazy<Logic> logic;

        public SeamLM2BatteryDataHandler(IAuthoringModule module, ISeamLM2Processor seamLM2ProcessorIn)
        {
            authoringModule = module;
            seamLM2Processor = seamLM2ProcessorIn;
            logic = new Lazy<Logic>(() => (Logic)authoringModule.IstaOperationLogic);
        }

        public ISeamLM2BatteryData GetBatteryDataFromBackend(string vin)
        {
            return new SeamLM2BatteryData(new ApiResult());
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
