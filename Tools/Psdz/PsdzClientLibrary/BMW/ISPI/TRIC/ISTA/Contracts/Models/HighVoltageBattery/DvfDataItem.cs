using System.Collections.Generic;
using Newtonsoft.Json;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery;

public class DvfDataItem
{
    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("children")]
    public List<DvfChildResponse> Children { get; set; }
}
