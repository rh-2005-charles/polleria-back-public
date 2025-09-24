using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace ic_tienda_data.Services
{
    public class ReceiptService : IReceiptService
    {
        private readonly IReceiptRepository _receiptRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IConfiguration _configuration;
        public ReceiptService(IReceiptRepository receiptRepository, ICustomerRepository customerRepository, IConfiguration configuration)
        {
            _receiptRepository = receiptRepository;
            _customerRepository = customerRepository;
            _configuration = configuration;
        }

        public async Task<ReceiptResponse> AddAsync(ReceiptRequest receiptRequest)
        {
            return await _receiptRepository.AddAsync(receiptRequest);
        }

        public async Task<PaginatedResponse<ReceiptResponse>> GetAllAsync(QueryObjectReceipt query)
        {
            return await _receiptRepository.GetAllAsync(query);
        }

        public async Task<ReceiptResponse> GetByIdAsync(int id)
        {
            return await _receiptRepository.GetByIdAsync(id);
        }

        public async Task<ReceiptResponse> GetByOrderIdAsync(int orderId)
        {
            return await _receiptRepository.GetByOrderIdAsync(orderId);
        }

        public async Task<string> GetNextReceiptNumberAsync(string type)
        {
            return await _receiptRepository.GetNextReceiptNumberAsync(type);
        }

        public async Task<string?> GetPdfUrlAsync(int orderId)
        {
            return await _receiptRepository.GetPdfUrlAsync(orderId);
        }

        public async Task SendReceiptEmailAsync(int customerId, IFormFile file)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            var customerDetail = await _customerRepository.GetCustomerDetailsAsync(customerId);

            if (customer == null) throw new InvalidOperationException($"No se encontró un cliente con ID {customerId}.");

            // Envía el correo utilizando el email del cliente
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Polleria Rivera", _configuration["Email:UserName"]));
            message.To.Add(new MailboxAddress("", customer.Email)); // Usa el correo del cliente
            message.Subject = "Tu Recibo";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.TextBody = $"Estimado/a {customerDetail.Names},\n\n" +
                    "Gracias por su compra. Adjunto a este correo encontrará su recibo.\n\n" +
                    "Si tiene alguna pregunta o necesita asistencia adicional, no dude en contactarnos.\n\n" +
                    "Atentamente,\n" +
                    "[Polleria Rivera]";

            // Cargar el archivo como adjunto
            if (file != null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    bodyBuilder.Attachments.Add(file.FileName, memoryStream.ToArray(), ContentType.Parse("application/pdf"));
                }
            }

            message.Body = bodyBuilder.ToMessageBody();

#pragma warning disable CS8604
            // SmtpClient03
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

        public async Task<ReceiptResponse> UpdateAsync(int id, UpdateReceiptRequest updateReceiptRequest)
        {
            return await _receiptRepository.UpdateAsync(id, updateReceiptRequest);
        }
    }
}