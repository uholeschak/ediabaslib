using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Interfaces
{
    public interface IDealer
    {
        string OutletCountry { get; }

        bool HasLicenseForBrand(BrandName? brandName);

        bool HasProtectionVehicleService(BrandName brandName);
    }
}
