using System;
using System.Text;

namespace BMW.ISPI.IstaServices.Contract.AIR
{
    public class AirCommonServiceWrapper
    {
        private readonly string Username = "istanext";

        private readonly string Password = "ZkvDkROqrRi36N0JhHYDbkPWuSmlUhgj";

        public (string, string) GetAirCredentials()
        {
            return (Username, Password);
        }

        public string GetAirCredentialsAsBase64()
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(Username + ":" + Password));
        }
    }
}
