using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Implementations.Models;
using BMW.ISPI.TRIC.ISTA.Contracts.Interfaces.VinValidator;
using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.SVMD.DTOs;
using BMW.Rheingold.InfoProvider.SVMD.Interface;
using System;
using System.Collections.Generic;
using BMW.ISPI.TRIC.ISTA.Contracts;
using BMW.ISPI.TRIC.ISTA.Contracts.Interfaces.VehicleIdent;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver;
using BMW.ISPI.TRIC.ISTA.MappingBackendsResponses.SVMD;
using BMW.ISPI.TRIC.ISTA.MappingBackendsResponses.VehicleVin7Resolver;

namespace BMW.Rheingold.InfoProvider.SVMD
{
    public class SVMDProcessorService : ISVMDProcessorService, ISVMDAccess, IVinValidatorSVMDAccess
    {
        private static Dictionary<string, VehicleEmissionResult> cachedVehicleEmission = new Dictionary<string, VehicleEmissionResult>();
        private static Dictionary<string, VehicleBasicVehicleDto> cachedBasicVehicle = new Dictionary<string, VehicleBasicVehicleDto>();
        private static Dictionary<string, OrderDataDto> cachedOrderData = new Dictionary<string, OrderDataDto>();
        private readonly SVMDMapper svmdMapper = new SVMDMapper();
        private readonly Vin7ResolverMapper vin7ResolverMapper = new Vin7ResolverMapper();
        private readonly ISVMDProcessorImpl svmdProcessorImpl;
        public SVMDProcessorService(ISVMDProcessorImpl svmdProcessorImpl)
        {
            this.svmdProcessorImpl = svmdProcessorImpl;
        }

        public OrderDataDto RequestOrderData(string vin)
        {
            try
            {
                if (!cachedOrderData.TryGetValue(vin, out var value))
                {
                    SVMDResponse<OrderData> sVMDResponse = svmdProcessorImpl.RequestSVMDOrderData(vin);
                    if (sVMDResponse != null && !sVMDResponse.HasError)
                    {
                        BackendData<OrderDataDto> backendData = svmdMapper.MapOrderDataBackendResponse(sVMDResponse.Data);
                        if (backendData.Data != null)
                        {
                            value = backendData.Data;
                            cachedOrderData.Add(vin, value);
                        }
                    }
                }

                return value;
            }
            catch (Exception ex)
            {
                Log.Error(Log.CurrentMethod(), "Failed to retrive data from DOM\\MIDA.", ex);
            }

            return null;
        }

        public VehicleBasicVehicleDto RequestVehicleBasic(string vin17)
        {
            try
            {
                if (!cachedBasicVehicle.TryGetValue(vin17, out var value))
                {
                    //[-] SVMDResponse<vehicleBasic> sVMDResponse = svmdProcessorImpl.RequestSVMDVehicleBasic(vin17);
                    //[+] SVMDResponse<BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.vehicleBasic> sVMDResponse = svmdProcessorImpl.RequestSVMDVehicleBasic(vin17);
                    SVMDResponse<BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.vehicleBasic> sVMDResponse = svmdProcessorImpl.RequestSVMDVehicleBasic(vin17);
                    if (sVMDResponse != null && !sVMDResponse.HasError)
                    {
                        BackendData<VehicleBasicVehicleDto> backendData = svmdMapper.MapVehicleBasicBackendResponse(sVMDResponse.Data.vehicle);
                        if (backendData != null)
                        {
                            value = backendData.Data;
                            cachedBasicVehicle.Add(vin17, value);
                        }
                    }
                }

                return value;
            }
            catch (Exception ex)
            {
                Log.Error(Log.CurrentMethod(), "Failed to retrive data from DOM\\MIDA.", ex);
            }

            return null;
        }

        public SVMDResult<VehicleVin7ResolverVehicleDto[]> RequestVehicleVin7Resolver(string vin7)
        {
            SVMDResult<vehicleVin7ResolverVehicle[]> sVMDResult = svmdProcessorImpl.RequestVehicleVin7Resolver(vin7);
            VehicleVin7ResolverVehicleDto[] result = vin7ResolverMapper.MapVehicleVin7Resolver(sVMDResult.Result);
            return new SVMDResult<VehicleVin7ResolverVehicleDto[]>(sVMDResult.State, result);
        }

        public RequestState ResolveVIN7ToVIN17(string vin7, ref string vin17, IOperationServices operationServices)
        {
            return svmdProcessorImpl.ResolveVIN7ToVIN17(vin7, ref vin17, operationServices);
        }

        public VehicleEmissionResult RequestVehicleEmission(string vin)
        {
            try
            {
                if (!cachedVehicleEmission.TryGetValue(vin, out var value))
                {
                    SVMDResponse<vehicleEmission> sVMDResponse = svmdProcessorImpl.RequestVehicleEmission(vin);
                    if (sVMDResponse == null)
                    {
                        return null;
                    }

                    if (sVMDResponse.HasError)
                    {
                        SvmdError error = sVMDResponse.Error;
                        return new VehicleEmissionResult
                        {
                            dto = null,
                            resultObject = new BoolResultObject
                            {
                                Time = DateTime.Now,
                                ErrorCode = error.Ecode,
                                ErrorMessage = error.ErrorText,
                                Result = false
                            }
                        };
                    }

                    VehicleEmissionResult vehicleEmissionResult = new VehicleEmissionResult
                    {
                        dto = svmdMapper.MapVehicleEmissionBackendResponse(sVMDResponse.Data).Data,
                        resultObject = new BoolResultObject
                        {
                            Time = DateTime.Now,
                            Result = true
                        }
                    };
                    cachedVehicleEmission.Add(vin, vehicleEmissionResult);
                    return vehicleEmissionResult;
                }

                return value;
            }
            catch (Exception ex)
            {
                Log.WarningException(Log.CurrentMethod(), ex);
                return new VehicleEmissionResult
                {
                    dto = null,
                    resultObject = new BoolResultObject
                    {
                        Time = DateTime.Now,
                        ErrorCode = ex.GetType().FullName,
                        ErrorMessage = ex.Message,
                        Result = false
                    }
                };
            }
        }

        public BackendData<VehicleEmissionDto> GetVehicleEmissionData(string vin17)
        {
            VehicleEmissionResult vehicleEmissionResult = RequestVehicleEmission(vin17);
            BackendData<VehicleEmissionDto> backendData = new BackendData<VehicleEmissionDto>();
            if (vehicleEmissionResult != null && vehicleEmissionResult.resultObject.Result)
            {
                backendData.Data = vehicleEmissionResult.dto;
                backendData.Status = BackendStatus.Success;
            }
            else
            {
                backendData.Status = BackendStatus.Error;
            }

            return backendData;
        }

        public BackendData<VehicleBasicVehicleDto> GetSVMDVehicleBasicData(string vin17)
        {
            VehicleBasicVehicleDto vehicleBasicVehicleDto = RequestVehicleBasic(vin17);
            BackendData<VehicleBasicVehicleDto> backendData = new BackendData<VehicleBasicVehicleDto>();
            if (vehicleBasicVehicleDto != null)
            {
                backendData.Data = vehicleBasicVehicleDto;
                backendData.Status = BackendStatus.Success;
            }
            else
            {
                backendData.Status = BackendStatus.Error;
            }

            return backendData;
        }

        public BackendData<OrderDataDto> GetSVMDOrderData(string vin17)
        {
            OrderDataDto orderDataDto = RequestOrderData(vin17);
            BackendData<OrderDataDto> backendData = new BackendData<OrderDataDto>();
            if (orderDataDto != null)
            {
                backendData.Data = orderDataDto;
                backendData.Status = BackendStatus.Success;
            }
            else
            {
                backendData.Status = BackendStatus.Error;
            }

            return backendData;
        }

        public BackendData<VinValidatorSVMDRequestVINResponse> GetPossibleVIN17AndTypeKeys(string vin7)
        {
            BackendData<VinValidatorSVMDRequestVINResponse> backendData = new BackendData<VinValidatorSVMDRequestVINResponse>();
            SVMDResult<VehicleVin7ResolverVehicleDto[]> sVMDResult = RequestVehicleVin7Resolver(vin7);
            backendData.Data = vin7ResolverMapper.MapVehicleVin7ResolverVehicleDto(sVMDResult.Result);
            switch (sVMDResult.State)
            {
                case RequestState.Successful:
                    backendData.Status = BackendStatus.Success;
                    break;
                case RequestState.UnknownVIN:
                    backendData.Status = BackendStatus.SuccessNoData;
                    break;
                default:
                    backendData.Status = BackendStatus.Error;
                    break;
            }

            return backendData;
        }
    }
}