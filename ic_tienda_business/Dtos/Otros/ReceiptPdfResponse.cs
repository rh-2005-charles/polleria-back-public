using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Responses;

namespace ic_tienda_business.Dtos.Otros
{
    public class ReceiptPdfResponse
    {
        public ReceiptResponse Receipt { get; set; }
        public OrderResponse Order { get; set; }
        public CustomerDetailResponse Customer { get; set; }
        public CompanyResponse Company { get; set; }
        public IEnumerable<OrderDetailResponse> OrderDetails { get; set; }

        public string? PdfUrl { get; set; }
        public string? XmlUrl { get; set; }
        public string? CdrUrl { get; set; }
    }
}