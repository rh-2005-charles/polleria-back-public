using System;

namespace ic_tienda_business.Dtos.Reports
{
    public class TopSoldProductsResponse
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int TotalQuantitySold { get; set; } // cantidad total vendida
        public decimal TotalRevenue { get; set; } // ingresos totales
        public decimal AveragePrice { get; set; } // precio medio
    }
}