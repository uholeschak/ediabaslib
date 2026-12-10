using BMW.Rheingold.CoreFramework.Contracts.Diagnostics;
using BMW.Rheingold.CoreFramework.IndustrialCustomer.Manager;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider.PowerTrainSystems
{
    public static class VehicleDataLogicFactory
    {
        public static IVehicleDataLogic Create(UiBrand brand)
        {
            return null;
        }

        public static IVehicleDataLogic Create()
        {
            IVehicleDataLogic vehicleDataLogic = IndustrialCustomerManager.Instance.VehicleDataLogic;
            if (vehicleDataLogic != null)
            {
                return vehicleDataLogic;
            }
            return Create(ConfigSettings.SelectedBrand);
        }
    }
}
