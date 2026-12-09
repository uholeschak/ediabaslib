using System;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;

namespace BMW.Rheingold.CoreFramework.IndustrialCustomer
{
    public interface IIndustrialCustomerWorker
    {
        IndustrialCustomerLicenseStatus LicenseStatus { get; }

        IParameterContainer ParameterContainer { get; }

        bool Initialize();

        bool VehicleIsValid(IVehicle vehicle);

        bool VehicleIsValid(string vin17);

        T GetParameter<T>(string parameterName, T defaultValue);

        T GetParameter<T>(Enum parameterName, T defaultValue);

        T Execute<T>(string method, params object[] parameters);

        bool IsMotorsport();
    }
}
