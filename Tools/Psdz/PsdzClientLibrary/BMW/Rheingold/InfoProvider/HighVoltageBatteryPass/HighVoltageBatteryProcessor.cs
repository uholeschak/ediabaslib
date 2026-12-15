using BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery;

namespace BMW.Rheingold.InfoProvider.HighVoltageBatteryPass
{
    public class HighVoltageBatteryProcessor : IHighVoltageBatteryProcessor
    {
        private readonly IHighVoltageBatteryProcessorImpl highVoltageBatteryProcessorImpl;

        public HighVoltageBatteryProcessor(IHighVoltageBatteryProcessorImpl iHighVoltageBatteryProcessorImpl = null)
        {
            highVoltageBatteryProcessorImpl = iHighVoltageBatteryProcessorImpl;
        }

        public WebCallResponse<HighVoltageBatteryPassResponse> SendDataToBackend(string vin)
        {
            return highVoltageBatteryProcessorImpl.SendDataToBackend(vin);
        }
    }
}
