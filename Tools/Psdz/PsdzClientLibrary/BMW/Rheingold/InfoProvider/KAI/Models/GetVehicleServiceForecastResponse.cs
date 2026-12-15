using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class GetVehicleServiceForecastResponse
    {
        [JsonProperty("currentServiceDate")]
        public DateTime CurrentServiceDate { get; set; }

        [JsonProperty("currentServiceMileage")]
        public int CurrentServiceMileage { get; set; }

        [JsonProperty("subsequentServiceDate")]
        public DateTime SubsequentServiceDate { get; set; }

        [JsonProperty("subsequentServiceMileage")]
        public int SubsequentServiceMileage { get; set; }

        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("reasonPhrase")]
        public string ReasonPhrase { get; set; }

        [JsonProperty("errors")]
        public List<ErrorDto> Errors { get; set; }
    }
}
