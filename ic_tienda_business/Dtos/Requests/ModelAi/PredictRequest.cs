using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests.ModelAi
{
    public class PredictRequest
    {
        [JsonPropertyName("date")]
        public string Date { get; set; }
        
        [JsonPropertyName("include_week")]
        public bool IncludeWeek { get; set; }
    }
}