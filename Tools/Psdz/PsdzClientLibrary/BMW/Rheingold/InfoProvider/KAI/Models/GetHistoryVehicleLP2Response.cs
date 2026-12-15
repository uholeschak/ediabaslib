using Newtonsoft.Json;
using System.Collections.Generic;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class GetHistoryVehicleLP2Response
    {
        [JsonProperty("lp2Entries")]
        public List<Lp2EntriesDto> Lp2Entries { get; set; }

        [JsonProperty("sgbdEntries")]
        public List<string> SgbdEntries { get; set; }
    }
}
