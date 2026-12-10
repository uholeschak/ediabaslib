using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;

namespace BMW.Rheingold.CoreFramework.Contracts.Diagnostics
{
    public interface IVehicleDataLogic
    {
        UiBrand Brand { get; }

        bool HasOemSpecificData { get; }

        bool IsKnownVinOem(string vin);

        bool UpdateVehicle(DatabaseProvider.Vehicle vehicle, IEcuKom ecuKom);

        bool? IsRelevantDtc(DatabaseProvider.Vehicle vehicle, long dtc);

        bool IsModifiableVehicle(string vin17);
    }
}
