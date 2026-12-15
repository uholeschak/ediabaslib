using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.CoreFramework.Programming.Error;
using PsdzClient;

namespace BMW.Rheingold.InfoProvider.BackendConnector
{
    [PreserveSource(Hint = "Dummy class", SuppressWarning = true)]
    public class BackendConnectorProcessor
    {
        public BackendConnectorProcessor()
        {
        }

        public BackendConnectorProcessor(IBackendCallsWatchDog watchDog, int defaultRequestRetries = 2)
        {
        }

        [PreserveSource(Hint = "errorManager removed")]
        public BoolResultObject<string> GetBackendServiceUrl(BackendServiceType serviceType, ContextError contextError, bool fallbackUrl = false)
        {
            string text = GetBackendUrlFromRegKey(serviceType, fallbackUrl);
            return new BoolResultObject<string>(BoolResultObject.SuccessResult, text);
        }

        private static string GetBackendUrlFromRegKey(BackendServiceType serviceType, bool fallbackUrl = false)
        {
            string text = "";
            switch (serviceType)
            {
                case BackendServiceType.SfaTokenDirect:
                case BackendServiceType.SfaTokenDirectForVehicle:
                case BackendServiceType.SfaNewestPackageForVehicle:
                case BackendServiceType.SfaTokenRequest:
                case BackendServiceType.SfaNewFeatureForVehicle:
                    text = ConfigSettings.getConfigString("BMW.Rheingold.Programming.Security.SFA.SecureFeatureActivationUrl");
                    break;
                case BackendServiceType.EcuValidation:
                    text = ConfigSettings.getConfigString("BMW.Rheingold.Programming.CertificateManagement.CBBEcuValidationUrl");
                    break;
                case BackendServiceType.SecureCoding:
                    if (!fallbackUrl)
                    {
                        text = ConfigSettings.getConfigString("BMW.Rheingold.Programming.Security.SC.SecureCodingUrls");
                    }
                    break;
            }
            Log.Info(Log.CurrentMethod(), $"Config value for {serviceType}: {text}");
            return text;
        }
    }
}
