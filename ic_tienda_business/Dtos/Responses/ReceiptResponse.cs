using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses
{
    public class ReceiptResponse
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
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

        //public List<ReceiptResponse>? ReceiptResponses { get; set; }
        public List<ReceiptDetailResponse>? ReceiptDetailResponses { get; set; }
    }

    public class ReceiptDetailResponse
    {
        public int ProductQuantity { get; set; }
        public string? ProductName { get; set; }
        public string? Comment { get; set; }
        public string? Options { get; set; }
        public decimal ProductPrice { get; set; }
        public decimal SubTotal { get; set; }
    }

    public class UpdateReceiptResponse
    {
        public int Id { get; set; }
        public string? State { get; set; }
    }
}