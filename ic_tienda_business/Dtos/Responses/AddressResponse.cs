using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses
{
    public class AddressResponse
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string? Location { get; set; }
        public string? Lat { get; set; }
        public string? Lng { get; set; }
        public string? Reference { get; set; }
        public decimal Distance { get; set; }
    }
}