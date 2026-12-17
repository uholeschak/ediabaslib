using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using Newtonsoft.Json.Linq;
using System;
using System.Net;
using BMW.Rheingold.CoreFramework.Net;
using BMW.Rheingold.InfoProvider.CeSIM.Services;

namespace BMW.Rheingold.InfoProvider
{
    public class CeSIMProcessorImpl : WebcallProcessor<CeSIMProcessorImpl>
    {
        public CeSIMProcessorImpl(IBackendCallsWatchDog watchDog)
            : base(watchDog, 2)
        {
        }

        public IBoolResultObject SendCeSIMDataToBackend(string vin17, string eid, string imei, string euicc = null)
        {
            JObject cesimData = JObject.FromObject(new
            {
                eid = eid,
                imei = imei,
                euicc = (euicc ?? string.Empty)
            });
            IBoolResultObject boolResultObject = null;
            string text = null;
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.CeSIM, out var networkCredentials, out var urls);
                if (urls != null)
                {
                    Log.Info(Log.CurrentMethod(), "Number of URLs found:  {0}", urls.Length);
                    string[] array = urls;
                    foreach (string url in array)
                    {
                        boolResultObject = SendCeSIMDataToBackend(url, networkCredentials, vin17, cesimData);
                        if (boolResultObject.Result)
                        {
                            return boolResultObject;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                text = ex.ToString();
                Log.WarningException(Log.CurrentMethod(), ex);
            }
            if (boolResultObject == null)
            {
                boolResultObject = new BoolResultObject
                {
                    Result = false,
                    ErrorCode = "AST-000001",
                    ErrorMessage = (text ?? "No url for CeSIMService is defined"),
                    Time = DateTime.Now
                };
            }
            return boolResultObject;
        }

        private IBoolResultObject SendCeSIMDataToBackend(string url, NetworkCredential networkCredentials, string vin17, JObject cesimData)
        {
            DateTime now = DateTime.Now;
            try
            {
                if (vin17.Length != 17)
                {
                    string text = "The vin17 '" + vin17 + "' is not valid.";
                    Log.Warning(Log.CurrentMethod(), text);
                    return new BoolResultObject
                    {
                        Result = false,
                        ErrorCode = "AST-000002",
                        ErrorMessage = text
                    };
                }
                url = url + "/" + vin17;
                using (new ClientBaseCertificateValidator(url, enabledCustomCheck: false))
                {
                    HttpWebResponse response = ExecuteWebCall((CESIMService serviceClient) => serviceClient.SendCeSIMData(cesimData.ToString()), url, networkCredentials, BackendServiceType.CeSIM, preAuthenticate: true, doLogging: false, -1, -1, "SendCeSIMDataToBackend").Response;
                    bool flag = false;
                    string text2 = "";
                    string text3 = "";
                    switch (response.StatusCode)
                    {
                        case HttpStatusCode.OK:
                            flag = true;
                            break;
                        case HttpStatusCode.Forbidden:
                            text2 = "AST-000003";
                            text3 = $"The server refuses to fulfill the request. Status:{response.StatusCode}, desc.:{response.StatusDescription}";
                            break;
                        case HttpStatusCode.Unauthorized:
                            text2 = "AST-000004";
                            text3 = $"Valid authentication needed. Status:{response.StatusCode}, desc.:{response.StatusDescription}";
                            break;
                        case HttpStatusCode.BadRequest:
                            text2 = "AST-000005";
                            text3 = $"The CeSIMData is not valid or the vin is not valid. Status:{response.StatusCode}, desc.:{response.StatusDescription}";
                            break;
                        case HttpStatusCode.NotFound:
                            text2 = "AST-000006";
                            text3 = $"The url '{url}' is not valid or the Service is not avialable at the moment. Status:{response.StatusCode}, desc.:{response.StatusDescription}";
                            break;
                        default:
                            text2 = "AST-000010";
                            text3 = $"Unhandled error Status: {response.StatusCode}, desc.:{response.StatusDescription}";
                            break;
                    }
                    if (flag)
                    {
                        Log.Info(Log.CurrentMethod(), "Sending CeSIM data for vehicle '" + vin17 + "' to backend was succesful.");
                    }
                    else
                    {
                        Log.Warning(Log.CurrentMethod(), "CeSIM data sending error for vehicle '" + vin17 + "', http code: '" + text2 + "', error: '" + text3 + "'");
                    }
                    return new BoolResultObject
                    {
                        Result = flag,
                        ErrorCode = text2,
                        ErrorMessage = text3,
                        Time = now
                    };
                }
            }
            catch (Exception ex)
            {
                Log.WarningException(Log.CurrentMethod(), ex);
                return new BoolResultObject
                {
                    Result = false,
                    ErrorCode = "AST-00001",
                    ErrorMessage = "Unhandled exception:" + ex.GetBaseException().Message,
                    Time = now
                };
            }
        }
    }
}
