using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests
{
    public class ReceiptRequest
    {
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public int CompanyId { get; set; }
        public string? ReceiptType { get; set; }
        public decimal Amount { get; set; }
        public decimal? Igv { get; set; }
        public decimal Total { get; set; }
        public string? State { get; set; }
        public string? ReceiptNumber { get; set; }
        public DateTime IssueDate { get; set; }

        public string? PdfUrl { get; set; }
    }

    public class ReceiptDetailRequest
    {
        public int Quantity { get; set; }
        public string? NameProduct { get; set; }
        public string? Comments { get; set; }
        public string? Options { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal { get; set; }

    }
    public class UpdateReceiptRequest
    {
        public int Id { get; set; }
        public string? State { get; set; }
    }
}