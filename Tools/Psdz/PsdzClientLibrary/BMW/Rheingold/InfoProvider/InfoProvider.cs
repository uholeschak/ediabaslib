using BMW.ISPI.IstaServices.Client;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.DatabaseProvider.Dealer;
using BMW.Rheingold.CoreFramework.IndustrialCustomer.Manager;
using BMW.Rheingold.CoreFramework.InteropHelper;
using BMW.Rheingold.CoreFramework.SessionController;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Services.Protocols;
using BMW.ISPI.IstaServices.Contract.AIR;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.IndustrialCustomer.Interfaces.Toyota;
using BMW.Rheingold.CoreFramework.OSS;
using BMW.Rheingold.CoreFramework.Utility;
using BMW.Rheingold.InfoProvider.BackendService;
using BMW.Rheingold.InfoProvider.ProgrammingApi;
using BMW.Rheingold.InfoProvider.SVMD;
using BMW.Rheingold.InfoProvider.WebcallSpy;

namespace BMW.Rheingold.InfoProvider;
[DesignerCategory("")]
public class InfoProvider : HttpWebClientProtocol, IWebcallSpy
{
    private static string LogTRCHeadersMethodName;
    private static Lazy<bool> _validLicense;
    private static Lazy<int> defaultTimeout;
    private static int debuglevel;
    private static string tricCloudUrl;
    private static int chineseMarketTimeout;
    private static string defaultUrl;
    private static bool expect100Continue;
    private static object credLock;
    private static List<BackendServiceType> conWoyBackends;
    public static readonly List<BackendServiceType> BackendsExcludedFromTRZFallback;
    public string Request { get; protected set; }
    public string Response { get; protected set; }
    public HttpStatusCode? StatusCode { get; protected set; }
    public bool HandleExceptions { get; }
    public static int DefaultTimeout => defaultTimeout.Value;

    public static string DefaultUrl
    {
        get
        {
            return defaultUrl;
        }

        set
        {
            defaultUrl = value;
        }
    }

    public static int DebugLevel
    {
        get
        {
            return debuglevel;
        }

        set
        {
            if (debuglevel != value)
            {
                debuglevel = value;
            }
        }
    }

    public static string Vin17 { get; set; }
    public static string MacAddress { get; set; }
    public static string EReihe { get; set; }
    internal static bool validLicense => _validLicense.Value;
    internal static bool Expect100Continue => expect100Continue;
    public static string IstaCaseId { get; set; }

    static InfoProvider()
    {
        LogTRCHeadersMethodName = "InfoProvider.LogTRCHeaders()";
        _validLicense = new Lazy<bool>(VerifyICSLicense);
        defaultTimeout = new Lazy<int>(SetDefaultTimeoutRegardingOutletCountry);
        chineseMarketTimeout = 20000;
        expect100Continue = true;
        credLock = new object ();
        conWoyBackends = new List<BackendServiceType>
        {
            BackendServiceType.ConWoyCharacteristicsByTypeKey,
            BackendServiceType.ConWoyLocalizedSA,
            BackendServiceType.ConWoyServiceProgramByIdentifier,
            BackendServiceType.ConWoySwiRegisterByParentId,
            BackendServiceType.ConWoyVinRangesByBand,
            BackendServiceType.ConWoyVinRangesByProductionDate,
            BackendServiceType.ConWoyVinRangesByVin17_4_7
        };
        BackendsExcludedFromTRZFallback = new List<BackendServiceType>
        {
            BackendServiceType.ConWoyCharacteristicsByTypeKey,
            BackendServiceType.ConWoyLocalizedSA,
            BackendServiceType.ConWoyServiceProgramByIdentifier,
            BackendServiceType.ConWoySwiRegisterByParentId,
            BackendServiceType.ConWoyVinRangesByBand,
            BackendServiceType.ConWoyVinRangesByProductionDate,
            BackendServiceType.ConWoyVinRangesByVin17_4_7,
            BackendServiceType.TCMv2
        };
        Log.Info("InfoProvider.InfoProvider()", "ctor called.");
        debuglevel = ConfigSettings.getConfigint("DebugLevel", 0);
        debuglevel = ConfigSettings.getConfigint("BMW.Rheingold.InfoProvider.DebugLevel", debuglevel);
        VerifyAssemblyHelper.VerifyStrongName(typeof(SVMDProcessorImpl), force: true);
    }

    private static bool VerifyICSLicense()
    {
        try
        {
            //[-] BMW.Rheingold.CoreFramework.LicenseManager.VerifyLicense();
            Log.Info(string.Empty, "ISTA Activation succeeded");
            return true;
        }
        catch
        {
            Log.Warning(string.Empty, "ISTA Activation failed");
            return false;
        }
    }

    public static void GetNetworkCredentialsAndUrls(BackendServiceType serviceType, out NetworkCredential networkCredentials, out string[] urls)
    {
        lock (credLock)
        {
            if (IndustrialCustomerManager.Instance.IsIndustrialCustomerBrand("TOYOTA"))
            {
                (IndustrialCustomerManager.Instance.Worker as IToyotaWorker).GetNetworkCredentialsAndUrls(serviceType.ToString(), out networkCredentials, out urls);
                return;
            }

            if (ProgrammingApiWorker.IsProxyEnabled && ProgrammingApiWorker.Instance.IsConfiguredFor(serviceType))
            {
                ProgrammingApiWorker.Instance.GetNetworkCredentialsAndUrls(serviceType, out networkCredentials, out urls);
                return;
            }

            networkCredentials = null;
            List<string> list = new List<string>();
            try
            {
                string text = null;
                string text2 = null;
                if (ConfigSettings.IsOssModeActive)
                {
                    IIstaPortalParameters portalParameters = OSSPortal.PortalParameters;
                    if (portalParameters != null)
                    {
                        IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient();
                        networkCredentials = new NetworkCredential(ConfigSettings.getConfigString("BMW.Rheingold.WebService.NetworkCredential.Username", "istanext"), ConfigSettings.getConfigString("BMW.Rheingold.WebService.NetworkCredential.Password", "ZkvDkROqrRi36N0JhHYDbkPWuSmlUhgj"));
                        if (!CanIstaAosConsumeLbps(istaIcsServiceClient))
                        {
                            text2 = (ConfigSettings.IsAprilDeploymentModeCloud ? portalParameters.TricCentralServerCloud : portalParameters.TricCentralServer);
                        }
                        else
                        {
                            string text3 = null;
                            string text4 = null;
                            if (istaIcsServiceClient.IsAvailable())
                            {
                                text3 = istaIcsServiceClient.GetTricCentralUrlForAOS();
                                text4 = istaIcsServiceClient.GetTricCloudUrlForAOS();
                            }

                            text2 = (ConfigSettings.IsAprilDeploymentModeCloud ? text3 : text4);
                        }

                        if (serviceType == BackendServiceType.AosSec4Diag)
                        {
                            if (!CanIstaAosConsumeLbps(istaIcsServiceClient))
                            {
                                text2 = OSSPortal.PortalParameters.Sec4Diag;
                            }
                            else if (istaIcsServiceClient.IsAvailable())
                            {
                                text2 = istaIcsServiceClient.GetService29UrlForAOS();
                            }
                        }

                        if (serviceType == BackendServiceType.AosDocumentXmlData || serviceType == BackendServiceType.AosDocumentStreamData)
                        {
                            if (!CanIstaAosConsumeLbps(istaIcsServiceClient))
                            {
                                text2 = OSSPortal.PortalParameters.SERMIUrl;
                            }
                            else if (istaIcsServiceClient.IsAvailable())
                            {
                                text2 = istaIcsServiceClient.GetSermiUrlForAOS();
                            }
                        }

                        if (serviceType == BackendServiceType.PortalIntegrationGetVersions && ConfigSettings.IsAprilDeploymentModeCloud)
                        {
                            text2 = OSSPortal.PortalParameters.AprilUrlCloud;
                        }

                        IBackendServiceUrlFactory service;
                        if (serviceType == BackendServiceType.EDGESpeedlink)
                        {
                            if (!CanIstaAosConsumeLbps(istaIcsServiceClient))
                            {
                                list.Add(OSSPortal.PortalParameters.ISTAEdgeUrl);
                            }
                            else if (istaIcsServiceClient.IsAvailable())
                            {
                                string tricIstaEdgeUrlForAOS = istaIcsServiceClient.GetTricIstaEdgeUrlForAOS();
                                list.Add(tricIstaEdgeUrlForAOS);
                            }
                        }
                        else if (!string.IsNullOrEmpty(text2) && ServiceLocator.Current.TryGetService<IBackendServiceUrlFactory>(out service))
                        {
                            text = service.Create(serviceType, text2);
                        }
                    }
                }
                else
                {
                    networkCredentials = TRICZentralUtility.NetworkCredentials;
                    text2 = GetServerUrlForHO(serviceType, forceUseTRZ: false);
                    if (!string.IsNullOrEmpty(text2) && ServiceLocator.Current.TryGetService<IBackendServiceUrlFactory>(out var service2))
                    {
                        text = service2.Create(serviceType, text2);
                    }
                }

                if (!string.IsNullOrEmpty(text))
                {
                    list.Add(text);
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("InfoProvider.GetNetworkCredentialsAndUrls()", exception);
                throw;
            }

            if (networkCredentials == null || string.IsNullOrEmpty(networkCredentials.UserName) || string.IsNullOrEmpty(networkCredentials.Password))
            {
                throw new Exception("Failed to retrieve the Credentials");
            }

            urls = list.ToArray();
        }
    }

    protected static void LogTRCHeaders(HttpWebResponse response)
    {
        if (response == null || response.Headers == null)
        {
            return;
        }

        foreach (string item in response.Headers.AllKeys.Where((string k) => k.StartsWith("x-trc-tracing", StringComparison.InvariantCultureIgnoreCase)))
        {
            Log.Info(LogTRCHeadersMethodName, item + ":" + response.Headers[item]);
        }
    }

    internal static string GetServerUrlForHO(BackendServiceType serviceType, bool forceUseTRZ)
    {
        string result = TRICZentralUtility.ServerAddressServices;
        if (serviceType == BackendServiceType.EDGEObfcm || serviceType == BackendServiceType.EDGESpeedlink || serviceType == BackendServiceType.SmartMaintenance || serviceType == BackendServiceType.SmartMaintenanceNew || serviceType == BackendServiceType.AIR || serviceType == BackendServiceType.EDGEBattery || serviceType == BackendServiceType.EDGEPDI)
        {
            result = EdgeOrSmartMaitenanceUrl(serviceType);
        }

        if (serviceType == BackendServiceType.Sec4Diag || serviceType == BackendServiceType.Sec4DiagCertReqProfil)
        {
            result = Sec4DiagUrl();
        }

        if (!forceUseTRZ && ShouldUseTricCloud(serviceType))
        {
            if (string.IsNullOrEmpty(tricCloudUrl))
            {
                IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient();
                if (istaIcsServiceClient.IsAvailable())
                {
                    tricCloudUrl = ChangePortToMtlsIfRequired(serviceType, istaIcsServiceClient);
                }
            }

            if (!string.IsNullOrEmpty(tricCloudUrl))
            {
                result = tricCloudUrl;
            }
            else
            {
                Log.Error(Log.CurrentMethod(), "Usage of Tric cloud is configured but no url is set in LBP.");
            }
        }

        return result;
    }

    private static string ChangePortToMtlsIfRequired(BackendServiceType serviceType, IstaIcsServiceClient ics)
    {
        string result = ics.GetTricCloudUrl();
        if (!new BackendServiceType[7]
        {
            BackendServiceType.SfaNewestPackageForVehicle,
            BackendServiceType.SfaNewFeatureForVehicle,
            BackendServiceType.SfaTokenDirect,
            BackendServiceType.SfaTokenDirectForVehicle,
            BackendServiceType.SfaTokenRequest,
            BackendServiceType.SecureCoding,
            BackendServiceType.EcuValidation
        }.Contains(serviceType))
        {
            return result;
        }

        string tricRegionalCloudUrl = ics.GetTricRegionalCloudUrl();
        if (string.IsNullOrEmpty(tricRegionalCloudUrl))
        {
            Log.Warning(Log.CurrentMethod(), "TricRegionalCloudUrl in ICS is not set. Will continue with normal TricCloudUrl as Fallback.");
        }
        else
        {
            result = tricRegionalCloudUrl;
        }

        int? tricRegionalCloudUrlMtlsPort = ics.GetTricRegionalCloudUrlMtlsPort();
        if (!tricRegionalCloudUrlMtlsPort.HasValue || tricRegionalCloudUrlMtlsPort.Value == 0)
        {
            Log.Error(Log.CurrentMethod(), "TricRegionalCloudUrlMtlsPort in ICS is not set.");
            return result;
        }

        return new UriBuilder(result)
        {
            Port = tricRegionalCloudUrlMtlsPort.Value
        }.Uri.ToString();
    }

    internal static bool ShouldUseTricCloud(BackendServiceType serviceType)
    {
        bool flag = false;
        flag |= (serviceType == BackendServiceType.SVMDVin7Resolver || serviceType == BackendServiceType.OrderData || serviceType == BackendServiceType.VehicleBasic || serviceType == BackendServiceType.VehicleEmissionService) && ConfigSettings.GetFeatureEnabledStatus("MidaOverTricCloud").IsActive;
        flag |= (serviceType == BackendServiceType.ServiceStateLayer2 || serviceType == BackendServiceType.ServiceHistory || serviceType == BackendServiceType.ServiceHistoryRest || serviceType == BackendServiceType.VehicleTagsService || serviceType == BackendServiceType.ProtocolUploadState || serviceType == BackendServiceType.FBMUpload || serviceType == BackendServiceType.BrokerMonitor || serviceType == BackendServiceType.VehicleServiceInfo) && ConfigSettings.GetFeatureEnabledStatus("FdlGateOverTricCloud").IsActive;
        flag |= serviceType == BackendServiceType.SecureCoding && ConfigSettings.GetFeatureEnabledStatus("SCBOverTricCloud").IsActive;
        flag |= (serviceType == BackendServiceType.SfaNewestPackageForVehicle || serviceType == BackendServiceType.SfaNewFeatureForVehicle || serviceType == BackendServiceType.SfaTokenDirect || serviceType == BackendServiceType.SfaTokenDirectForVehicle || serviceType == BackendServiceType.SfaTokenRequest) && ConfigSettings.GetFeatureEnabledStatus("SFAOverTricCloud").IsActive;
        flag |= serviceType == BackendServiceType.VPS && ConfigSettings.GetFeatureEnabledStatus("VpsOverTricCloud").IsActive;
        flag |= serviceType == BackendServiceType.VPSProvisioning && ConfigSettings.GetFeatureEnabledStatus("Vps25OverTricCloud").IsActive;
        flag |= serviceType == BackendServiceType.NOP && ConfigSettings.GetFeatureEnabledStatus("NopOverTricCloud").IsActive;
        flag |= serviceType == BackendServiceType.EcuValidation && ConfigSettings.GetFeatureEnabledStatus("PkiOverTricCloud").IsActive;
        flag |= serviceType == BackendServiceType.SeamLM2DemandByCategory && ConfigSettings.GetFeatureEnabledStatus("SeamLM2OverTricCloud").IsActive;
        flag |= serviceType == BackendServiceType.TCMv2 && ConfigSettings.GetFeatureEnabledStatus("TCMOverTricCloud").IsActive;
        flag |= (serviceType == BackendServiceType.KAIGetServiceHistory || serviceType == BackendServiceType.KAISendMaintenanceEntry || serviceType == BackendServiceType.KAIServiceForecast) && ConfigSettings.GetFeatureEnabledStatus("KaiOverTricCloud").IsActive;
        BackendServiceType[] source = new BackendServiceType[5]
        {
            BackendServiceType.SCCGetFileByName,
            BackendServiceType.SCCPostFile,
            BackendServiceType.SCCDeleteFileByName,
            BackendServiceType.SCCPostVehicleSession,
            BackendServiceType.SCCGetVehicleSession
        };
        flag |= source.Contains(serviceType) && ConfigSettings.GetFeatureEnabledStatus("SccOverTricCloud").IsActive;
        flag |= serviceType == BackendServiceType.HighVoltageBatteryPass;
        flag |= (serviceType == BackendServiceType.SWTV3 || serviceType == BackendServiceType.SWT) && ConfigSettings.GetFeatureEnabledStatus("FscOverTricCloud").IsActive;
        flag |= conWoyBackends.Contains(serviceType);
        flag |= serviceType == BackendServiceType.CalibrationValue && ConfigSettings.GetFeatureEnabledStatus("IpmOverTricCloud").IsActive;
        return flag | ((serviceType == BackendServiceType.SmartMaintenance || serviceType == BackendServiceType.SmartMaintenanceNew) && ConfigSettings.GetFeatureEnabledStatus("SmartMaintenanceOverTRC").IsActive);
    }

    private static string EdgeOrSmartMaitenanceUrl(BackendServiceType backendServiceType)
    {
        string empty = string.Empty;
        IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient();
        if (istaIcsServiceClient.IsAvailable())
        {
            switch (backendServiceType)
            {
                case BackendServiceType.SmartMaintenanceNew:
                    empty = istaIcsServiceClient.GetCKFNewUrl();
                    if (string.IsNullOrEmpty(empty))
                    {
                        Log.Error(Log.CurrentMethod(), "CKF URL is empty.");
                        return string.Empty;
                    }

                    return empty;
                case BackendServiceType.SmartMaintenance:
                    empty = istaIcsServiceClient.GetCKFUrl();
                    if (string.IsNullOrEmpty(empty))
                    {
                        Log.Error(Log.CurrentMethod(), "CKF URL is empty.");
                        return string.Empty;
                    }

                    return empty;
                case BackendServiceType.AIR:
                    empty = istaIcsServiceClient.GetAirServiceUrl();
                    if (string.IsNullOrEmpty(empty))
                    {
                        Log.Error(Log.CurrentMethod(), "Air Service URL is empty.");
                        return string.Empty;
                    }

                    return empty;
                case BackendServiceType.AIRForkService:
                    empty = istaIcsServiceClient.GetAirForkServiceUrl();
                    if (string.IsNullOrEmpty(empty))
                    {
                        Log.Error(Log.CurrentMethod(), "Air Fork Service URL is empty.");
                        return string.Empty;
                    }

                    return empty;
                case BackendServiceType.EDGEObfcm:
                case BackendServiceType.EDGESpeedlink:
                case BackendServiceType.EDGEBattery:
                case BackendServiceType.EDGEPDI:
                    empty = istaIcsServiceClient.GetISTAEdgeAPIUrl();
                    if (string.IsNullOrEmpty(empty))
                    {
                        Log.Error(Log.CurrentMethod(), "ISTA Edge URL is empty.");
                        return string.Empty;
                    }

                    return empty;
                default:
                    return empty;
            }
        }

        Log.Error(Log.CurrentMethod(), "ILEAN is not available!");
        return string.Empty;
    }

    private static string Sec4DiagUrl()
    {
        string text = string.Empty;
        IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient();
        if (istaIcsServiceClient.IsAvailable())
        {
            text = istaIcsServiceClient.GetSec4DiagUrl();
            if (string.IsNullOrEmpty(text))
            {
                Log.Error(Log.CurrentMethod(), "Sec4Diag Url is empty.");
                return string.Empty;
            }
        }

        return text;
    }

    public WebRequest GetWebRequest(Uri uri, BackendServiceType backendService)
    {
        HttpWebRequest httpWebRequest = GetWebRequest(uri) as HttpWebRequest;
        if (httpWebRequest != null && validLicense)
        {
            httpWebRequest.Timeout = GetDefaultTimeout(backendService);
            if (PreAuthenticate)
            {
                SetHeaderAuthorization(backendService, httpWebRequest);
            }

            if (backendService == BackendServiceType.SecureCoding)
            {
                AddSecureCodingHeaders(httpWebRequest, uri);
            }

            SetHeaderIstaVersion(httpWebRequest);
        }

        Log.Info("InfoProvider.GetWebRequest", $"Requested from url {uri} with timeout {httpWebRequest.Timeout}");
        return httpWebRequest;
    }

    private void AddSecureCodingHeaders(HttpWebRequest request, Uri uri)
    {
        string applicationType = GetApplicationType();
        string host = uri.Host;
        string psdzVersion = VersionInformation.GetPsdzVersion();
        string assemblyVersion = BMW.Rheingold.CoreFramework.CoreFramework.AssemblyVersion;
        string machineName = Environment.MachineName;
        request.Headers.Add("X-SCB-Application", applicationType);
        request.Headers.Add("X-SCB-Url", host);
        request.Headers.Add("X-SCB-Version", assemblyVersion);
        request.Headers.Add("X-SCB-PSdZ-Version", psdzVersion);
        request.Headers.Add("X-SCB-Hostname", machineName);
    }

    private string GetApplicationType()
    {
        if (ConfigSettings.IsOssModeActive)
        {
            return "ISTA_AOS";
        }

        if (ConfigSettings.IsLightModeActive)
        {
            return "ISTA_RSA";
        }

        if (IndustrialCustomerManager.Instance.IsIndustrialCustomerBrand("TOYOTA"))
        {
            return "ISTA_TOYOTA";
        }

        return "ISTA_HO";
    }

    protected override WebRequest GetWebRequest(Uri uri)
    {
        return (HttpWebRequest)base.GetWebRequest(uri);
    }

    internal static void SetHeaderAuthorization(BackendServiceType serviceType, HttpWebRequest request)
    {
        if (ProgrammingApiWorker.IsProxyEnabled && ProgrammingApiWorker.Instance.IsConfiguredFor(serviceType))
        {
            ProgrammingApiWorker.Instance.ApplyHeaders(request);
            return;
        }

        try
        {
            GetNetworkCredentialsAndUrls(serviceType, out var networkCredentials, out var _);
            if (BMW.Rheingold.CoreFramework.CoreFramework.OSSModeActive)
            {
                VerifyLicense();
            }

            if (networkCredentials != null && validLicense)
            {
                byte[] bytes = new UTF8Encoding().GetBytes(networkCredentials.UserName + ":" + networkCredentials.Password);
                request.Headers["Authorization"] = "Basic " + Convert.ToBase64String(bytes);
                if (ServiceLocator.Current.TryGetService<IstaLoginServiceClient>(out var service))
                {
                    string text = service.GetUserTokenByOperationId()?.UserToken;
                    if (text == null)
                    {
                        ServiceLocator.Current.GetService<IFasta2Service>()?.AddServiceCode("LOG09_AccessTokenNotFound_nu_LF ", "Access token could not be retrieved.", LayoutGroup.D);
                    }

                    request.Headers["x-ista-oidc-token"] = text;
                    if (ShouldUseTricCloud(serviceType))
                    {
                        Dictionary<string, string> trcHeaders = GetTrcHeaders();
                        request.Accept = "*/*";
                        foreach (KeyValuePair<string, string> item in trcHeaders)
                        {
                            request.Headers[item.Key] = item.Value;
                        }
                    }

                    if (new BackendServiceType[5]
                    {
                        BackendServiceType.SfaTokenRequest,
                        BackendServiceType.SfaNewestPackageForVehicle,
                        BackendServiceType.SfaTokenDirect,
                        BackendServiceType.SfaNewFeatureForVehicle,
                        BackendServiceType.SfaTokenDirectForVehicle
                    }.Contains(serviceType))
                    {
                        string configString = ConfigSettings.getConfigString("BMW.Rheingold.Programming.Security.SFA.BackendEnvironment", "");
                        if (!string.IsNullOrEmpty(configString))
                        {
                            request.Headers["x-trc-backend-env"] = configString;
                        }
                    }

                    if (new BackendServiceType[2]
                    {
                        BackendServiceType.SWT,
                        BackendServiceType.SWTV3
                    }.Contains(serviceType))
                    {
                        request.Headers["x-trc-backend-env"] = "prod";
                        string configString2 = ConfigSettings.getConfigString("BMW.Rheingold.Programming.Security.FSC.BackendEnvironment", "");
                        if (!string.IsNullOrEmpty(configString2))
                        {
                            request.Headers["x-trc-backend-env"] = configString2;
                        }
                    }
                }

                if (BMW.Rheingold.CoreFramework.CoreFramework.OSSModeActive)
                {
                    request.ClientCertificates.Add(CertificateInstaller.GetOssCertificateFromStore());
                }

                return;
            }

            throw new ApplicationException("No network credentials");
        }
        catch (Exception innerException)
        {
            throw new ApplicationException("No network credentials", innerException);
        }
    }

    internal static void SetHeaderIstaVersion(HttpWebRequest request)
    {
        Dictionary<string, string> headerIstaVersion = GetHeaderIstaVersion();
        foreach (string key in headerIstaVersion.Keys)
        {
            request.Headers.Add(key, headerIstaVersion[key]);
        }
    }

    internal static int GetDefaultTimeout(BackendServiceType backendServiceType)
    {
        switch (backendServiceType)
        {
            case BackendServiceType.EDGEObfcm:
            case BackendServiceType.EDGESpeedlink:
            case BackendServiceType.EDGEBattery:
            case BackendServiceType.EDGEPDI:
                return 30000;
            case BackendServiceType.Sec4Diag:
                return 60000;
            case BackendServiceType.CalibrationValue:
                return 100000;
            default:
                return DefaultTimeout;
        }
    }

    public static void SetCustomHeaders(BackendServiceType serviceType, HttpWebRequest request, bool preAuthenticate)
    {
        if (request != null && validLicense)
        {
            if (preAuthenticate)
            {
                SetHeaderAuthorization(serviceType, request);
            }

            SetHeaderIstaVersion(request);
        }
    }

    internal static Dictionary<string, string> GetTrcHeaders()
    {
        return new Dictionary<string, string>
        {
            {
                "X-Correlation-ID",
                IstaCaseId
            }
        };
    }

    internal static Dictionary<string, string> GetHeaderIstaVersion()
    {
        Dictionary<string, string> dictionary = new Dictionary<string, string>
        {
            {
                "X-ISTA-Version",
                BMW.Rheingold.CoreFramework.CoreFramework.AssemblyVersion.ToString()
            },
            {
                "X-ISTA-CaseId",
                IstaCaseId
            },
            {
                "X-ISTA-Dealer",
                Dealer.DealerInstance.DealerData.DistributionPartnerNumber
            },
            {
                "X-ISTA-Outlet",
                Dealer.DealerInstance.DealerData.OutletNumber
            },
            {
                "X-ISTA-Country",
                Dealer.DealerInstance.DealerData.OutletCountry
            },
            {
                "X-ISTA-MacAddress",
                MacAddress
            }
        };
        if (EReihe != null)
        {
            dictionary.Add("X-ISTA-ModelRange", EReihe);
        }
        else
        {
            dictionary.Add("X-ISTA-ModelRange", "N/A");
        }

        return dictionary;
    }

    public static void AddAirServiceDefaultHeaders(HttpWebRequest httpWebRequest, string countryCode, string businessNumber)
    {
        AirCommonServiceWrapper airCommonServiceWrapper = new AirCommonServiceWrapper();
        httpWebRequest.Headers.Add("X-App-Authorization", "Basic " + airCommonServiceWrapper.GetAirCredentialsAsBase64());
        httpWebRequest.Headers.Add("Auth-Brands", "ALL");
        httpWebRequest.Headers.Add("Auth-Country", countryCode);
        httpWebRequest.Headers.Add("Auth-Buno", businessNumber);
    }

    public static void AddCKFDefaultHeaders(HttpWebRequest httpWebRequest, string businessNumber)
    {
        httpWebRequest.Headers.Add("AuthType", "Basic_Auth_WEN_for_CA");
        httpWebRequest.Headers.Add("AuthScheme", "ILEAN");
        httpWebRequest.Headers.Add("Auth-App-Id", "ISTA-NEXT");
        httpWebRequest.Headers.Add("Auth-Buno", businessNumber);
    }

    private static void VerifyLicense()
    {
        try
        {
        //[-] BMW.Rheingold.CoreFramework.LicenseManager.VerifyLicense();
        }
        catch (Exception ex)
        {
            throw new ApplicationException(ex.Message, ex.InnerException);
        }
    }

    private static int SetDefaultTimeoutRegardingOutletCountry()
    {
        string text = Dealer.DealerInstance.DealerData?.OutletCountry;
        if (!string.IsNullOrEmpty(text) && text.Equals("CN", StringComparison.InvariantCultureIgnoreCase))
        {
            return chineseMarketTimeout;
        }

        return ConfigSettings.getConfigint("BMW.Rheingold.InfoProvider.Timeout", 10000);
    }

    private static bool CanIstaAosConsumeLbps(IstaIcsServiceClient icsClient)
    {
        if (icsClient.IsAvailable())
        {
            return icsClient.GetIstaAosConsumesLbpsActivateForAOS();
        }

        return false;
    }
}