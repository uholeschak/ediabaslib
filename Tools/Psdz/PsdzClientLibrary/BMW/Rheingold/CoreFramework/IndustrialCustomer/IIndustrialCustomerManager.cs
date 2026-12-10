using System;
using BMW.Rheingold.CoreFramework.Contracts.Diagnostics;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;

namespace BMW.Rheingold.CoreFramework.IndustrialCustomer
{
    public interface IIndustrialCustomerManager
    {
        bool IsIndustrialCustomer { get; }

        bool Initialized { get; }

        bool IsMotorsport { get; }

        bool IsProgrammingWithOldGui { get; }

        bool WithoutVehicle { get; }

        bool OneSG { get; }

        IIndustrialCustomerWorker Worker { get; }

        string Brand { get; }

        string NavigationTreeViewModelName { get; }

        IVehicleDataLogic VehicleDataLogic { get; }

        bool UsesFaultMemory { get; }

        bool IsIndustrialCustomerBrand(string brand);

        bool IsIndustrialCustomerBrand(Enum brand);

        T GetParameter<T>(string parameterName, T defaultValue);

        T GetParameter<T>(Enum parameterName, T defaultValue);

        bool VehicleIsValid(IVehicle vehicle);
    }
}
