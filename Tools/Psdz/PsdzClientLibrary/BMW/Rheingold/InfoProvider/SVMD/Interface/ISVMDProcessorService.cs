using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.InfoProvider.SVMD.DTOs;

namespace BMW.Rheingold.InfoProvider.SVMD.Interface
{
    public interface ISVMDProcessorService
    {
        VehicleBasicVehicleDto RequestVehicleBasic(string vin17);

        SVMDResult<VehicleVin7ResolverVehicleDto[]> RequestVehicleVin7Resolver(string vin7);

        RequestState ResolveVIN7ToVIN17(string vin7, ref string vin17, IOperationServices operationServices);

        OrderDataDto RequestOrderData(string vin);

        VehicleEmissionResult RequestVehicleEmission(string vin);
    }
}
