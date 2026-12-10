namespace BMW.Rheingold.CoreFramework.IndustrialCustomer.Common
{
    internal class IndustrialCustomerChecks
    {
        public bool IsBMWMotorsport()
        {
            return false;
        }

        public bool IsIstufeTest()
        {
            return ConfigSettings.getConfigStringAsBoolean("IStufeTest", defaultValue: false);
        }
    }
}
