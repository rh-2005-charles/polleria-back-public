using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices.Images;
using ic_tienda_data.Mapper;
using ic_tienda_data.sources.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly IcTiendaDbContext _context;
        private readonly IImageServiceLocal _image;
        public PaymentRepository(IcTiendaDbContext context, IImageServiceLocal imageServiceLocal)
        {
            _context = context;
            _image = imageServiceLocal;
        }

        public async Task<PaymentResponse> AddAsync(PaymentRequest paymentRequest)
        {
            // Validar que al menos uno de los campos sea proporcionado
            if (paymentRequest.Voucher == null && paymentRequest.TotalAmount == null)
            {
                throw new ArgumentException("Al menos uno de los campos 'Voucher' o 'TotalAmount' es requerido.");
            }

            string? fileName = "";
            // string? fileName = null;

            if (paymentRequest.Type?.ToLower() == "yape")
            {
                if (paymentRequest.Voucher == null)
                {
                    throw new ArgumentException("El campo 'Voucher' es requerido para pagos Yape.");
                }

                // Guardar la imagen utilizando el servicio de imágenes
                fileName = await _image.SaveImageAsync(paymentRequest.Voucher);
            }
            else if (paymentRequest.Voucher != null)
            {
                throw new ArgumentException("Solo pagos Yape requieren subir un comprobante.");
            }

#pragma warning disable CS8604

            // Crear la entidad de pago
            var payment = paymentRequest.ToEntity(fileName);

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return payment.PaymentResponseMap();
        }

#pragma warning restore CS8604

        public async Task<PaymentResponse> GetByIdAsync(int id)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null) throw new KeyNotFoundException($"El pago con ID {id} no fue encontrado.");

            return payment.PaymentResponseMap();
        }

        public async Task<PaymentResponse> GetByIdOrderAsync(int orderId)
        {
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId);

            if (payment == null) throw new Exception("No hay pagos para la orden especificada.");

            return payment.PaymentResponseMap();
        }
    }
}