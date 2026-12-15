using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs;
using BMW.Rheingold.InfoProvider.SVMD.DTOs;
using System;
using System.Globalization;
using System.Linq;
using BMW.ISPI.TRIC.ISTA.Contracts;

namespace BMW.ISPI.TRIC.ISTA.MappingBackendsResponses.SVMD
{
    public class SVMDMapper
    {
        public BackendData<VehicleEmissionDto> MapVehicleEmissionBackendErrorResponse(SvmdError error)
        {
            BackendData<VehicleEmissionDto> backendData = new BackendData<VehicleEmissionDto>
            {
                Status = BackendStatus.Error
            };
            if (error.Ecode == "E0001")
            {
                backendData.Status = BackendStatus.SuccessNoData;
            }
            return backendData;
        }

        public BackendData<VehicleEmissionDto> MapVehicleEmissionBackendResponse(vehicleEmission backendResponse)
        {
            BackendData<VehicleEmissionDto> obj = new BackendData<VehicleEmissionDto>
            {
                Status = BackendStatus.Success
            };
            VehicleEmissionDto data = new VehicleEmissionDto
            {
                aTypKey = backendResponse.aTypKey,
                variant = backendResponse.variant,
                vinLong = backendResponse.vinLong,
                version = backendResponse.version,
                ecTypeApproval = backendResponse.ECTypeApproval
            };
            obj.Data = data;
            return obj;
        }

        public BackendData<VehicleBasicVehicleDto> MapVehicleBasicBackendErrorResponse(SvmdError error)
        {
            BackendData<VehicleBasicVehicleDto> backendData = new BackendData<VehicleBasicVehicleDto>
            {
                Status = BackendStatus.Error
            };
            if (error.Ecode == "E0001")
            {
                backendData.Status = BackendStatus.SuccessNoData;
            }
            return backendData;
        }

        public BackendData<VehicleBasicVehicleDto> MapVehicleBasicBackendResponse(vehicleBasicVehicle vehicleBasicSource)
        {
            BackendData<VehicleBasicVehicleDto> backendData = new BackendData<VehicleBasicVehicleDto>
            {
                Status = BackendStatus.Success
            };
            VehicleBasicVehicleDto vehicleBasicVehicleDto = new VehicleBasicVehicleDto();
            vehicleBasicVehicleDto.vehicleType = new VehicleTypeTypeDto();
            vehicleBasicVehicleDto.F2Date = vehicleBasicSource.F2Date;
            vehicleBasicVehicleDto.vehicleType.seriesDevt = vehicleBasicSource.vehicleType.seriesDevt;
            vehicleBasicVehicleDto.vehicleType.model = vehicleBasicSource.vehicleType.model;
            vehicleBasicVehicleDto.vehicleType.transmissionType = vehicleBasicSource.vehicleType.transmissionType;
            vehicleBasicVehicleDto.vehicleType.country = vehicleBasicSource.vehicleType.country;
            vehicleBasicVehicleDto.vehicleType.steering = vehicleBasicSource.vehicleType.steering;
            vehicleBasicVehicleDto.vehicleType.doorCount = 0;
            if (short.TryParse(vehicleBasicSource.vehicleType.doorCount, out var result))
            {
                vehicleBasicVehicleDto.vehicleType.doorCount = result;
            }
            vehicleBasicVehicleDto.vehicleType.engineType = vehicleBasicSource.vehicleType.engineType.Value;
            vehicleBasicVehicleDto.vehicleType.charging = vehicleBasicSource.vehicleType.charging;
            vehicleBasicVehicleDto.vehicleType.cubicCapacity = 0m;
            if (decimal.TryParse(AdjustStringForConverting(vehicleBasicSource.vehicleType.cubicCapacity), out var result2))
            {
                vehicleBasicVehicleDto.vehicleType.cubicCapacity = result2;
            }
            vehicleBasicVehicleDto.vehicleType.power = vehicleBasicSource.vehicleType.power;
            vehicleBasicVehicleDto.vehicleType.modelCode = vehicleBasicSource.vehicleType.modelCode;
            vehicleBasicVehicleDto.vehicleType.internalModelCode = vehicleBasicSource.vehicleType.internalModelCode;
            if (DateTime.TryParse(vehicleBasicSource.prodDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result3))
            {
                vehicleBasicVehicleDto.prodDate = result3;
            }
            int num = 0;
            vehicleBasicVehicleDto.serialNumbers = new SerialNumberTypeDto[vehicleBasicSource.serialNumbers.Count];
            foreach (vehicleBasicVehicleSerialNumber serialNumber in vehicleBasicSource.serialNumbers)
            {
                SerialNumberTypeDto serialNumberTypeDto = new SerialNumberTypeDto();
                serialNumberTypeDto.Value = serialNumber.Value;
                serialNumberTypeDto.type = (TypeOfSerialNumberType)serialNumber.type;
                vehicleBasicVehicleDto.serialNumbers[num++] = serialNumberTypeDto;
            }
            vehicleBasicVehicleDto.vinLong = vehicleBasicSource.vinLong;
            vehicleBasicVehicleDto.vinType = vehicleBasicSource.vinType;
            vehicleBasicVehicleDto.distributionData = new VehicleBasicDistributionDto();
            vehicleBasicVehicleDto.distributionData.orderNo = vehicleBasicSource.distributionData.orderNo;
            vehicleBasicVehicleDto.distributionData.newVehicle = new NewVehicleState();
            vehicleBasicVehicleDto.distributionData.newVehicle.status = vehicleBasicSource.distributionData.newVehicleState.status;
            vehicleBasicVehicleDto.distributionData.newVehicle.statusDescription = vehicleBasicSource.distributionData.newVehicleState.statusDescription;
            backendData.Data = vehicleBasicVehicleDto;
            return backendData;
        }

        public BackendData<OrderDataDto> MapOrderDataBackendErrorResponse(SvmdError error)
        {
            BackendData<OrderDataDto> backendData = new BackendData<OrderDataDto>
            {
                Status = BackendStatus.Error
            };
            if (error.Ecode == "E0026")
            {
                backendData.Status = BackendStatus.SuccessNoData;
            }
            return backendData;
        }

        public BackendData<OrderDataDto> MapOrderDataBackendResponse(OrderData orderDataSource)
        {
            BackendData<OrderDataDto> obj = new BackendData<OrderDataDto>
            {
                Status = BackendStatus.Success
            };
            OrderDataDto orderDataDto = new OrderDataDto
            {
                SxCodes = orderDataSource.SxCodes,
                ILevelWerk = orderDataSource.IntegrationLevel,
                TestGroup = (from x in orderDataSource.PlantContainer?.ControlInfos
                             where x.ControlInfoName?.Equals("TestGroup", StringComparison.InvariantCultureIgnoreCase) ?? false
                             select x.ControlInfoValue).FirstOrDefault(),
                SoftwareId = (from x in orderDataSource.PlantContainer?.ControlInfos
                              where x.ControlInfoName?.Equals("SoftwareID", StringComparison.InvariantCultureIgnoreCase) ?? false
                              select x.ControlInfoValue).FirstOrDefault()
            };
            PartNo partNo = orderDataSource.SgContainer?.SgSingleContainer?.PartNos?.FirstOrDefault((PartNo p) => p.PartName.Equals("S_WheelAlignment", StringComparison.InvariantCultureIgnoreCase));
            if (partNo != null)
            {
                orderDataDto.WheelAlignmentCode = partNo.PartNumber;
            }
            obj.Data = orderDataDto;
            return obj;
        }

        private string AdjustStringForConverting(string inputStr)
        {
            if (inputStr != null && inputStr.Contains(","))
            {
                return inputStr.Replace(",", ".");
            }
            return inputStr;
        }
    }
}
