using System;
using BMW.ISPI.IstaServices.Client;
using BMW.Rheingold.CoreFramework.IndustrialCustomer.Manager;
using System.Globalization;
using System.Net;
using BMW.ISPI.IstaServices.Contract.ICS.Data;
using BMW.Rheingold.CoreFramework.IndustrialCustomer.Interfaces.Toyota;

namespace BMW.Rheingold.CoreFramework.Utility
{
    public class TRICZentralUtility
    {
        private const string ProductionUrlPart = "prod";
        public static bool IsILeanAndTricZenctralActive
        {
            get
            {
                bool result = false;
                try
                {
                    if (ConfigSettings.IsILeanActive && ConfigIAPHelper.IsTricZenctralActive())
                    {
                        result = true;
                    }
                }
                catch (Exception exception)
                {
                    Log.WarningException("TricZenctralUtility.IsILeanAndTricZenctralActive.Get()", exception);
                }

                return result;
            }
        }

        public static bool UseTricZenctralForFBM
        {
            get
            {
                bool flag = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForFBM") || ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForAllServices");
                return IsILeanAndTricZenctralActive & flag;
            }
        }

        public static bool UseTricZenctralForNOP
        {
            get
            {
                bool flag = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForNOP") || ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForAllServices");
                return IsILeanAndTricZenctralActive & flag;
            }
        }

        public static bool UseTricZenctralForVPS
        {
            get
            {
                bool flag = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForVPS") || ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForAllServices");
                return IsILeanAndTricZenctralActive & flag;
            }
        }

        public static bool UseTricZenctralForSWT
        {
            get
            {
                bool flag = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForSWT") || ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForAllServices");
                return IsILeanAndTricZenctralActive & flag;
            }
        }

        public static bool UseTricZenctralForSWTV3
        {
            get
            {
                bool flag = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForSWTV3") || ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForAllServices");
                return IsILeanAndTricZenctralActive & flag;
            }
        }

        public static bool UseTricZentralForServiceHistory
        {
            get
            {
                bool flag = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForServiceHistory") || ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForAllServices");
                return IsILeanAndTricZenctralActive & flag;
            }
        }

        public static bool UseTricZenctralForTechnicalCampaigns
        {
            get
            {
                bool flag = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForTechnicalCampaigns") || ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseTricZenctralForAllServices");
                return IsILeanAndTricZenctralActive & flag;
            }
        }

        public static string FASTABitsUploadURL => ServerAddressServicesBitsUpload + "/FASTAUpload/";

        public static string ServerAddressServices
        {
            get
            {
                string text = string.Empty;
                try
                {
                    using (IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient())
                    {
                        if (istaIcsServiceClient.IsAvailable())
                        {
                            text = istaIcsServiceClient.GetTricCentralUrl();
                            if (string.IsNullOrEmpty(text))
                            {
                                text = istaIcsServiceClient.GetEnvironmentUrl();
                                if (!string.IsNullOrEmpty(text))
                                {
                                    text = ((!ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.ReplaceInUriIlzWithTrz", defaultValue: true)) ? text.Insert(0, "https://ilz-device-") : text.Insert(0, "https://trz-device-"));
                                }

                                Log.Warning("GetTricCentralUrl", "The url from ics was empty so the old url is taken -->" + text);
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    Log.WarningException("TricZenctralUtility.ServerAddressServices.Get()", exception);
                }

                return text;
            }
        }

        public static string ServerAddressServicesBitsUpload
        {
            get
            {
                string text = string.Empty;
                try
                {
                    using (IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient())
                    {
                        if (istaIcsServiceClient.IsAvailable())
                        {
                            text = istaIcsServiceClient.GetTricBitsUploadUrl();
                            if (string.IsNullOrEmpty(text))
                            {
                                text = istaIcsServiceClient.GetEnvironmentUrl();
                                if (!string.IsNullOrEmpty(text))
                                {
                                    text = ((!ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.ReplaceInUriIlzWithTrz", defaultValue: true)) ? text.Insert(0, "https://ilz-device-") : text.Insert(0, "https://trz-device-"));
                                }

                                Log.Warning("GetTricBitsUploadUrl", "The url from ics was empty so the old url is taken -->" + text);
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    Log.WarningException("GetTricBitsUploadUrl.ServerAddressServices.Get()", exception);
                }

                return text;
            }
        }

        public static bool IsServerAddressServicesProdEnvironment
        {
            get
            {
                if (IndustrialCustomerManager.Instance.IsIndustrialCustomerBrand("TOYOTA") || ConfigSettings.IsOssModeActive)
                {
                    return true;
                }

                return !ConfigSettings.IsQaEnvironment();
            }
        }

        public static string ServerAddressIVD
        {
            get
            {
                string format = "https://trz-ivd-{0}.bmwgroup.net";
                string text = string.Empty;
                try
                {
                    using (IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient())
                    {
                        if (istaIcsServiceClient.IsAvailable())
                        {
                            text = istaIcsServiceClient.GetIVDServerUrl();
                            if (string.IsNullOrEmpty(text))
                            {
                                string environmentUrl = istaIcsServiceClient.GetEnvironmentUrl();
                                if (environmentUrl.Contains("prod"))
                                {
                                    text = string.Format(CultureInfo.InvariantCulture, format, "prod");
                                }
                                else
                                {
                                    text = ((!environmentUrl.Contains("qa")) ? string.Format(CultureInfo.InvariantCulture, format, "int") : string.Format(CultureInfo.InvariantCulture, format, "qa"));
                                }

                                Log.Warning("GetIVDServerUrl", "The url from ics was empty so the old url is taken -->" + text);
                            }
                        }
                    }

                    Log.Info("TRICZentralUtility.ServerAddressIVD.Get()", "Url for IVD: {0}", text);
                }
                catch (Exception exception)
                {
                    Log.WarningException("TricZenctralUtility.ServerAddressServices.Get()", exception);
                }

                return text;
            }
        }

        public static NetworkCredential NetworkCredentials
        {
            get
            {
                NetworkCredential result = null;
                try
                {
                    using (IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient())
                    {
                        if (istaIcsServiceClient.IsAvailable())
                        {
                            IcsNetworkCredential networkCredentials = istaIcsServiceClient.GetNetworkCredentials();
                            result = new NetworkCredential(networkCredentials.UserName, networkCredentials.Password);
                        }
                    }
                }
                catch (Exception exception)
                {
                    Log.WarningException("TricZenctralUtility.NetworkCredentials.Get()", exception);
                    throw;
                }

                return result;
            }
        }

        public static string GetTransferCustomHeader()
        {
            if (IndustrialCustomerManager.Instance.IsIndustrialCustomerBrand("TOYOTA"))
            {
                return (IndustrialCustomerManager.Instance.Worker as IToyotaWorker).GetAuthorizationHttpHeader();
            }

            string result = null;
            try
            {
                if (ConfigSettings.IsILeanActive && ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.CoreFramework.UseILeanBITSHeader", defaultValue: true))
                {
                    string url = ServerAddressServicesBitsUpload + "/FASTAUpload/";
                    using (IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient())
                    {
                        if (istaIcsServiceClient.IsAvailable())
                        {
                            result = istaIcsServiceClient.GetSecureWebRequestHeader(url);
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("TricZenctralUtility.GetTransferCustomHeader()", exception);
                throw;
            }

            return result;
        }

        public static string GetObfcmTransferCustomHeader()
        {
            return (IndustrialCustomerManager.Instance.Worker as IToyotaWorker).GetAuthorizationHttpHeader();
        }
    }
}