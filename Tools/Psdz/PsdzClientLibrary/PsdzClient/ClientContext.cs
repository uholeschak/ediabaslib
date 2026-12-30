using BMW.Rheingold.CoreFramework;
using System;
using System.Globalization;
using System.Threading;
using BMW.ISPI.TRIC.ISTA.Common.Session;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using log4net;

namespace PsdzClient
{
    public class ClientContext : IDisposable
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ClientContext));
        private static bool _enablePsdzMultiSession;
        private static bool _enablePsdzWebService;
        private static long _swiVersionNum;
        private bool _disposed;
        private string _language;

        // Only for single client processes, multi client servers use ProgrammingJobs.SetThreadLanguage
        public static bool GlobalCultureEnabled { get; set; }

        public PsdzDatabase Database { get; set; }
        public UiBrand SelectedBrand { get; set; }
        public SessionInfo SessionInfo { get; private set; }
        public string OutletCountry { get; set; }
        public string Language
        {
            get => _language;
            set
            {
                _language = value;
                UpdateCulture(value);
            }
        }
        public bool ProtectionVehicleService { get; set; }
        public bool IsProblemHandlingTraceRunning { get; set; }

        static ClientContext()
        {
            _enablePsdzMultiSession = false;
            _enablePsdzWebService = false;
            string swiVersion = PsdzDatabase.GetSwiVersion();
            if (!string.IsNullOrEmpty(swiVersion))
            {
                string[] swiParts = swiVersion.Split('.');
                if (swiParts.Length >= 2)
                {
                    if (long.TryParse(swiParts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out long value1) &&
                        long.TryParse(swiParts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out long value2))
                    {
                        _swiVersionNum = value1 * 10000 + value2;
                        if (_swiVersionNum >= 40039)
                        {
                            _enablePsdzMultiSession = true;
                        }

                        if (_swiVersionNum >= 40055)
                        {
                            _enablePsdzWebService = true;
                        }
                    }
                }
            }
        }

        public ClientContext()
        {
            Database = null;
            SelectedBrand = UiBrand.BMWBMWiMINI;
            SessionInfo = new SessionInfo();
            OutletCountry = string.Empty;
            _language = "En";
            ProtectionVehicleService = true;
        }

        public static CultureInfo GetCultureInfo(string language)
        {
            if (string.IsNullOrEmpty(language))
            {
                return null;
            }

            string lang = language.Trim();
            string cultureName = null;
            string dbLanguage = PsdzDatabase.EcuTranslation.GetDbLanguage(lang);
            string istaCulture = DatabaseUtil.GetLanguageFromAttributeExtension(dbLanguage);
            // unknown languages are mapped to the default en-GB
            if (!string.IsNullOrEmpty(istaCulture) &&
                (string.Compare(istaCulture, "en-GB", StringComparison.OrdinalIgnoreCase) != 0 || string.Compare(dbLanguage, "ENGB", StringComparison.Ordinal) == 0))
            {
                cultureName = istaCulture;
            }

            try
            {
                if (!string.IsNullOrEmpty(cultureName))
                {
                    return new CultureInfo(cultureName);
                }

                return CultureInfo.CreateSpecificCulture(lang.ToLowerInvariant());
            }
            catch (Exception ex)
            {
                log.ErrorFormat("GetCultureInfo Language: {0}, Exception: {1}", language, ex.Message);
                return null;
            }
        }

        private static void UpdateCulture(string language)
        {
            if (!GlobalCultureEnabled)
            {
                return;
            }

            CultureInfo culture = GetCultureInfo(language);
            if (culture == null)
            {
                return;
            }

            try
            {
                ConfigSettings.CurrentUICulture = culture.Name;
                CultureInfo.DefaultThreadCurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentUICulture = culture;
                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = culture;
            }
            catch (Exception ex)
            {
                log.ErrorFormat("UpdateCulture Language: {0}, Exception: {1}", language, ex.Message);
            }
        }

        public static ClientContext GetClientContext(Vehicle vehicle)
        {
            if (vehicle != null)
            {
                if (vehicle.ClientContext == null)
                {
                    log.ErrorFormat("GetClientContext ClientContext is null");
                    return null;
                }

                if (vehicle.ClientContext._disposed)
                {
                    log.ErrorFormat("GetClientContext ClientContext is disposed");
                    return null;
                }

                return vehicle.ClientContext;
            }

            log.ErrorFormat("GetClientContext Vehicle is null");
            return null;
        }

        public static PsdzDatabase GetDatabase(Vehicle vehicle)
        {
            ClientContext clientContext = GetClientContext(vehicle);
            if (clientContext == null)
            {
                log.ErrorFormat("GetClientContext ClientContext is null");
                return null;
            }

            if (clientContext.Database == null)
            {
                log.ErrorFormat("GetDatabase Database is null");
                return null;
            }

            return clientContext.Database;
        }

        public static UiBrand GetBrand(Vehicle vehicle)
        {
            ClientContext clientContext = GetClientContext(vehicle);
            if (clientContext == null)
            {
                log.ErrorFormat("GetBrand ClientContext is null");
                return UiBrand.BMWBMWiMINI;
            }

            return clientContext.SelectedBrand;
        }

        public static string GetCountry(Vehicle vehicle)
        {
            ClientContext clientContext = GetClientContext(vehicle);
            if (clientContext == null)
            {
                log.ErrorFormat("GetCountry ClientContext is null");
                return string.Empty;
            }

            if (clientContext.OutletCountry == null)
            {
                log.ErrorFormat("GetCountry OutletCountry is null");
                return string.Empty;
            }

            if (!string.IsNullOrEmpty(clientContext.OutletCountry))
            {
                return clientContext.OutletCountry.ToUpperInvariant();
            }

            return clientContext.Language.ToUpperInvariant();
        }

        public static bool GetProtectionVehicleService(Vehicle vehicle)
        {
            ClientContext clientContext = GetClientContext(vehicle);
            if (clientContext == null)
            {
                log.ErrorFormat("GetProtectionVehicleService ClientContext is null");
                return false;
            }

            return clientContext.ProtectionVehicleService;
        }

        public static string GetLanguage(Vehicle vehicle)
        {
            ClientContext clientContext = GetClientContext(vehicle);
            if (clientContext == null)
            {
                log.ErrorFormat("GetLanguage ClientContext is null");
                return string.Empty;
            }

            if (clientContext.Language == null)
            {
                log.ErrorFormat("GetLanguage Language is null");
                return string.Empty;
            }

            return clientContext.Language;
        }

        public static bool EnablePsdzMultiSession()
        {
            return _enablePsdzMultiSession;
        }

        public static bool EnablePsdzWebService()
        {
            return _enablePsdzWebService;
        }

        public static long GetSwiVersionNum()
        {
            return _swiVersionNum;
        }

        public void Dispose()
        {
            Dispose(true);
            // This object will be cleaned up by the Dispose method.
            // Therefore, you should call GC.SupressFinalize to
            // take this object off the finalization queue
            // and prevent finalization code for this object
            // from executing a second time.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // Check to see if Dispose has already been called.
            if (!_disposed)
            {
                // If disposing equals true, dispose all managed
                // and unmanaged resources.
                if (disposing)
                {
                }

                // Note disposing has been done.
                _disposed = true;
            }
        }
    }
}
