using System.Text.Json.Serialization;

namespace ic_tienda_business.Dtos.Responses.ModelAi
{
    public class PredictQuestionResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public object Data { get; set; } = new object();

        [JsonPropertyName("dataType")]
        public string DataType { get; set; } = "ventas"; // "ventas" o "cantidad"
    }

    public class CombinedPredictionResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("ventas")]
        public object VentasData { get; set; } = new object();

        [JsonPropertyName("cantidad")]
        public object CantidadData { get; set; } = new object();
    }

    public class AnalyzingQuestionResponse
    {
        public string EndPointType { get; set; } = "ventas"; // "ventas", "cantidad", o "ambos"
        public string EndPoint { get; set; } = "dia"; // "dia", "semana", "mes"
        public string Fecha { get; set; } = string.Empty;
        public bool NeedsBoth { get; set; } = false;
    }

    public class PredictionRequest
    {
        public string Mensaje { get; set; } = null!;
    }
}