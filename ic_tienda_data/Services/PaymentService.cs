using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        public PaymentService(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        public async Task<PaymentResponse> AddAsync(PaymentRequest paymentRequest)
        {
            return await _paymentRepository.AddAsync(paymentRequest);
        }

        public async Task<PaymentResponse> GetByIdAsync(int id)
        {
            return await _paymentRepository.GetByIdAsync(id);
        }

        public async Task<PaymentResponse> GetByIdOrderAsync(int orderId)
        {
            return await _paymentRepository.GetByIdOrderAsync(orderId);
        }
    }
}