using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests
{
    public class OptionRequest
    {
        public string? Name { get; set; }
        public bool? IsMultiple { get; set; }
    }
}