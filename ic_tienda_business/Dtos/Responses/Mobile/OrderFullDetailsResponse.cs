using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses.Mobile
{
    public class OrderFullDetailsResponse
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string? PaymentType { get; set; }
        public string? ReceiptType { get; set; }
        public decimal? PriceShipping { get; set; }
        public decimal TotalAmount { get; set; }
        public string? State { get; set; }
        public string? Location { get; set; }
        public string? Reference { get; set; }
        public string? Lat { get; set; }
        public string? Lng { get; set; }

        public List<OrderDetailDto>? Details { get; set; }
        public CustomerDto? Customer { get; set; }
    }

    public class OrderDetailDto
    {
        public string? ProductName { get; set; }
        public string? Comment { get; set; }
        public int ProductQuantity { get; set; }
        public decimal ProductPrice { get; set; }
        public decimal SubTotal { get; set; }
        public string? Options { get; set; }
    }

    public class CustomerDto
    {
        public string? Names { get; set; }
        public string? PhoneN { get; set; }
    }
}