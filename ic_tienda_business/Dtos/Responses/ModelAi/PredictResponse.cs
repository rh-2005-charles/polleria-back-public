using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses.ModelAi
{
    public class PredictResponse
    {
        public List<Prediction> Predictions { get; set; }
    }

    public class Prediction
    {
        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("predicted_quantity")]
        public double PredictedQuantity { get; set; }

        [JsonPropertyName("day_of_week")]
        public int DayOfWeek { get; set; }

        [JsonPropertyName("is_weekend")]
        public bool IsWeekend { get; set; }

        [JsonPropertyName("is_holiday")]
        public bool IsHoliday { get; set; }
        
        [JsonPropertyName("confidence")]
        public double? Confidence { get; set; }
    }
}