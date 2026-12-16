using BMW.Rheingold.CoreFramework.Contracts;

namespace BMW.Rheingold.InfoProvider.VPSProvisioning
{
    public static class VPSProcessorServiceFactory
    {
        public static IVPSProcessorService Create(IVPSProcessorImplNew vpsProcessorImplNew)
        {
            return new VPSProcessorService(vpsProcessorImplNew);
        }
    }
}
