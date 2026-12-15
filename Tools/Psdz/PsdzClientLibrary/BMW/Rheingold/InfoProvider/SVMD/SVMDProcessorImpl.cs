using BMW.ISPI.TRIC.ISTA.Contracts;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.CoreFramework.Localization;
using BMW.Rheingold.InfoProvider.SVMD.Interface;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using System;
using System.Net;
using BMW.Rheingold.InfoProvider.igDom;

namespace BMW.Rheingold.InfoProvider.SVMD
{
    public class SVMDProcessorImpl : WebcallProcessor<SVMDProcessorImpl>, ISVMDProcessorImpl
    {
        private typeSchemaRef refSchema = new typeSchemaRef();

        private new readonly IBackendCallsWatchDog _watchDog;

        public SVMDProcessorImpl(IBackendCallsWatchDog watchDog)
            : base(watchDog, 0)
        {
            refSchema.refSchema = "igDomService";
            refSchema.version = "05.00";
            _watchDog = watchDog;
            base.RefVersion = refSchema.version;
        }

        public SVMDResponse<vehicleEmission> RequestVehicleEmission(string vin)
        {
            if (vin == null || vin.Length != 17)
            {
                throw new ArgumentException("The vin [" + vin + "] is not correct, it should be 17 characters long.");
            }
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.VehicleEmissionService, out var networkCredentials, out var urls);
                if (urls != null)
                {
                    string[] array = urls;
                    foreach (string url in array)
                    {
                        try
                        {
                            return RequestVehicleEmission(vin, url, networkCredentials);
                        }
                        catch (Exception exception)
                        {
                            Log.WarningException("SVMDProcessorImpl.RequestVehicleEmission()", exception);
                        }
                    }
                }
            }
            catch (Exception exception2)
            {
                Log.WarningException("SVMDProcessorImpl.RequestVehicleEmission()", exception2);
            }
            return null;
        }

        public SVMDResponse<BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.vehicleBasic> RequestSVMDVehicleBasic(string vin17)
        {
            if (vin17 == null || vin17.Length != 17)
            {
                throw new ArgumentException("The vin [" + vin17 + "] is not correct, it should be 17 characters long.");
            }
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.VehicleBasic, out var networkCredentials, out var urls);
                if (urls != null)
                {
                    string[] array = urls;
                    foreach (string url in array)
                    {
                        SVMDResponse<BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.vehicleBasic> sVMDResponse = RequestSVMDVehicleBasic(vin17, url, networkCredentials);
                        if (sVMDResponse != null)
                        {
                            return sVMDResponse;
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("DOMProcessor.RequestSVMDVehicleBasic()", exception);
            }
            return null;
        }

        private SVMDResponse<vehicleEmission> RequestVehicleEmission(string vin17, string url, NetworkCredential networkCredentials)
        {
            if (vin17 == null || vin17.Length != 17)
            {
                throw new ArgumentException("The vin [" + vin17 + "] is not correct, it should be 17 characters long.");
            }
            try
            {
                return new SVMDProcessorRestWSImpl(_watchDog).RequestSVMDVehicleEmission(vin17, url, networkCredentials);
            }
            catch (Exception exception)
            {
                Log.WarningException("DOMProcessor.RequestVehicleEmission()", exception);
                throw;
            }
        }

        private SVMDResponse<BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.vehicleBasic> RequestSVMDVehicleBasic(string vin17, string url, NetworkCredential networkCredentials)
        {
            if (vin17 == null || vin17.Length != 17)
            {
                throw new ArgumentException("The vin [" + vin17 + "] is not correct, it should be 17 characters long.");
            }
            try
            {
                return new SVMDProcessorRestWSImpl(_watchDog).RequestSVMDVehicleBasic(vin17, url, networkCredentials);
            }
            catch (Exception exception)
            {
                Log.WarningException("DOMProcessor.RequestSVMDVehicleBasic()", exception);
                throw;
            }
        }

        public SVMDResult<vehicleVin7ResolverVehicle[]> RequestVehicleVin7Resolver(string vin7)
        {
            SVMDResult<vehicleVin7ResolverVehicle[]> result = new SVMDResult<vehicleVin7ResolverVehicle[]>(RequestState.ErrorRetrievingData);
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.SVMDVin7Resolver, out var networkCredentials, out var urls);
                if (urls != null)
                {
                    string[] array = urls;
                    foreach (string url in array)
                    {
                        try
                        {
                            SVMDResponse<vehicleVin7Resolver> sVMDResponse = new SVMDProcessorRestWSImpl(_watchDog).RequestVehicleVin7Resolver(vin7, url, networkCredentials);
                            if (sVMDResponse != null)
                            {
                                if (!sVMDResponse.HasError)
                                {
                                    result = new SVMDResult<vehicleVin7ResolverVehicle[]>(RequestState.Successful, sVMDResponse.Data.vehicle);
                                }
                                else if (sVMDResponse.Error.Ecode.Equals("E0001", StringComparison.OrdinalIgnoreCase))
                                {
                                    result = new SVMDResult<vehicleVin7ResolverVehicle[]>(RequestState.UnknownVIN);
                                }
                                continue;
                            }
                            return new SVMDResult<vehicleVin7ResolverVehicle[]>(RequestState.NoConnectionAvailable);
                        }
                        catch (WebException exception)
                        {
                            Log.WarningException(Log.CurrentMethod(), exception);
                            return new SVMDResult<vehicleVin7ResolverVehicle[]>(RequestState.NoConnectionAvailable);
                        }
                        catch (Exception exception2)
                        {
                            Log.WarningException(Log.CurrentMethod(), exception2);
                        }
                    }
                }
            }
            catch (Exception exception3)
            {
                Log.WarningException("DOMProcessor.RequestVehicleVin7Resolver()", exception3);
            }
            return result;
        }

        public RequestState ResolveVIN7ToVIN17(string vin7, ref string vin17, IOperationServices operationServices)
        {
            SVMDResult<vehicleVin7ResolverVehicle[]> sVMDResult = RequestVehicleVin7Resolver(vin7);
            string msg = string.Empty;
            switch (sVMDResult.State)
            {
                case RequestState.Successful:
                    vin17 = GetVIN17FromUserSelection(sVMDResult, operationServices);
                    break;
                case RequestState.UnknownVIN:
                    msg = "VIN is not recognized by DOM.";
                    break;
                case RequestState.NoConnectionAvailable:
                    msg = "No connection to DOM";
                    break;
                case RequestState.ErrorRetrievingData:
                    msg = "Error retrieving data";
                    break;
            }
            if (sVMDResult.State != RequestState.Successful)
            {
                Log.Warning(Log.CurrentMethod(), msg);
                operationServices.InteractionService.RegisterMessage(FormatedData.Localize("#Error"), FormatedData.Localize("#DOMError"));
            }
            return sVMDResult.State;
        }

        public SVMDResponse<OrderData> RequestSVMDOrderData(string vin17)
        {
            if (vin17 == null || vin17.Length != 17)
            {
                throw new ArgumentException("The vin [" + vin17 + "] is not correct, it should be 17 characters long.");
            }
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.OrderData, out var networkCredentials, out var urls);
                if (urls != null)
                {
                    string[] array = urls;
                    foreach (string url in array)
                    {
                        try
                        {
                            SVMDResponse<OrderData> sVMDResponse = RequestSVMDOrderData(vin17, url, networkCredentials);
                            if (sVMDResponse != null)
                            {
                                return sVMDResponse;
                            }
                        }
                        catch (Exception exception)
                        {
                            Log.WarningException("DOMProcessor.RequestSVMDVehicleBasic()", exception);
                        }
                    }
                }
            }
            catch (Exception exception2)
            {
                Log.WarningException(Log.CurrentMethod(), exception2);
            }
            return null;
        }

        private static string GetVIN17FromUserSelection(SVMDResult<vehicleVin7ResolverVehicle[]> vinResolverResponse, IOperationServices operationServices)
        {
            vehicleVin7ResolverVehicle[] result = vinResolverResponse.Result;
            if (result.Length > 1)
            {
                //[-] InteractionLongVinSelectionModel model = new InteractionLongVinSelectionModel(result);
                //[-] return ((vehicleVin7ResolverVehicle)operationServices.InteractionService.RegisterSync(model).SelectedItem)?.vinLong;
            }
            return result[0].vinLong;
        }

        private SVMDResponse<OrderData> RequestSVMDOrderData(string vin17, string url, NetworkCredential networkCredentials)
        {
            if (vin17 == null || vin17.Length != 17)
            {
                throw new ArgumentException("The vin [" + vin17 + "] is not correct, it should be 17 characters long.");
            }
            try
            {
                return new SVMDProcessorRestWSImpl(_watchDog).RequestSVMDOrderData(vin17, url, networkCredentials);
            }
            catch (Exception exception)
            {
                Log.WarningException("DOMProcessor.RequestSVMDOrderData()", exception);
                throw;
            }
        }
    }
}
