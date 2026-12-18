using BMW.Rheingold.CoreFramework.Contracts.Programming;

namespace BMW.Rheingold.InfoProvider.EDGE.Factories
{
    public class EDGEProcessorImplFactory
    {
        public static IEDGEProcessorImpl Create(IBackendCallsWatchDog watchDog)
        {
            return new EDGEProcessorImpl(watchDog);
        }
    }
}
