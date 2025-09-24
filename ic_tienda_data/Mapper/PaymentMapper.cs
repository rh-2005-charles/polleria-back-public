using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
    public static class PaymentMapper
    {
        public static PaymentResponse PaymentResponseMap(this Payment payment)
        {
            return new PaymentResponse
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Type = payment.Type,
                Voucher = payment.Voucher,
                TotalAmount = payment.TotalAmount,
                Date = payment.Date,
            };
        }

        public static Payment ToEntity(this PaymentRequest paymentRequest, string fileName)
        {
            return new Payment
            {
                OrderId = paymentRequest.OrderId,
                Type = paymentRequest.Type,
                //Voucher = fileName,
                Voucher = paymentRequest.Type?.ToLower() == "yape" ? fileName : paymentRequest.VoucherReference,
                TotalAmount = paymentRequest.TotalAmount,
                Date = DateTime.UtcNow
            };
        }
    }
}