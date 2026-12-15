using BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery;

namespace BMW.Rheingold.InfoProvider.HighVoltageBatteryPass
{
    public interface IHighVoltageBatteryProcessor
    {
        WebCallResponse<HighVoltageBatteryPassResponse> SendDataToBackend(string vin);
    }
}
