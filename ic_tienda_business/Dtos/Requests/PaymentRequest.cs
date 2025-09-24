using Microsoft.AspNetCore.Http;

namespace ic_tienda_business.Dtos.Requests
{
    public class PaymentRequest
    {
        public int OrderId { get; set; }
        public string? Type { get; set; }
        public IFormFile? Voucher { get; set; }
        public string? VoucherReference { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime Date { get; set; }
    }
}