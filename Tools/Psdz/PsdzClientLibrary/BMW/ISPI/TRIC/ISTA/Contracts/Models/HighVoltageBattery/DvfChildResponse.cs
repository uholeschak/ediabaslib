using Newtonsoft.Json;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery
{
    public class DvfChildResponse
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("attributes")]
        public HighVoltageBatteryPassResponse Attributes { get; set; }
    }

}
