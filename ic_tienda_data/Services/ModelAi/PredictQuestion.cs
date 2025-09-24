using ic_tienda_business.Dtos.Responses.ModelAi;
using ic_tienda_business.IServices.ModelAi;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace ic_tienda_data.Services.ModelAi
{
    public class PredictQuestion : IPredictQuestion
    {
        private readonly IQuestionService _questionService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _pythonApiBaseUrl;

        public PredictQuestion(IQuestionService questionService,
                             IHttpClientFactory httpClientFactory,
                             IConfiguration configuration)
        {
            _questionService = questionService;
            _httpClientFactory = httpClientFactory;

            // Obtener la URL base desde la configuración
            _pythonApiBaseUrl = configuration.GetSection("BackPython:Route").Value!;
        }

        public async Task<object> ProcessQuestionAIAsync(string question)
        {
            try
            {
                Console.WriteLine($"Procesando pregunta: {question}");

                var analysis = _questionService.AnalyzingQuestionAI(question);
                Console.WriteLine($"Tipo: {analysis.EndPointType}, Endpoint: {analysis.EndPoint}, Fecha: {analysis.Fecha}, Ambos: {analysis.NeedsBoth}");

                if (!IsValidDateFormat(analysis.Fecha))
                {
                    Console.WriteLine("Formato de fecha inválido, usando fecha actual");
                    analysis.Fecha = DateTime.Now.ToString("yyyy-MM-dd");
                }

                // Si necesita ambos tipos de datos (ventas y cantidad)
                if (analysis.NeedsBoth || analysis.EndPointType == "ambos")
                {
                    return await ProcessCombined(analysis.EndPoint, analysis.Fecha);
                }

                // Si es un solo tipo
                return await CallSingleApiAsync(analysis.EndPointType, analysis.EndPoint, analysis.Fecha);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error procesando pregunta: {ex.Message}");
                return new PredictQuestionResponse
                {
                    Success = false,
                    Message = $"Error procesando la pregunta: {ex.Message}",
                    Data = null,
                    DataType = "error"
                };
            }
        }

        private async Task<CombinedPredictionResponse> ProcessCombined(string endPoint, string fecha)
        {
            try
            {
                var tasks = new List<Task<PredictQuestionResponse>>
                {
                    CallSingleApiAsync("ventas", endPoint, fecha),
                    CallSingleApiAsync("cantidad", endPoint,fecha)
                };

                var result = await Task.WhenAll(tasks);
                var ventaResult = result[0];
                var cantidadResult = result[1];

                return new CombinedPredictionResponse
                {
                    Success = ventaResult.Success && cantidadResult.Success,
                    Message = "Predicción combinada de ventas y cantidad",
                    VentasData = ventaResult.Data,
                    CantidadData = cantidadResult.Data
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en predicción combinada: {ex.Message}");
                return new CombinedPredictionResponse
                {
                    Success = false,
                    Message = $"Error en predicción combinada: {ex.Message}",
                    VentasData = null,
                    CantidadData = null
                };
            }
        }

        private async Task<PredictQuestionResponse> CallSingleApiAsync(string endPointType, string endPoint, string fecha)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                string apiPath = endPointType.ToLower() switch
                {
                    "ventas" => $"/api/ventas/{endPoint}/{fecha}",
                    "cantidad" => $"/api/cantidad/{endPoint}/{fecha}",
                    _ => $"/api/ventas/{endPoint}/{fecha}"
                };

                var fullUrl = $"{_pythonApiBaseUrl}{apiPath}";
                Console.WriteLine($"Llamando a: {fullUrl}");

                var response = await client.GetAsync(fullUrl);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error HTTP: {response.StatusCode} - {response.ReasonPhrase}");

                    return new PredictQuestionResponse
                    {
                        Success = false,
                        Message = $"Error en la API: {response.StatusCode}",
                        Data = null,
                        DataType = endPointType
                    };
                }

                var content = await response.Content.ReadAsStringAsync();
                // Console.WriteLine($"Respuesta recibida: {content}");

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
                };

                var result = JsonSerializer.Deserialize<PredictQuestionResponse>(content, options);

                if (result == null)
                {
                    Console.WriteLine("No se pudo deserializar la respuesta");
                    return new PredictQuestionResponse
                    {
                        Success = false,
                        Message = "Error deserializando la respuesta",
                        Data = null,
                        DataType = endPointType
                    };
                }

                result.DataType = endPointType;
                return result;
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"Error de JSON: {jsonEx.Message}");

                return new PredictQuestionResponse
                {
                    Success = false,
                    Message = $"Error en el formato JSON: {jsonEx.Message}",
                    Data = null,
                    DataType = endPointType
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error llamando al API: {ex.Message}");
                return new PredictQuestionResponse
                {
                    Success = false,
                    Message = $"Error llamando al API de Python: {ex.Message}",
                    Data = null,
                    DataType = endPointType
                };
            }
        }

        private async Task<PredictQuestionResponse> CallPythonApiAsync(string endPointType, string fecha)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                string endPoint = endPointType.ToLower() switch
                {
                    "dia" => $"/api/ventas/dia/{fecha}",
                    "semana" => $"/api/ventas/semana/{fecha}",
                    "mes" => $"/api/ventas/mes/{fecha}",
                    _ => $"/api/ventas/dia/{fecha}"
                };

                var fullUrl = $"{_pythonApiBaseUrl}{endPoint}";
                Console.WriteLine($"Llamando a: {fullUrl}");

                var response = await client.GetAsync(fullUrl);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error HTTP: {response.StatusCode} - {response.ReasonPhrase}");
                    return new PredictQuestionResponse
                    {
                        Success = false,
                        Message = $"Error en la API: {response.StatusCode}",
                        Data = null
                    };
                }

                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Respuesta recibida: {content}");

                // Configurar opciones de deserialización para manejar números decimales
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
                };

                var result = JsonSerializer.Deserialize<PredictQuestionResponse>(content, options);

                if (result == null)
                {
                    Console.WriteLine("No se pudo deserializar la respuesta");
                    return new PredictQuestionResponse
                    {
                        Success = false,
                        Message = "Error deserializando la respuesta",
                        Data = null
                    };
                }

                return result;
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"Error de JSON: {jsonEx.Message}");
                Console.WriteLine($"Posición del error: {jsonEx.BytePositionInLine}");
                return new PredictQuestionResponse
                {
                    Success = false,
                    Message = $"Error en el formato JSON: {jsonEx.Message}",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error llamando al API: {ex.Message}");
                return new PredictQuestionResponse
                {
                    Success = false,
                    Message = $"Error llamando al API de Python: {ex.Message}",
                    Data = null
                };
            }
        }

        private bool IsValidDateFormat(string fecha)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(fecha, @"^\d{4}-\d{2}-\d{2}$");
        }
    }

    public class BackPythonConfig
    {
        public string Route { get; set; } = null!;
    }
}