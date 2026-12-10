using System;

namespace BMW.Rheingold.CoreFramework.IndustrialCustomer.Common
{
    public class IndustrialCustomerLicenseException : Exception
    {
        public IndustrialCustomerLicenseStatus LicenseStatus { get; set; }

        public IndustrialCustomerLicenseException(string brand, IndustrialCustomerLicenseStatus licenseStatus = IndustrialCustomerLicenseStatus.UNDEFINED)
            : base($"License not valid for {brand} ({licenseStatus})")
        {
            LicenseStatus = licenseStatus;
        }
    }
}
