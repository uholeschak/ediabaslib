using BMW.Rheingold.CoreFramework.Contracts;

namespace BMW.Rheingold.InfoProvider.VPSProvisioning
{
    public interface IVPSProcessorService
    {
        IBoolResultObject<string> RequestApiGet(string sessionId, string vin);

        IBoolResultObject<string> RequestApiPost(string vehData, string vin);

        IBoolResultObject RequestApiPut(string vehicleFeedbackType, string vehicleData, string vin, string sessionId);
    }
}
