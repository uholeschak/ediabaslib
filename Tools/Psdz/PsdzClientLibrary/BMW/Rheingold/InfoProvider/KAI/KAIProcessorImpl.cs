using System;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.InfoProvider.KAI.Models;
using BMW.Rheingold.InfoProvider.KAI.Services;
using BMW.Rheingold.InfoProvider.WebcallSpy;

namespace BMW.Rheingold.InfoProvider.KAI
{
    public class KAIProcessorImpl : WebcallProcessor<KAIProcessorImpl>, IKAIProcessorImpl
    {
        public KAIProcessorImpl(IBackendCallsWatchDog watchDog, int defaultRetries = 0)
            : base(watchDog, defaultRetries)
        {
        }

        public WebCallResponse<GetVehicleServiceForecastResponse> GetVehicleServiceForecast(string buNo, string vin)
        {
            InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.KAIServiceForecast, out var networkCredentials, out var urls);
            try
            {
                string url = CreateFullUrl(urls[0], vin);
                WebCallResponse<GetVehicleServiceForecastResponse> webCallResponse = ExecuteWebCall((KAIRestWS serviceClient) => serviceClient.GetVehicleServiceForecast(buNo), url, networkCredentials, BackendServiceType.KAIServiceForecast, preAuthenticate: true, doLogging: false, -1, -1, "GetVehicleServiceForecast");
                if (webCallResponse != null)
                {
                    return webCallResponse;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("GetVehicleServiceForecast", exception);
            }
            return null;
        }

        public GetHistoryVehicleLP2Response GetServiceHistoryLP2(string buNo, string vin)
        {
            InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.KAIGetServiceHistory, out var networkCredentials, out var urls);
            try
            {
                string url = CreateFullUrl(urls[0], vin);
                WebCallResponse<GetHistoryVehicleLP2Response> webCallResponse = ExecuteWebCall((KAIRestWS serviceClient) => serviceClient.GetServiceHistoryLP2(buNo), url, networkCredentials, BackendServiceType.KAIGetServiceHistory, preAuthenticate: true, doLogging: false, -1, -1, "GetServiceHistoryLP2");
                if (webCallResponse != null)
                {
                    return webCallResponse.Response;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
            }
            return null;
        }

        public SendServiceEntryResponse SendMaintenanceEntry(string buNo, string vin, SendServiceEntryRequest serviceEntryRequest)
        {
            InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.KAISendMaintenanceEntry, out var networkCredentials, out var urls);
            try
            {
                string url = CreateFullUrl(urls[0], vin);
                WebCallResponse<SendServiceEntryResponse> webCallResponse = ExecuteWebCall((KAIRestWS serviceClient) => serviceClient.SendMaintenanceEntry(buNo, serviceEntryRequest), url, networkCredentials, BackendServiceType.KAISendMaintenanceEntry, preAuthenticate: true, doLogging: false, -1, -1, "SendMaintenanceEntry");
                if (webCallResponse != null)
                {
                    return webCallResponse.Response;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
            }
            return null;
        }

        private string CreateFullUrl(string url, string vin)
        {
            return string.Format(url, vin);
        }
    }
}
