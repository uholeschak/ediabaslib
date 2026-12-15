using BMW.Rheingold.CoreFramework.Contracts.Programming;

namespace BMW.Rheingold.InfoProvider.HighVoltageBatteryPass.Factories
{
    public class HighVoltageBatteryProcessorImplFactory
    {
        public static IHighVoltageBatteryProcessorImpl Create(IBackendCallsWatchDog watchDog)
        {
            return new HighVoltageBatteryProcessorImpl(watchDog);
        }
    }
}
