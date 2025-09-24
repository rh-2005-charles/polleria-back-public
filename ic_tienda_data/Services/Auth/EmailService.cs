using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace ic_tienda_data.Services.Auth
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /* public async Task SendVerificationEmailAsync(string email, string token)
        {
            var baseUrl = _configuration["Message:RegisterMessage"];

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Polleria Rivera", _configuration["Email:UserName"]));
            message.To.Add(new MailboxAddress("", email));
            message.Subject = "Confirmación de tu correo";

            message.Body = new TextPart("html")
            {
                Text = $"Estimado/a,\n\n" +
               "Gracias por registrarse en nuestra página. Para completar su registro, por favor verifique su correo haciendo clic en el siguiente enlace:\n\n" +
               $"<a href='{baseUrl}/confirmacion-email?token={token}'>Verificar mi correo</a>\n\n" +
               "Si no se registró en nuestra página, puede ignorar este mensaje.\n\n" +
               "Atentamente,\n" +
               "[Polleria Rivera]"
            };

#pragma warning disable CS8604
            // SmtpClient01
            using (var client = new SmtpClient())
            {
                client.Connect(_configuration["Email:Host"], int.Parse(_configuration["Email:Port"]),
                    MailKit.Security.SecureSocketOptions.SslOnConnect);
                //client.Connect(_configuration["Email:Host"], int.Parse(_configuration["Email:Port"]), MailKit.Security.SecureSocketOptions.StartTls);
                client.Authenticate(_configuration["Email:UserName"], _configuration["Email:Password"]);

                await client.SendAsync(message);
                client.Disconnect(true);
            }
#pragma warning restore CS8604
        }
 */

        public async Task SendVerificationEmailAsync(string email, string code)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Polleria Rivera", _configuration["Email:UserName"]));
            message.To.Add(new MailboxAddress("", email));
            message.Subject = "Código de verificación";

            message.Body = new TextPart("html")
            {
                Text = $@"
            <h2>Verificación de correo electrónico</h2>
            <p>Estimado/a,</p>
            <p>Su código de verificación es: <strong>{code}</strong></p>
            <p>Este código expirará en 15 minutos.</p>
            <p>Si no solicitó esta verificación, puede ignorar este mensaje.</p>
            <br>
            <p>Atentamente,<br>Polleria Rivera</p>
        "
            };

            using (var client = new SmtpClient())
            {
                client.Connect(_configuration["Email:Host"],
                    int.Parse(_configuration["Email:Port"]),
                    SecureSocketOptions.SslOnConnect);
                client.Authenticate(_configuration["Email:UserName"], _configuration["Email:Password"]);
                await client.SendAsync(message);
                client.Disconnect(true);
            }
        }

        public async Task SendPasswordResetEmailAsync(string email, string code)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Polleria Rivera", _configuration["Email:UserName"]));
            message.To.Add(new MailboxAddress("", email));
            message.Subject = "Restablecimiento de contraseña";

            message.Body = new TextPart("html")
            {
                Text = $@"
            <h2>Restablecer contraseña</h2>
            <p>Estimado/a,</p>
            <p>Su código para restablecer la contraseña es: <strong>{code}</strong></p>
            <p>Este código expirará en 10 minutos.</p>
            <p>Si no solicitó restablecer su contraseña, puede ignorar este mensaje.</p>
            <br>
            <p>Atentamente,<br>Polleria Rivera</p>
        "
            };

            using (var client = new SmtpClient())
            {
                client.Connect(_configuration["Email:Host"],
                    int.Parse(_configuration["Email:Port"]),
                    SecureSocketOptions.SslOnConnect);
                client.Authenticate(_configuration["Email:UserName"], _configuration["Email:Password"]);
                await client.SendAsync(message);
                client.Disconnect(true);
            }
        }
    }
}