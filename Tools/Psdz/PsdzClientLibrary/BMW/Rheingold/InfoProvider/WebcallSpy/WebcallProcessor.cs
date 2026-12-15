using BMW.ISPI.IstaServices.Client;
using BMW.ISPI.TRIC.ISTA.Configuration.Constants;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.CoreFramework.DatabaseProvider.Dealer;
using BMW.Rheingold.CoreFramework.IndustrialCustomer.Manager;
using BMW.Rheingold.CoreFramework.Metrics;
using BMW.Rheingold.CoreFramework.Utility;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.CompilerServices;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.ProgrammingApi;
using BMW.Rheingold.InfoProvider.Utility;

#pragma warning disable CA2200
namespace BMW.Rheingold.InfoProvider.WebcallSpy
{
    public class WebcallProcessor<TProcessor>
    {
        protected readonly IBackendCallsWatchDog _watchDog;

        private readonly int defaultRetries;

        public IFasta2Service fasta2service;

        public string RefVersion { get; set; }

        public string VIN { get; set; }

        public WebcallProcessor(IBackendCallsWatchDog watchDog, int defaultRetries = 0)
        {
            _watchDog = watchDog;
            this.defaultRetries = defaultRetries;
        }

        public WebCallResponse<TResult> ExecuteWebCall<TService, TResult>(Expression<Func<TService, TResult>> webcallFunc, string url, NetworkCredential networkCredentials, BackendServiceType serviceType, bool preAuthenticate = true, bool doLogging = false, int timeout = -1, int retries = -1, [CallerMemberName] string callerMemberName = null) where TService : class, IWebcallSpy, new()
        {
            if (timeout == -1)
            {
                timeout = InfoProvider.GetDefaultTimeout(serviceType);
            }
            return ExecuteWebCall(webcallFunc, url, networkCredentials, timeout, serviceType, preAuthenticate, doLogging, retries, callerMemberName);
        }

        public WebCallResponse<TResult> ExecuteWebCall<TService, TResult>(Expression<Func<TService, TResult>> webcallFunc, string url, NetworkCredential networkCredentials, int timeout, BackendServiceType serviceType, bool preAuthenticate = true, bool doLogging = false, int retries = -1, [CallerMemberName] string callerMemberName = null) where TService : class, IWebcallSpy, new()
        {
            string currentMethod = typeof(TProcessor).Name + "." + callerMemberName + "()";
            WebCallResponse<TResult> webCallResponse = null;
            bool flag = false;
            flag = InfoProvider.ShouldUseTricCloud(serviceType);
            string empty = string.Empty;
            fasta2service = ServiceLocator.Current.GetService<IFasta2Service>();
            try
            {
                webCallResponse = ExecuteFunc(webcallFunc, url, networkCredentials, timeout, serviceType, preAuthenticate, doLogging, retries, callerMemberName, currentMethod);
                if (ConfigSettings.IsOssModeActive || !flag)
                {
                    return webCallResponse;
                }
                if (IsRequestSuccessful(webCallResponse, serviceType))
                {
                    fasta2service.AddServiceCode(ServiceCodes.TRC01_TricCloudOk_nu_LF, $"TRC: HTTP Response:{webCallResponse.HttpStatus}; RequestedUrl:{url} ", LayoutGroup.D);
                    return webCallResponse;
                }
                empty = "TRC: HTTP Response:" + (webCallResponse.HttpStatus?.ToString() ?? "null") + "; RequestedUrl:" + url;
            }
            catch (WebException ex)
            {
                if (ConfigSettings.IsOssModeActive || !flag)
                {
                    throw ex;
                }
                empty = $"TRC: HTTP Response:{ex.Status}; RequestedUrl:{url}";
            }
            catch (Exception ex2)
            {
                if (ConfigSettings.IsOssModeActive || !flag)
                {
                    throw ex2;
                }
                empty = "TRC: HTTP Response:" + ex2.GetType().Name + "; RequestedUrl:" + url;
            }
            if (InfoProvider.BackendsExcludedFromTRZFallback.Contains(serviceType) || ProgrammingApiWorker.IsProxyEnabled)
            {
                Log.Info(Log.CurrentMethod(), "No fallback to TRZ executed");
                return webCallResponse;
            }
            Log.Error(Log.CurrentMethod(), "Failed to get successful response from TRC. Performing fallback to TRZ.");
            string fallbackUrl = GetFallbackUrl(serviceType, url);
            try
            {
                webCallResponse = ExecuteFunc(webcallFunc, fallbackUrl, networkCredentials, timeout, serviceType, preAuthenticate, doLogging, retries, callerMemberName, currentMethod);
                if (fasta2service == null)
                {
                    Log.Info(Log.CurrentMethod(), "Fallback to TRZ executed. fasta2service is null, therefore no servicecode will be written");
                    return webCallResponse;
                }
                if (IsRequestSuccessful(webCallResponse, serviceType))
                {
                    fasta2service.AddServiceCode(ServiceCodes.TRC02_TricCloudNok_TricZentralOk_nu_LF, $"{empty + Environment.NewLine} TRZ: HTTP Response:{webCallResponse.HttpStatus}; RequestedUrl: :{fallbackUrl}", LayoutGroup.D);
                    return webCallResponse;
                }
                fasta2service.AddServiceCode(ServiceCodes.TRC03_TricCloudNok_TricZentralNok_nu_LF, empty + Environment.NewLine + " TRZ: HTTP Response:" + (webCallResponse.HttpStatus?.ToString() ?? "null") + "; RequestedUrl: :" + fallbackUrl, LayoutGroup.D);
                return webCallResponse;
            }
            catch (WebException ex3)
            {
                if (fasta2service != null)
                {
                    fasta2service.AddServiceCode(ServiceCodes.TRC03_TricCloudNok_TricZentralNok_nu_LF, $"{empty + Environment.NewLine} TRZ: HTTP Response:{ex3.Status}; RequestedUrl: :{fallbackUrl}", LayoutGroup.D);
                }
                throw ex3;
            }
            catch (Exception ex4)
            {
                if (fasta2service != null)
                {
                    fasta2service.AddServiceCode(ServiceCodes.TRC03_TricCloudNok_TricZentralNok_nu_LF, empty + Environment.NewLine + " TRZ: HTTP Response:" + ex4.GetType().Name + "; RequestedUrl: :" + fallbackUrl, LayoutGroup.D);
                }
                throw ex4;
            }
        }

        private bool IsRequestSuccessful(WebCallResponse response, BackendServiceType serviceType)
        {
            if (serviceType == BackendServiceType.VPS)
            {
                if (response == null)
                {
                    return false;
                }
                string text = (response as WebCallResponse<string>)?.Response;
                if (string.IsNullOrEmpty(text) || text.ToLower().Contains("error"))
                {
                    return false;
                }
            }
            if (response != null && response.IsSuccessful)
            {
                return response.HttpStatus.HasValue;
            }
            return false;
        }

        private string GetFallbackUrlForAutoSecBackends(BackendServiceType serviceType)
        {
            try
            {
                IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient();
                try
                {
                    if (istaIcsServiceClient.IsAvailable())
                    {
                        switch (serviceType)
                        {
                            case BackendServiceType.SecureCoding:
                                return istaIcsServiceClient.GetSecureCodingUrl(ignoreGenericFeatureSwitch: true);
                            case BackendServiceType.EcuValidation:
                                return istaIcsServiceClient.GetEcuValidationUrl(ignoreGenericFeatureSwitch: true);
                            case BackendServiceType.SfaTokenDirect:
                            case BackendServiceType.SfaTokenDirectForVehicle:
                            case BackendServiceType.SfaNewestPackageForVehicle:
                            case BackendServiceType.SfaTokenRequest:
                            case BackendServiceType.SfaNewFeatureForVehicle:
                                return istaIcsServiceClient.GetSecureFeatureActivationUrl(ignoreGenericFeatureSwitch: true);
                            default:
                                Log.Warning(Log.CurrentMethod(), $"The url could not be retrieved for {serviceType}");
                                return string.Empty;
                        }
                    }
                    return string.Empty;
                }
                finally
                {
                    ((IDisposable)istaIcsServiceClient)?.Dispose();
                }
            }
            catch (Exception arg)
            {
                Log.Error(Log.CurrentMethod(), $"An error occurred when trying to get ICS backend url for {serviceType}. Exception: {arg}");
                return string.Empty;
            }
        }

        private WebCallResponse<TResult> ExecuteFunc<TService, TResult>(Expression<Func<TService, TResult>> webcallFunc, string url, NetworkCredential networkCredentials, int timeout, BackendServiceType serviceType, bool preAuthenticate, bool doLogging, int retries, string callerMemberName, string currentMethod) where TService : class, IWebcallSpy, new()
        {
            try
            {
                TimeMetricsUtility.Instance.BackendCallStart(serviceType);
                return WrapAndExecuteGenericWebCallWithRetries(() => ((TService, string))InitClient<TService>(webcallFunc, url, networkCredentials, timeout, preAuthenticate, currentMethod), WebcallFunction, serviceType, doLogging, retries, callerMemberName);
            }
            finally
            {
                TimeMetricsUtility.Instance.BackendCallEnd(serviceType);
            }
            WebCallResponse<TResult> WebcallFunction(TService client)
            {
                new WebCallResponse<TResult>();
                TResult response = webcallFunc.Compile()(client);
                return new WebCallResponse<TResult>
                {
                    Response = response,
                    HttpStatus = client.StatusCode
                };
            }
        }

        private TResult WrapAndExecuteGenericWebCallWithRetries<TService, TResult>(Expression<Func<(TService, string)>> webClientInitializer, Func<TService, TResult> webCallFunction, BackendServiceType serviceType, bool doLogging, int retries, [CallerMemberName] string callerMemberName = null) where TService : class, IWebcallSpy, new() where TResult : WebCallResponse, new()
        {
            if (retries == -1)
            {
                retries = defaultRetries;
            }
            TService val = null;
            TResult val2 = new TResult();
            string text = typeof(TProcessor).Name + "." + callerMemberName + "()";
            string text2 = string.Empty;
            while (true)
            {
                try
                {
                    Log.Info(text, $"Calling Backend Service of type {serviceType} ...");
                    (TService, string) tuple = webClientInitializer.Compile()();
                    val = tuple.Item1;
                    text2 = tuple.Item2;
                    val2 = webCallFunction(val);
                    Log.Info(text, "Returned status code: " + (val2.HttpStatus?.ToString() ?? "null"));
                    //[-] BackendStatusRequestManager.AddBackendStatusRequest(serviceType, val2.HttpStatus.ToString());
                    AddWatchDogCounter(serviceType, val2.HttpStatus);
                    if (val2.IsSuccessful)
                    {
                        Log.Info(text, "Call successful");
                        return val2;
                    }
                    AddServiceCodeInCaseOfPDIrequestError(serviceType, val2.HttpStatus);
                    if (retries <= 0)
                    {
                        Log.Error(text, $"Still can't get a successful status code, but we're out of retries. Returning the result of the last attempt. Status code: {val2.HttpStatus}");
                        return val2;
                    }
                    Log.Error(text, $"No exception was raised, but the status code wasn't successful either so we'll give it another shot. Status code: {val2.HttpStatus}");
                }
                catch (WebException ex)
                {
                    LogException(ex, val, text, serviceType, val2);
                    string name = ex.GetType().Name;
                    AddServiceCodeInCaseOfPDIrequestError(serviceType, val2.HttpStatus, name);
                    if (ex.Status == WebExceptionStatus.Timeout)
                    {
                        val2.HttpStatus = HttpStatusCode.RequestTimeout;
                        AddWatchDogCounter(serviceType, val2.HttpStatus);
                    }
                    AddWatchDogCounter(serviceType, val2.HttpStatus, ex);
                    if (retries <= 0)
                    {
                        throw ex;
                    }
                }
                catch (Exception ex2)
                {
                    string name2 = ex2.GetType().Name;
                    AddServiceCodeInCaseOfPDIrequestError(serviceType, val2.HttpStatus, name2);
                    AddWatchDogCounter(serviceType, val2.HttpStatus, ex2);
                    doLogging = true;
                    LogException(ex2, val, text, serviceType, val2);
                    if (retries <= 0)
                    {
                        throw ex2;
                    }
                }
                finally
                {
                    if (doLogging)
                    {
                        DoLogs(text, val);
                    }
                    Log.Info(text, "Web call finished: " + text2);
                }
                Log.Warning(text, $"Web call failed, so trying again after {1000}ms. Retries left: {retries}");
                retries--;
                SleepUtility.ThreadSleep(1000, "WebcallProcessor.WrapAndExecuteGenericWebCallWithRetries - waiting for backend call retry");
            }
        }

        private string GetFallbackUrl(BackendServiceType serviceType, string url)
        {
            BackendServiceType[] source = new BackendServiceType[7]
            {
            BackendServiceType.EcuValidation,
            BackendServiceType.SfaNewestPackageForVehicle,
            BackendServiceType.SfaTokenRequest,
            BackendServiceType.SecureCoding,
            BackendServiceType.SfaTokenDirect,
            BackendServiceType.SfaNewFeatureForVehicle,
            BackendServiceType.SfaTokenDirectForVehicle
            };
            string text = InfoProvider.GetServerUrlForHO(serviceType, forceUseTRZ: true).TrimEnd('/');
            string fallbackUrlForAutoSecBackends = GetFallbackUrlForAutoSecBackends(serviceType);
            string hostUrl = ((source.Contains(serviceType) && !string.IsNullOrEmpty(fallbackUrlForAutoSecBackends)) ? fallbackUrlForAutoSecBackends : text);
            string serverUrlForHO = InfoProvider.GetServerUrlForHO(serviceType, forceUseTRZ: false);
            string text2 = BuildTrzFallbackUrl(url, hostUrl, serverUrlForHO);
            if (serviceType == BackendServiceType.EcuValidation)
            {
                text2 = text2.Replace("/pki/", "/");
            }
            return text2;
        }

        private static string BuildTrzFallbackUrl(string originalUrl, string hostUrl, string trcBaseUrl)
        {
            if (!Uri.TryCreate(originalUrl, UriKind.Absolute, out var result) || !Uri.TryCreate(hostUrl, UriKind.Absolute, out var result2))
            {
                Log.Warning(Log.CurrentMethod(), "Failed to build fallback url from " + originalUrl);
                return string.Empty;
            }
            string text = result.PathAndQuery.Trim('/');
            if (Uri.TryCreate(trcBaseUrl, UriKind.Absolute, out var result3))
            {
                string text2 = result3.AbsolutePath.Trim('/');
                if (!string.IsNullOrEmpty(text2) && text.StartsWith(text2 + "/", StringComparison.OrdinalIgnoreCase))
                {
                    text = text.Substring(text2.Length).TrimStart('/');
                }
            }
            return result2.GetLeftPart(UriPartial.Path).TrimEnd('/') + "/" + text;
        }

        private void AddServiceCodeInCaseOfPDIrequestError(BackendServiceType serviceType, HttpStatusCode? httpStatus, string errorMsg = null)
        {
            //[-] _ = Dealer.DealerInstance.DealerData.DistributionPartnerNumber;
            //[-] _ = Dealer.DealerInstance.DealerData.OutletNumber;
            string text = httpStatus?.ToString() ?? "null";
            if (errorMsg != null)
            {
                text = errorMsg;
            }
            if ((serviceType == BackendServiceType.EDGEPDI || serviceType == BackendServiceType.EDGEBattery || serviceType == BackendServiceType.EDGESpeedlink || serviceType == BackendServiceType.EDGEObfcm) && fasta2service != null && !IndustrialCustomerManager.Instance.IsIndustrialCustomerBrand("TOYOTA"))
            {
                fasta2service.AddServiceCode("SUC02_IstaEdgeBackendError_nu_LF", "Error message: " + text, LayoutGroup.D);
            }
        }

        private void DoLogs<TService>(string currentMethod, TService client) where TService : class, IWebcallSpy, new()
        {
            Log.Info(currentMethod, "Web Request:\n" + (string.IsNullOrWhiteSpace(client?.Request) ? "no content" : client.Request));
            Log.Info(currentMethod, "Web Response:\n" + (string.IsNullOrWhiteSpace(client?.Response) ? "no content" : client.Response));
        }

        private (TService service, string webMethod) InitClient<TService>(LambdaExpression webcallFunc, string url, NetworkCredential networkCredentials, int timeout, bool preAuthenticate, string currentMethod) where TService : class, IWebcallSpy, new()
        {
            string webMethodName = GetWebMethodName<TService>(webcallFunc);
            Log.Info(currentMethod, "Start web call: " + webMethodName);
            return (service: ClientSpyFactory.CreateClient<TService>(url, networkCredentials, timeout, preAuthenticate), webMethod: webMethodName);
        }

        private void AddWatchDogCounter(BackendServiceType serviceType, HttpStatusCode? statusCode, Exception ex = null)
        {
            if (_watchDog != null && serviceType != BackendServiceType.ExecutionBreak && serviceType != BackendServiceType.ValidityPatches && serviceType != BackendServiceType.PatchServicePrograms)
            {
                _watchDog.AddBackendCall(serviceType, statusCode, RefVersion, ex);
            }
        }

        private void LogException<TService>(Exception exception, TService client, string currentMethod, BackendServiceType serviceType, WebCallResponse webCallResponse) where TService : IWebcallSpy
        {
            webCallResponse.Error = exception.Messages();
            if (exception is WebException ex)
            {
                if (ex.Response is HttpWebResponse httpWebResponse)
                {
                    webCallResponse.HttpStatus = httpWebResponse.StatusCode;
                    BackendStatusRequestManager.AddBackendStatusRequest(serviceType, httpWebResponse.StatusCode.ToString());
                    AddWatchDogCounter(serviceType, httpWebResponse.StatusCode);
                    Log.Warning(currentMethod, $"HttpWebResponse Status:\nStatus Code: {(int)httpWebResponse.StatusCode} - {httpWebResponse.StatusCode}\nStatus Description: {httpWebResponse.StatusDescription}\nException: {webCallResponse.Error}");
                }
                else
                {
                    BackendStatusRequestManager.AddBackendStatusRequest(serviceType, ex.Status.ToString());
                    AddWatchDogCounter(serviceType, webCallResponse.HttpStatus);
                    Log.Warning(currentMethod, $"WebException:\nWebStatus: {ex.Status}\nMessage: {webCallResponse.Error}\nException: {webCallResponse.Error}");
                }
            }
            else
            {
                Log.WarningException(currentMethod, exception);
            }
            WebCallUtility.CheckForInternetConnection();
        }

        private static string GetWebMethodName<TService>(LambdaExpression webcallFunc)
        {
            string result = string.Empty;
            if (webcallFunc.Body is MethodCallExpression methodCallExpression)
            {
                result = ((methodCallExpression.Method != null) ? (typeof(TService).Name + "." + methodCallExpression.Method.Name) : "Unknown");
            }
            return result;
        }
    }
}
