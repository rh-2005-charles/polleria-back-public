using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
    public static class DiscountMapper
    {
        public static DiscountResponse MapDiscountTo(this Discount discount)
        {
            return new DiscountResponse
            {
                Id = discount.Id,
                Name = discount.Name,
                Percentage = discount.Percentage,
                StartDate = discount.StartDate,
                EndDate = discount.EndDate
            };
        }

        public static Discount ToDiscountMap(this DiscountRequest discountRequest)
        {
            return new Discount
            {
                //Id = discountRequest.Id,
                Name = discountRequest.Name,
                Percentage = discountRequest.Percentage,
                StartDate = discountRequest.StartDate,
                EndDate = discountRequest.EndDate
            };
        }

        public static bool HasChanges(this Discount discount, DiscountRequest discountRequest)
        {
            return discount.Name != discountRequest.Name ||
                   discount.Percentage != discountRequest.Percentage ||
                   discount.StartDate != discountRequest.StartDate ||
                   discount.EndDate != discountRequest.EndDate;
        }

        public static void MapUpdateFrom(this Discount discount, DiscountRequest discountRequest)
        {
            discount.Name = discountRequest.Name;
            discount.Percentage = discountRequest.Percentage;
            discount.StartDate = discountRequest.StartDate;
            discount.EndDate = discountRequest.EndDate;
        }

        // Puedes agregar más mapeos si necesitas
        public static List<DiscountResponse> MapDiscountsTo(this IEnumerable<Discount> discounts)
        {
            return discounts.Select(discount => discount.MapDiscountTo()).ToList();
        }
    }
}