using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests
{
    public class OptionDetailRequest
    {
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public int OptionId { get; set; }
    }
}