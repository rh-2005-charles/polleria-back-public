using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Reports
{
    public class TopCustomersResponse
    {
        public int CustomerId { get; set; }
        public string? Email { get; set; }
        public int TotalOrders { get; set; } // Cantidad de pedidos
        public decimal TotalSpent { get; set; } // Gasto total
        public DateTime? LastOrderDate { get; set; } // Fecha del último pedido
    }
}