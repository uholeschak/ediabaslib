using System;
using System.Net;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.InfoProvider.BackendConnector;
using BMW.Rheingold.InfoProvider.HighVoltageBatteryPass.Services;
using BMW.Rheingold.InfoProvider.WebcallSpy;

namespace BMW.Rheingold.InfoProvider.HighVoltageBatteryPass;

public class HighVoltageBatteryProcessorImpl : WebcallProcessor<HighVoltageBatteryProcessorImpl>, IHighVoltageBatteryProcessorImpl
{
    private readonly IBackendCallsWatchDog WatchDog;

    public HighVoltageBatteryProcessorImpl(IBackendCallsWatchDog watchDog)
        : base(watchDog, 0)
    {
        WatchDog = watchDog;
    }

    public WebCallResponse<HighVoltageBatteryPassResponse> SendDataToBackend(string vin)
    {
        try
        {
            new BackendConnectorProcessor(WatchDog);
            InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.HighVoltageBatteryPass, out var networkCredentials, out var urls);
            string url = urls[0] ?? "";
            WebCallResponse<HighVoltageBatteryPassResponse> webCallResponse = ExecuteWebCall((HighVoltageBatteryRestWS serviceClient) => serviceClient.GetHighVoltageBatteryPass(vin), url, networkCredentials, BackendServiceType.HighVoltageBatteryPass, preAuthenticate: true, doLogging: false, -1, -1, "SendDataToBackend");
            if (webCallResponse != null)
            {
                return webCallResponse;
            }
            Log.Warning(Log.CurrentMethod(), "Request failed with HTTP status {0}", webCallResponse.HttpStatus);
            return new WebCallResponse<HighVoltageBatteryPassResponse>
            {
                HttpStatus = webCallResponse.HttpStatus
            };
        }
        catch (Exception exception)
        {
            Log.WarningException(Log.CurrentMethod(), exception);
            return new WebCallResponse<HighVoltageBatteryPassResponse>
            {
                HttpStatus = HttpStatusCode.ServiceUnavailable
            };
        }
    }
}
