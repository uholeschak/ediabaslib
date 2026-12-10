using System;

namespace BMW.Rheingold.CoreFramework.IndustrialCustomer.Common
{
    public class IndustrialCustomerLoadingException : Exception
    {
        public IndustrialCustomerLoadingException(string brand, string step, Exception exception)
            : base("Error initializing industrial customer " + brand + ", step " + step, exception)
        {
        }

        public IndustrialCustomerLoadingException(string brand, string step)
            : base("Error initializing industrial customer " + brand + ", step " + step)
        {
        }
    }
}
