using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses
{
    public class FavoriteResponse
    {
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
    }
}