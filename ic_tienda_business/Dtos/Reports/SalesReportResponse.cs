using System.Text.Json.Serialization;

namespace ic_tienda_business.Dtos.Reports
{
    public class SalesReportResponse
    {
        public DateTime Date { get; set; }
        public string Period { get; set; } // "Diario", "Semanal", "Mensual"
        public int TotalOrders { get; set; }
        public decimal TotalSales { get; set; }
        public decimal AverageOrderValue { get; set; }
        public string MostUsedPaymentMethod { get; set; }
        public int UniqueCustomers { get; set; }
    }

    public class SalesExcelReportResponse
    {
        public decimal TotalSales { get; set; }
        public int TotalOrders { get; set; }
        public List<OrderReportDto> Orders { get; set; } = new List<OrderReportDto>();
    }

    public class OrderReportDto
    {
        public int OrderId { get; set; }
        public DateTime Date { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PaymentType { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal? PriceShipping { get; set; }
        public List<OrderDetailReportDto> OrderDetails { get; set; } = new List<OrderDetailReportDto>();
    }

    public class OrderDetailReportDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
        public string? Comment { get; set; }
        public List<OptionItemReport> Options { get; set; } = new List<OptionItemReport>();
    }

    public class OptionItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }
    }

    public class OptionItemReport : OptionItem
    {
        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;
    }


}