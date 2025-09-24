using System.Text.Json;
using ic_tienda_business.Dtos.Reports;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper.Reports
{
    public static class OrderReportMapper
    {

        public static OrderReportDto MapOrderDto(Order order)
        {
            return new OrderReportDto
            {
                OrderId = order.Id,
                Date = order.Date,
                CustomerName = order.Customer.CustomerDetail.Names,
                PaymentType = order.PaymentType,
                PriceShipping = order.PriceShipping,
                TotalAmount = order.TotalAmount,
                OrderDetails = order.OrderDetails.Select(MapOrderDetailDto).ToList()
            };
        }


        public static OrderDetailReportDto MapOrderDetailDto(OrderDetail orderDetail)
        {
            return new OrderDetailReportDto
            {
                ProductId = orderDetail.ProductId,
                ProductName = orderDetail.ProductName,
                Quantity = orderDetail.ProductQuantity,
                UnitPrice = orderDetail.ProductPrice,
                SubTotal = orderDetail.SubTotal,
                Comment = orderDetail.Comment,
                Options = DeserializeOptions(orderDetail.Options)
            };
        }

        public static List<OptionItemReport> DeserializeOptions(string? optionsJson)
        {
            if (string.IsNullOrEmpty(optionsJson))
                return new List<OptionItemReport>();
            try
            {
                var optionsDict = JsonSerializer.Deserialize<Dictionary<string, List<OptionItem>>>(optionsJson);
                return optionsDict?
                    .SelectMany(category => category.Value
                        .Select(item => new OptionItemReport
                        {
                            Category = category.Key,
                            Name = item.Name,
                            Price = item.Price,
                            Quantity = item.Quantity
                        }))
                    .ToList() ?? new List<OptionItemReport>();
            }
            catch (JsonException)
            {
                return new List<OptionItemReport>();
            }
        }
    }
}