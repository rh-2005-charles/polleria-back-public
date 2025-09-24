using System;
using System.Collections.Generic;


namespace ic_tienda_business.Dtos.Responses
{
    public class PaymentResponse
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string? Type { get; set; }
        public string? Voucher { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime Date { get; set; }
    }
}