using System;
using BMW.ISPI.TRIC.ISTA.Contracts;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using System.Globalization;
using System.Net;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver;
using BMW.Rheingold.InfoProvider.SVMD.Services;

namespace BMW.Rheingold.InfoProvider
{
    public class SVMDProcessorRestWSImpl : WebcallProcessor<SVMDProcessorRestWSImpl>
    {
        private readonly string versionStr = "05.00";

        private const string MasterData = "psdh";

        public SVMDProcessorRestWSImpl(IBackendCallsWatchDog watchDog)
            : base(watchDog, 0)
        {
            base.RefVersion = versionStr;
        }

        public SVMDResponse<vehicleEmission> RequestSVMDVehicleEmission(string vin17, string url, NetworkCredential networkCredentials)
        {
            try
            {
                string url2 = url + "?vin=" + vin17;
                return ExecuteWebCall((SvmdRestWS serviceClient) => serviceClient.HttpGet<vehicleEmission>(BackendServiceType.VehicleEmissionService), url2, networkCredentials, BackendServiceType.VehicleEmissionService, preAuthenticate: true, doLogging: false, -1, -1, "RequestSVMDVehicleEmission").Response;
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                throw;
            }
        }

        public SVMDResponse<vehicleBasic> RequestSVMDVehicleBasic(string vin17, string url, NetworkCredential networkCredentials)
        {
            try
            {
                string url2 = string.Format(CultureInfo.InvariantCulture, "{0}?vin={1}&masterdata={2}", url, vin17, "psdh");
                return ExecuteWebCall((SvmdRestWS serviceClient) => serviceClient.HttpGet<vehicleBasic>(BackendServiceType.VehicleBasic), url2, networkCredentials, BackendServiceType.VehicleBasic, preAuthenticate: true, doLogging: false, -1, -1, "RequestSVMDVehicleBasic")?.Response;
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                throw;
            }
        }

        public SVMDResponse<vehicleVin7Resolver> RequestVehicleVin7Resolver(string vin7, string url, NetworkCredential networkCredentials)
        {
            try
            {
                string url2 = string.Format(CultureInfo.InvariantCulture, "{0}?vin={1}", url, vin7);
                return ExecuteWebCall((SvmdRestWS serviceClient) => serviceClient.HttpGet<vehicleVin7Resolver>(BackendServiceType.SVMDVin7Resolver), url2, networkCredentials, BackendServiceType.SVMDVin7Resolver, preAuthenticate: true, doLogging: false, -1, -1, "RequestVehicleVin7Resolver").Response;
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                throw;
            }
        }

        public SVMDResponse<OrderData> RequestSVMDOrderData(string vin17, string url, NetworkCredential networkCredentials)
        {
            try
            {
                string url2 = string.Format(CultureInfo.InvariantCulture, "{0}?vin={1}", url, vin17);
                return ExecuteWebCall((SvmdRestWS serviceClient) => serviceClient.HttpGet<OrderData>(BackendServiceType.OrderData), url2, networkCredentials, BackendServiceType.OrderData, preAuthenticate: true, doLogging: false, -1, -1, "RequestSVMDOrderData").Response;
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                throw;
            }
        }
    }
}
