using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses
{
    public class CustomerDetailResponse
    {
        public int Id { get; set; }
        public string? CustomerType { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentNumber { get; set; }
        public string? Names { get; set; }
        public string? PhoneN { get; set; }
        public string? FiscalAddress { get; set; }
        public int CustomerId { get; set; }
    }
}