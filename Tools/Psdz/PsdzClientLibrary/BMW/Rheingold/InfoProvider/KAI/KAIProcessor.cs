using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using System;
using System.Linq;
using System.Net;
using BMW.Rheingold.InfoProvider.KAI.Models;

namespace BMW.Rheingold.InfoProvider.KAI;

public class KAIProcessor : IKAIProcessor, IDisposable
{
    private readonly IKAIProcessorImpl kaiProcessorImpl;

    public KAIProcessor(IKAIProcessorImpl kaiProcessorImpl)
    {
        this.kaiProcessorImpl = kaiProcessorImpl;
    }

    public void Dispose()
    {
    }

    public GetHistoryVehicleLP2Response GetServiceHistoryLP2(string buNo, string vin)
    {
        return kaiProcessorImpl.GetServiceHistoryLP2(buNo, vin);
    }

    public SendServiceEntryResponse SendMaintenanceEntry(string buNo, string vin, SendServiceEntryRequest serviceEntryRequest)
    {
        return kaiProcessorImpl.SendMaintenanceEntry(buNo, vin, serviceEntryRequest);
    }

    public IBoolResultObject<GetVehicleServiceForecastResponse> GetVehicleServiceForecast(string buNo, string vin)
    {
        BoolResultObject<GetVehicleServiceForecastResponse> boolResultObject = new BoolResultObject<GetVehicleServiceForecastResponse>();
        try
        {
            WebCallResponse<GetVehicleServiceForecastResponse> vehicleServiceForecast = kaiProcessorImpl.GetVehicleServiceForecast(buNo, vin);
            if (vehicleServiceForecast == null)
            {
                boolResultObject.ErrorMessage = "Null response received from KAI Service Forecast implementation.";
            }
            else
            {
                boolResultObject.ResultObject = vehicleServiceForecast.Response;
                switch (vehicleServiceForecast.HttpStatus)
                {
                    case HttpStatusCode.OK:
                    case HttpStatusCode.Accepted:
                        boolResultObject.Result = true;
                        break;
                    default:
                        boolResultObject.ErrorMessage = vehicleServiceForecast?.Response?.Errors?.Select((ErrorDto x) => x.Message).FirstOrDefault()?.ToString() ?? vehicleServiceForecast?.Error;
                        if (vehicleServiceForecast != null && vehicleServiceForecast.HttpStatus.HasValue)
                        {
                            boolResultObject.ErrorCode = vehicleServiceForecast.HttpStatus.Value.ToString();
                        }
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Log.WarningException(Log.CurrentMethod(), ex);
            boolResultObject.ErrorMessage = ex.Message;
        }
        boolResultObject.Time = DateTime.Now;
        return boolResultObject;
    }
}
