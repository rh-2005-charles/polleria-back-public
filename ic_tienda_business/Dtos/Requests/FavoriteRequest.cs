using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests
{
    public class FavoriteRequest
    {
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
    }
}