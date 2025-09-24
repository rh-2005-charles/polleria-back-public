using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper.Mobile
{
    public static class OrderMobileMapper
    {
        public static OrderFullDetailsResponse ToOrderFullDetailsResponse(this Order o)
        {
            return new OrderFullDetailsResponse
            {
                Id = o.Id,
                Date = o.Date,
                PaymentType = o.PaymentType,
                ReceiptType = o.ReceiptType,
                PriceShipping = o.PriceShipping,
                TotalAmount = o.TotalAmount,
                State = o.State,
                Location = o.Location,
                Reference = o.Reference,
                Lat = o.Lat,
                Lng = o.Lng,
                Details = o.OrderDetails.Select(d => new OrderDetailDto
                {
                    ProductName = d.ProductName,
                    Comment = d.Comment,
                    ProductQuantity = d.ProductQuantity,
                    ProductPrice = d.ProductPrice,
                    SubTotal = d.SubTotal,
                    Options = d.Options
                }).ToList(),
                Customer = new CustomerDto
                {
#pragma warning disable CS8602
                    Names = o.Customer.CustomerDetail.Names,
#pragma warning restore CS8602
                    PhoneN = o.Customer.CustomerDetail.PhoneN
                }
            };
        }
    }
}