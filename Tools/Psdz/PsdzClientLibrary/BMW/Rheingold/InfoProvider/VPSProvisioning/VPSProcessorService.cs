using BMW.Rheingold.CoreFramework.Contracts;

namespace BMW.Rheingold.InfoProvider.VPSProvisioning
{
    public class VPSProcessorService : IVPSProcessorService
    {
        private readonly IVPSProcessorImplNew vpsProcessorNew;

        public VPSProcessorService(IVPSProcessorImplNew vPSProcessorImplNew)
        {
            vpsProcessorNew = vPSProcessorImplNew;
        }

        public IBoolResultObject<string> RequestApiGet(string sessionId, string vin)
        {
            return vpsProcessorNew.RequestAPIGet(sessionId, vin).Response;
        }

        public IBoolResultObject<string> RequestApiPost(string vehData, string vin)
        {
            return vpsProcessorNew.RequestAPIPost(vehData, vin).Response;
        }

        public IBoolResultObject RequestApiPut(string vehicleFeedbackType, string vehicleData, string vin, string sessionId)
        {
            return vpsProcessorNew.RequestAPIPut(vehicleFeedbackType, vehicleData, vin, sessionId).Response;
        }
    }
}
