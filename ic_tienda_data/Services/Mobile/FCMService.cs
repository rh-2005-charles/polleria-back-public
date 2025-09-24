using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Google.Apis.Auth.OAuth2;
using ic_tienda_business.Dtos.Otros;
using ic_tienda_business.IServices.Mobile;
using Microsoft.Extensions.Configuration;

namespace ic_tienda_data.Services.Mobile
{
    public class FCMService : IFCMService
    {
        private readonly string _serviceAccountPath;
        private readonly string _fcmApiUrl = "https://fcm.googleapis.com/v1/projects/iconti-fb-polleria/messages:send";
        private readonly HttpClient _httpClient;
        public FCMService(HttpClient httpClient, IConfiguration configuration)
        {
            var credentialPath = configuration["Message:CredentialPath"];

            if (string.IsNullOrEmpty(credentialPath) || !File.Exists(credentialPath))
            {
                throw new FileNotFoundException("No se encontró el archivo de credenciales de Firebase Message.");
            }
            _serviceAccountPath = Path.Combine(Directory.GetCurrentDirectory(), credentialPath);

            if (!File.Exists(_serviceAccountPath))
            {
                throw new FileNotFoundException($"No se encontró el archivo de credenciales de Firebase en la ruta: {_serviceAccountPath}");
            }

            _httpClient = httpClient;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            try
            {
                Console.WriteLine("[INFO] Obteniendo token de acceso desde Firebase...");

                var credential = GoogleCredential.FromFile(_serviceAccountPath)
                   .CreateScoped(new[] { "https://www.googleapis.com/auth/firebase.messaging" });

                var accessToken = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();

                if (string.IsNullOrEmpty(accessToken))
                {
                    Console.WriteLine("[ERROR] ❌ No se obtuvo un token de acceso válido.");
                }
                else
                {
                    Console.WriteLine($"[SUCCESS] ✅ Token de acceso obtenido correctamente: {accessToken.Substring(0, 20)}... (truncado)");
                }

                return accessToken;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] ⚠️ Error al obtener el token de acceso: {ex.Message}");
                throw;
            }
        }


        public async Task<bool> SendNotificationAsync(NotificationResponse notification)
        {
            try
            {
                Console.WriteLine("[INFO] Obteniendo access token...");
                var accessToken = await GetAccessTokenAsync();

                Console.WriteLine($"[DEBUG] Token obtenido: {accessToken}");

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                Console.WriteLine("[INFO] Access token obtenido correctamente.");
                var message = new
                {
                    message = new
                    {
                        notification = new { title = notification.Title, body = notification.Body },
                        data = notification.Data,
                        token = notification.Target.StartsWith("fNu-") ? notification.Target : null,
                        topic = !notification.Target.StartsWith("fNu-") ? notification.Target : null
                    }
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(message), Encoding.UTF8, "application/json");

                Console.WriteLine($"[INFO] JSON Enviado: {await jsonContent.ReadAsStringAsync()}");

                var response = await _httpClient.PostAsync(_fcmApiUrl, jsonContent);

                var responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"[INFO] Código de respuesta: {response.StatusCode}");
                Console.WriteLine($"[INFO] Respuesta de Firebase: {responseBody}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] al enviar notificación: {ex.Message}");
                return false;
            }
        }

        // public async Task SendOrderReadyNotification(OrderResponse order)
        public async Task SendOrderReadyNotification(int orderId)
        {
            try
            {
                Console.WriteLine($"[INFO] Iniciando envío de notificación para el pedido ID: {orderId}");

                // Nombre del topic en Firebase (por ejemplo, "pedidos_listos")
                string topic = "orders";
                Console.WriteLine($"[INFO] Topic seleccionado: {topic}");

                var notification = new NotificationResponse
                {
                    Target = topic, // Enviar a un topic en lugar de un token de dispositivo
                    Title = "¡Nuevo pedido!",
                    Body = "Nuevo pedido recibido y listo para ser llevado.",
                    Data = new Dictionary<string, string> { { "order", orderId.ToString() } }
                };

                Console.WriteLine("[INFO] Notificación construida correctamente:");
                Console.WriteLine($"[INFO] Título: {notification.Title}");
                Console.WriteLine($"[INFO] Cuerpo: {notification.Body}");
                Console.WriteLine($"[INFO] Datos adicionales: {string.Join(", ", notification.Data.Select(kv => $"{kv.Key}: {kv.Value}"))}");

                bool notificationSent = await SendNotificationAsync(notification);

                if (notificationSent)
                {
                    Console.WriteLine("[SUCCESS] ✅ Notificación enviada correctamente.");
                }
                else
                {
                    Console.WriteLine("[ERROR] ❌ No se pudo enviar la notificación al topic.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EXCEPTION] ⚠️ Error al enviar la notificación: {ex.Message}");
            }
        }

    }
}