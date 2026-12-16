using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using System;
using BMW.Rheingold.InfoProvider.VPSProvisioning;

namespace BMW.Authoring.API.VPS
{
    public class VPSDataHandler : IVPSDataHandler, IHideObjectMembers
    {
        private readonly IAuthoringModule authoringModule;

        private readonly IVPSProcessorService processorService;

        private readonly string currentVIN;

        public VPSDataHandler(IAuthoringModule module, IVPSProcessorService service)
        {
            authoringModule = module;
            processorService = service;
            currentVIN = authoringModule.IstaOperationLogic.VecInfo.VIN17;
        }

        public IApiResult VPSPostSendVehicleDataToBackend(string vehicleData)
        {
            IBoolResultObject<string> boolResultObject = processorService.RequestApiPost(vehicleData, currentVIN);
            ApiResult apiResult = new ApiResult(boolResultObject);
            if (boolResultObject.ResultObject != null)
            {
                apiResult.Context = boolResultObject.ResultObject;
            }
            Log.Info("VPSSendVehicleDataToBackend", "VPS polling initialized session with status: {0} ", boolResultObject.StatusCode);
            return apiResult;
        }

        [Obsolete]
        public string VPSSendVehicleDataToBackend(string vehicleData)
        {
            IBoolResultObject<string> boolResultObject = processorService.RequestApiPost(vehicleData, currentVIN);
            string resultObject = boolResultObject.ResultObject;
            Log.Info("VPSSendVehicleDataToBackend", "VPS polling initialized session with status: {0} ", boolResultObject.StatusCode);
            return resultObject;
        }

        public IApiResult VPSGetStartPollingToBackend(string vehicleSessionId)
        {
            string method = Log.CurrentMethod();
            Log.Info(method, "SessionId: {0}, VIN: {1}", vehicleSessionId, currentVIN);
            IBoolResultObject<string> boolResultObject = processorService.RequestApiGet(vehicleSessionId, currentVIN);
            ApiResult apiResult = new ApiResult(boolResultObject);
            if (boolResultObject.ResultObject != null)
            {
                apiResult.Context = boolResultObject.ResultObject;
            }
            Log.Info(method, "VPS polling started with status: ", boolResultObject.StatusCode);
            return apiResult;
        }

        [Obsolete]
        public IApiResult VPSStartPollingToBackend(string vehicleSessionId)
        {
            IBoolResultObject<string> boolResultObject = processorService.RequestApiGet(vehicleSessionId, currentVIN);
            ApiResult result = new ApiResult(boolResultObject);
            Log.Info("VPSStartPollingToBackend", "VPS polling started with status: ", boolResultObject.StatusCode);
            return result;
        }

        public IApiResult VPSPutVehicleSessionStatusToBackend(string vehicleData, string vehicleFeedbackType, string sessionId)
        {
            string method = Log.CurrentMethod();
            Log.Info(method, "VehicleData: {0}, VehicleFeedbackType: {1}, SessionId: {2}", vehicleData, vehicleFeedbackType, sessionId);
            IBoolResultObject boolResultObject = processorService.RequestApiPut(vehicleFeedbackType, vehicleData, currentVIN, sessionId);
            ApiResult result = new ApiResult(boolResultObject);
            Log.Info(method, "VPS session status updated with status: ", boolResultObject.StatusCode);
            return result;
        }

        [Obsolete]
        public void VPSVehicleSessionStatusToBackend(string vehicleData, string vehicleFeedbackType, string sessionId)
        {
            IBoolResultObject boolResultObject = processorService.RequestApiPut(vehicleFeedbackType, vehicleData, currentVIN, sessionId);
            Log.Info("VPSVehicleSessionStatusToBackend", "VPS session status updated with status: ", boolResultObject.StatusCode);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
