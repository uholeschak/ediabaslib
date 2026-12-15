using System.Collections.Generic;
using Newtonsoft.Json;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery;

public class HighVoltageBatteryRequest
{
    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("attributes")]
    public Dictionary<string, bool> Attributes { get; set; }

    [JsonProperty("children")]
    public List<DvfChild> Children { get; set; }

    [JsonProperty("filter")]
    public DvfFilter Filter { get; set; }
}
