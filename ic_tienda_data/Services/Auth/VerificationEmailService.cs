using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace ic_tienda_data.Services.Auth
{
    public class VerificationEmailService
    {
        private readonly IConfiguration _configuration;
        public VerificationEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendVerificationCodeAsync(string email, string code)
        {
            try
            {

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Polleria Rivera", _configuration["Email:UserName"]));
                message.To.Add(new MailboxAddress("", email));
                message.Subject = "Código de Verificación - Polleria Rivera";

                message.Body = new TextPart("html")
                {
                    Text = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <h2 style='color: #d9230f;'>Polleria Rivera</h2>
                    <p>Hemos detectado un intento de inicio de sesión en tu cuenta.</p>
                    <p>Por favor utiliza el siguiente código de verificación:</p>
                    
                    <div style='background: #f5f5f5; padding: 15px; margin: 20px 0; 
                                border-radius: 5px; text-align: center; font-size: 24px; 
                                font-weight: bold; letter-spacing: 2px;'>
                        {code}
                    </div>
                    
                    <p>Este código es válido por 10 minutos.</p>
                    <p>Si no has intentado iniciar sesión, por favor ignora este mensaje o contacta con nuestro soporte.</p>
                    
                    <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;'>
                    
                    <p style='font-size: 12px; color: #777;'>
                        Por seguridad, nunca compartas este código con nadie.
                    </p>
                </div>"
                };

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(
                        _configuration["Email:Host"],
                        int.Parse(_configuration["Email:Port"]),
                        MailKit.Security.SecureSocketOptions.SslOnConnect);

                    await client.AuthenticateAsync(
                        _configuration["Email:UserName"],
                        _configuration["Email:Password"]);

                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}