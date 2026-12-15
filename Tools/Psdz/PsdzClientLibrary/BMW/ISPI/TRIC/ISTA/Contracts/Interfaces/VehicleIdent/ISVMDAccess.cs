using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs;
using BMW.Rheingold.InfoProvider.SVMD.DTOs;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Interfaces.VehicleIdent
{
    public interface ISVMDAccess
    {
        BackendData<VehicleBasicVehicleDto> GetSVMDVehicleBasicData(string vin17);

        BackendData<OrderDataDto> GetSVMDOrderData(string vin17);

        BackendData<VehicleEmissionDto> GetVehicleEmissionData(string vin17);
    }
}
