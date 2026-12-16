using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.KAI.Models;

namespace BMW.Rheingold.InfoProvider.KAI
{
    public interface IKAIProcessor
    {
        GetHistoryVehicleLP2Response GetServiceHistoryLP2(string buNo, string vin);

        SendServiceEntryResponse SendMaintenanceEntry(string buNo, string vin, SendServiceEntryRequest serviceEntryRequest);

        IBoolResultObject<GetVehicleServiceForecastResponse> GetVehicleServiceForecast(string buNo, string vin);
    }
}
