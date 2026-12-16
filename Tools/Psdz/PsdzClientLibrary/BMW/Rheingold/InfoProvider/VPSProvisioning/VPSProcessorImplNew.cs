using System;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using System.Net;
using BMW.Rheingold.InfoProvider.VPSProvisioning.Services;

namespace BMW.Rheingold.InfoProvider.VPSProvisioning
{
    internal class VPSProcessorImplNew : WebcallProcessor<VPSProcessorImplNew>, IVPSProcessorImplNew
    {
        protected string[] urls;

        protected NetworkCredential networkCredentials;

        public VPSProcessorImplNew(IBackendCallsWatchDog watchDog)
            : base(watchDog, 0)
        {
            InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.VPSProvisioning, out networkCredentials, out urls);
        }

        public WebCallResponse<IBoolResultObject<string>> RequestAPIGet(string sessionID, string vin)
        {
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.VPSProvisioning, out var networkCredential, out var array);
                if (array != null)
                {
                    string[] array2 = array;
                    int num = 0;
                    if (num < array2.Length)
                    {
                        string url = array2[num] + "/" + sessionID;
                        return ExecuteWebCall((VPSProvisioningWS serviceClient) => serviceClient.HttpGetRequest(vin), url, networkCredential, BackendServiceType.VPSProvisioning, preAuthenticate: true, doLogging: false, -1, -1, "RequestAPIGet");
                    }
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public WebCallResponse<IBoolResultObject<string>> RequestAPIPost(string vehicleData, string vin)
        {
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.VPSProvisioning, out var networkCredential, out var array);
                if (array != null)
                {
                    string[] array2 = array;
                    int num = 0;
                    if (num < array2.Length)
                    {
                        string url = array2[num];
                        return ExecuteWebCall((VPSProvisioningWS serviceClient) => serviceClient.HttpPostRequest(vehicleData, vin), url, networkCredential, BackendServiceType.VPSProvisioning, preAuthenticate: true, doLogging: false, -1, -1, "RequestAPIPost");
                    }
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public WebCallResponse<IBoolResultObject> RequestAPIPut(string vehicleFeedbackType, string vehicleData, string vin, string sessionId)
        {
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.VPSProvisioning, out var networkCredential, out var array);
                if (array != null)
                {
                    string[] array2 = array;
                    int num = 0;
                    if (num < array2.Length)
                    {
                        string url = array2[num] + "/" + sessionId;
                        return ExecuteWebCall((VPSProvisioningWS serviceClient) => serviceClient.HttpPutRequest(vehicleFeedbackType, vehicleData, vin), url, networkCredential, BackendServiceType.VPSProvisioning, preAuthenticate: true, doLogging: false, -1, -1, "RequestAPIPut");
                    }
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
