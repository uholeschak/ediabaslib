using BMW.Rheingold.CoreFramework.Contracts;

namespace BMW.Rheingold.InfoProvider.VPSProvisioning
{
    public interface IVPSProcessorImplNew
    {
        WebCallResponse<IBoolResultObject<string>> RequestAPIGet(string sessionID, string vin);

        WebCallResponse<IBoolResultObject<string>> RequestAPIPost(string vehicleData, string vin);

        WebCallResponse<IBoolResultObject> RequestAPIPut(string vehicleFeedbackType, string vehicleData, string vin, string sessionId);
    }
}
