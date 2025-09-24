using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;

namespace ic_tienda_business.IRepositories
{
    public interface IPaymentRepository
    {
        Task<PaymentResponse> GetByIdAsync(int id);
        Task<PaymentResponse> GetByIdOrderAsync(int orderId);
        Task<PaymentResponse> AddAsync(PaymentRequest paymentRequest);
    }
}