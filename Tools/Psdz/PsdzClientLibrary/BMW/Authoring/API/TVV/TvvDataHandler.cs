using System;
using BMW.Rheingold.InfoProvider.SVMD;
using BMW.Rheingold.InfoProvider.SVMD.Interface;

namespace BMW.Authoring.API.TVV
{
    public sealed class TvvDataHandler : ITvvDataHandler, IHideObjectMembers
    {
        private readonly IAuthoringModule authoringModule;

        private readonly string currentVIN;

        private readonly ISVMDProcessorService svmdProcessorService;

        public TvvDataHandler(IAuthoringModule module, ISVMDProcessorService svmdProcessorService)
        {
            authoringModule = module;
            currentVIN = authoringModule.IstaOperationLogic.VecInfo.VIN17;
            this.svmdProcessorService = svmdProcessorService;
        }

        public ITvvData GetTvvDataFromBackend()
        {
            VehicleEmissionResult vehicleEmissionResult = svmdProcessorService.RequestVehicleEmission(currentVIN);
            ApiResult apiResult = new ApiResult(vehicleEmissionResult.resultObject);
            if (apiResult.State)
            {
                return new TvvData
                {
                    TvvType = vehicleEmissionResult.dto.aTypKey,
                    TvvVersion = vehicleEmissionResult.dto.version,
                    ApiResult = apiResult
                };
            }
            return new TvvData
            {
                TvvType = string.Empty,
                TvvVersion = string.Empty,
                ApiResult = apiResult
            };
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
