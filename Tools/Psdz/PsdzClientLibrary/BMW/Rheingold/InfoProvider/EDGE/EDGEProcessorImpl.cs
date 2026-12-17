using System;
using System.Net;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.InfoProvider.EDGE.Services;
using BMW.Rheingold.InfoProvider.WebcallSpy;

namespace BMW.Rheingold.InfoProvider.EDGE
{
    public class EDGEProcessorImpl : WebcallProcessor<EDGEProcessorImpl>, IEDGEProcessorImpl
    {
        public EDGEProcessorImpl(IBackendCallsWatchDog watchDog)
            : base(watchDog, 0)
        {
        }

        public HttpStatusCode SendDataToBackend(string vin17, object data, BackendServiceType backendServiceType)
        {
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(backendServiceType, out var networkCredentials, out var urls);
                string[] array = urls;
                int num = 0;
                if (num < array.Length)
                {
                    string url = array[num] + "/" + vin17;
                    base.VIN = vin17;
                    fasta2service = ServiceLocator.Current.GetService<IFasta2Service>();
                    int retries = -1;
                    if (backendServiceType == BackendServiceType.EDGEPDI)
                    {
                        retries = 1;
                    }
                    return ExecuteWebCall((EDGERestWS serviceClient) => serviceClient.HttpPost(data), url, networkCredentials, backendServiceType, preAuthenticate: true, doLogging: false, -1, retries, "SendDataToBackend")?.Response ?? HttpStatusCode.ServiceUnavailable;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
            }
            return HttpStatusCode.ServiceUnavailable;
        }
    }
}
