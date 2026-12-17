using BMW.Rheingold.CoreFramework.Contracts.Programming;

namespace BMW.Rheingold.InfoProvider.EDGE.Factories
{
    public class EDGEProcessorFactory
    {
        public static IEDGEProcessor Create(IBackendCallsWatchDog backendCallWatchDog)
        {
            return new EDGEProcessor(EDGEProcessorImplFactory.Create(backendCallWatchDog));
        }
    }
}
