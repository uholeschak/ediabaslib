using System.Collections.Generic;
using Newtonsoft.Json;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery
{
    public sealed class DvfChild
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("attributes")]
        public Dictionary<string, bool> Attributes { get; set; }
    }
}
