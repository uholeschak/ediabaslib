using BMW.ISPI.TRIC.ISTA.Contracts;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.VehicleVin7Resolver;
using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.InfoProvider.SVMD.Interface
{
    using vehicleBasic = global::BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.vehicleBasic;

    public interface ISVMDProcessorImpl
    {
        SVMDResponse<vehicleBasic> RequestSVMDVehicleBasic(string vin17);
        SVMDResult<vehicleVin7ResolverVehicle[]> RequestVehicleVin7Resolver(string vin7);
        RequestState ResolveVIN7ToVIN17(string vin7, ref string vin17, IOperationServices operationServices);
        SVMDResponse<OrderData> RequestSVMDOrderData(string vin17);
        SVMDResponse<vehicleEmission> RequestVehicleEmission(string vin);
    }
}