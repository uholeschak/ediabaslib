using Newtonsoft.Json;
using System.Collections.Generic;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class PostServiceEntryDto
    {
        [JsonProperty("cbsList")]
        public List<PostCbsListDto> CbsList { get; set; }

        [JsonProperty("entryBase")]
        public string EntryBase { get; set; }

        [JsonProperty("serviceDate")]
        public string ServiceDate { get; set; }

        [JsonProperty("totalDistance")]
        public TotalDistanceDto TotalDistance { get; set; }
    }
}
