using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;

namespace BMW.Rheingold.CoreFramework.Contracts.Diagnostics
{
    public interface IVehicleDataLogic
    {
        UiBrand Brand { get; }

        bool HasOemSpecificData { get; }

        bool IsKnownVinOem(string vin);
        bool UpdateVehicle(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, IEcuKom ecuKom);
        bool? IsRelevantDtc(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, long dtc);
        bool IsModifiableVehicle(string vin17);
    }
}