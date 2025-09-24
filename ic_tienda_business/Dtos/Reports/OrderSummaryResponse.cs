using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Reports
{
    public class OrderSummaryResponse
    {
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
    }

    // DTO para el top de opciones
    public class TopOptionsResponse
    {
        public string OptionName { get; set; } = string.Empty;
        public string OptionValue { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public int TotalOrders { get; set; }
    }
}