using BMW.Rheingold.CoreFramework.Contracts.Programming;

namespace BMW.Rheingold.InfoProvider.EDGE
{
    public class EDGEProcessorImplFactory
    {
        public static IEDGEProcessorImpl Create(IBackendCallsWatchDog watchDog)
        {
            return new EDGEProcessorImpl(watchDog);
        }
    }
}
