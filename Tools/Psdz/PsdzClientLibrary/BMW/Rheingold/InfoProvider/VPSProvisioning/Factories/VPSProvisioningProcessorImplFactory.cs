using BMW.Rheingold.CoreFramework.Contracts.Programming;

namespace BMW.Rheingold.InfoProvider.VPSProvisioning.Factories
{
    public class VPSProvisioningProcessorImplFactory
    {
        public static IVPSProcessorImplNew Create(IBackendCallsWatchDog watchDog)
        {
            return new VPSProcessorImplNew(watchDog);
        }
    }
}
