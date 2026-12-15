using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class DealerDataInputDto
    {
        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

        [JsonProperty("timeZone")]
        public string TimeZone { get; set; }
    }
}
