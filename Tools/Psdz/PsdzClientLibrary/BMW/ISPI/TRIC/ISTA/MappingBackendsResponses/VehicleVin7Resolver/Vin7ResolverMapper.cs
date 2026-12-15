using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Implementations.Models;
using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs;
using System.Linq;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver;

namespace BMW.ISPI.TRIC.ISTA.MappingBackendsResponses.VehicleVin7Resolver
{
    public class Vin7ResolverMapper
    {
        public BackendData<VinValidatorSVMDRequestVINResponse> MapVin7ResolverErrorResponse(SvmdError error)
        {
            BackendData<VinValidatorSVMDRequestVINResponse> backendData = new BackendData<VinValidatorSVMDRequestVINResponse>
            {
                Status = BackendStatus.Error
            };
            if (error.Ecode == "E0001")
            {
                backendData.Status = BackendStatus.SuccessNoData;
            }
            return backendData;
        }

        public VehicleVin7ResolverVehicleDto[] MapVehicleVin7Resolver(vehicleVin7ResolverVehicle[] paramIn)
        {
            VehicleVin7ResolverVehicleDto[] result = new VehicleVin7ResolverVehicleDto[0];
            if (paramIn == null)
            {
                return result;
            }
            int num = 0;
            result = new VehicleVin7ResolverVehicleDto[paramIn.Length];
            foreach (vehicleVin7ResolverVehicle vehicleVin7ResolverVehicle in paramIn)
            {
                VehicleVin7ResolverVehicleDto vehicleVin7ResolverVehicleDto = new VehicleVin7ResolverVehicleDto();
                vehicleVin7ResolverVehicleDto.vinLong = vehicleVin7ResolverVehicle.vinLong;
                vehicleVin7ResolverVehicleDto.type = new VehicleVin7ResolverVehicleTypeDto();
                vehicleVin7ResolverVehicleDto.type.typeNo = vehicleVin7ResolverVehicle.type.typeNo;
                vehicleVin7ResolverVehicleDto.basicType = new VehicleVin7ResolverVehicleBasicTypeDto();
                vehicleVin7ResolverVehicleDto.basicType.basicTypeNo = vehicleVin7ResolverVehicle.basicType.basicTypeNo;
                result[num] = vehicleVin7ResolverVehicleDto;
                num++;
            }
            return result;
        }

        public VinValidatorSVMDRequestVINResponse MapVehicleVin7ResolverVehicleDto(VehicleVin7ResolverVehicleDto[] vehicleDto)
        {
            VinValidatorSVMDRequestVINResponse vinValidatorSVMDRequestVINResponse = new VinValidatorSVMDRequestVINResponse();
            if (vehicleDto != null && vehicleDto.Any())
            {
                foreach (VehicleVin7ResolverVehicleDto vehicleVin7ResolverVehicleDto in vehicleDto)
                {
                    vinValidatorSVMDRequestVINResponse.Add(vehicleVin7ResolverVehicleDto.vinLong, new VinValidationTypeKeyResult
                    {
                        TypeKey = vehicleVin7ResolverVehicleDto.type.typeNo,
                        TypeKeyBasics = vehicleVin7ResolverVehicleDto.basicType.basicTypeNo
                    });
                }
            }
            return vinValidatorSVMDRequestVINResponse;
        }
    }
}
