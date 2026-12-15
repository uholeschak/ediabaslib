using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class ErrorParametersDto
    {
        [JsonProperty("additionalProp1")]
        public string AdditionalProp1 { get; set; }

        [JsonProperty("additionalProp2")]
        public string AdditionalProp2 { get; set; }

        [JsonProperty("additionalProp3")]
        public string AdditionalProp3 { get; set; }
    }
}
