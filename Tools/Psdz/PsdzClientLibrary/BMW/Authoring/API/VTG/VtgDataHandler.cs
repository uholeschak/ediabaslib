using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.RheingoldSessionController;
using System;
using System.Net;

namespace BMW.Authoring.API.VTG
{
    public class VtgDataHandler : IVtgDataHandler, IHideObjectMembers
    {
        private readonly Lazy<Logic> logic;

        public VtgDataHandler(IAuthoringModule authoringModule)
        {
            logic = new Lazy<Logic>(() => (Logic)authoringModule.IstaOperationLogic);
        }

        public IVtgData GetVtgDataFromBackend()
        {
            TransmissionDataType transmissionDataType = logic.Value.VecInfo.TransmissionDataType;
            ApiResult apiResult = new ApiResult();
            IBackendCallsWatchDog backendCallWatchDog = logic.Value.BackendCallWatchDog;
            if (backendCallWatchDog != null && backendCallWatchDog.LatestBackendResponse.TryGetValue(BackendServiceType.ServiceStateLayer2, out var value))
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
            apiResult.ErrorMessage = "No backend call retrieve transmission values was done.";
            VtgData vtgData = new VtgData(apiResult);
            if (apiResult.State)
            {
                if (!string.IsNullOrWhiteSpace(transmissionDataType.TransmissionClassValue))
                {
                    vtgData.VtgClass = transmissionDataType.TransmissionClassValue;
                }
                if (!string.IsNullOrWhiteSpace(transmissionDataType.TransmissionClassVersion))
                {
                    vtgData.VtgVersion = transmissionDataType.TransmissionClassVersion;
                }
                if (!string.IsNullOrWhiteSpace(transmissionDataType.VtgSerialNumber))
                {
                    vtgData.VtgSerialNumber = transmissionDataType.VtgSerialNumber;
                }
                if (transmissionDataType.VtgCalculatedCharacteristicCurve != -1)
                {
                    vtgData.VtgCalculatedCharacteristicCurve = transmissionDataType.VtgCalculatedCharacteristicCurve;
                }
            }
            return vtgData;
        }

        public void SendVtgDataToBackend(string vtgClass, string vtgVersion, string vtgSerialNumber, int vtgCalculatedCharacteristicsCurve)
        {
            logic.Value.VecInfo.TransmissionDataType.UpdateTransmissionDataValues(vtgClass, vtgVersion, vtgSerialNumber, vtgCalculatedCharacteristicsCurve, isFromVehicle: true);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
