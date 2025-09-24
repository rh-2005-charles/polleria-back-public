using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ic_tienda_business.Dtos.Requests.Voucher;
using ic_tienda_business.Dtos.Responses.Voucher;
using ic_tienda_business.IServices.Voucher;
using Microsoft.Extensions.Configuration;

namespace ic_tienda_data.Services.Voucher
{
    public class NubefactService : INubefactService
    {
        private readonly HttpClient _httpClient;
        private readonly NubefactConfig _config;

        public NubefactService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

#pragma warning disable CS8601
#pragma warning disable CS8602
            _config = configuration.GetSection("Nubefact").Get<NubefactConfig>();

            // Configurar HttpClient
            _httpClient.BaseAddress = new Uri(_config.ApiUrl);
            // _httpClient.DefaultRequestHeaders.Add("Authorization", $"Token token={_config.ApiToken}");
#pragma warning restore CS8601
#pragma warning restore CS8602
        }

        public async Task<ComprobanteResponse> EmitirComprobante(ComprobanteRequest request)
        {
            try
            {
                // Configuración específica para pruebas
                request.EnviarSunat = false;
                request.EnviarCliente = false;
                request.Serie = request.TipoComprobante == 1 ? "FFF1" : "BBB1";
                //request.Serie = "FFF1"; // Serie para pruebas


                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true,
                    Converters = { new DateTimeConverter() }
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(request, options),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new ComprobanteResponse
                    {
                        Errors = $"Error al conectar con Nubefact: {response.StatusCode}. Detalles: {errorContent}"
                    };
                }
                return await response.Content.ReadFromJsonAsync<ComprobanteResponse>();
            }
            catch (Exception ex)
            {
                return new ComprobanteResponse
                {
                    Errors = $"Error al emitir comprobante: {ex.Message}"
                };
            }
        }

        // Clase auxiliar para formato de fecha
        public class DateTimeConverter : System.Text.Json.Serialization.JsonConverter<DateTime>
        {
            public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                return DateTime.Parse(reader.GetString());
            }

            public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString("yyyy-MM-dd"));
            }
        }

        public class NubefactConfig
        {
            public required string ApiUrl { get; set; }
            public required string ApiToken { get; set; }
            public required string NumeroDocumentoEmisor { get; set; }
            public required string TipoDocumentoEmisor { get; set; }
        }
    }
}