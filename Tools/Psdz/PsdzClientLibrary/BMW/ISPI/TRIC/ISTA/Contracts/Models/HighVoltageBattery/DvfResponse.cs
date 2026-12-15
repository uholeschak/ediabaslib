using System.Collections.Generic;
using Newtonsoft.Json;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery;

public class DvfResponse
{
    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("data")]
    public List<DvfDataItem> Data { get; set; }
}
