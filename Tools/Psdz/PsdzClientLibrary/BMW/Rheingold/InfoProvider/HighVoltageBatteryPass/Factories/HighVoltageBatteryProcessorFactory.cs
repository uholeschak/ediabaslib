using BMW.Rheingold.CoreFramework.Contracts.Programming;

namespace BMW.Rheingold.InfoProvider.HighVoltageBatteryPass.Factories
{
    public class HighVoltageBatteryProcessorFactory
    {
        public static IHighVoltageBatteryProcessor Create(IBackendCallsWatchDog backendCallsWatchDog)
        {
            return new HighVoltageBatteryProcessor(HighVoltageBatteryProcessorImplFactory.Create(backendCallsWatchDog));
        }
    }
}
