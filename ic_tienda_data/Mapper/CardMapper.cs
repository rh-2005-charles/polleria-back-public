using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
    public static class CardMapper
    {
        public static CardResponse MapCardTo(this Card card, List<int> productIds)
        {
            return new CardResponse
            {
                Id = card.Id,
                Name = card.Name,
                StartTime = card.StartTime,
                EndTime = card.EndTime,
                State = card.State,
                DayAvailable = card.DayAvailable,
                ProductIds = productIds,
            };
        }

        public static Card ToCardMap(this CardRequest cardRequest)
        {
            return new Card
            {
                //Id = cardRequest.Id,
                Name = cardRequest.Name,
                StartTime = cardRequest.StartTime,
                EndTime = cardRequest.EndTime,
                State = cardRequest.State,
                DayAvailable = cardRequest.DayAvailable,
            };
        }

        public static void MapUpdateFrom(this Card card, CardRequest cardRequest)
        {
            card.Name = cardRequest.Name;
            card.StartTime = cardRequest.StartTime;
            card.EndTime = cardRequest.EndTime;
            card.State = cardRequest.State;
            card.DayAvailable = cardRequest.DayAvailable;
        }

        public static bool HasChanges(this Card card, CardRequest cardRequest, List<int> currentProductIds)
        {
            return card.Name != cardRequest.Name ||
                   card.StartTime != cardRequest.StartTime ||
                   card.EndTime != cardRequest.EndTime ||
                   card.State != cardRequest.State ||
                   !card.DayAvailable.SequenceEqual(cardRequest.DayAvailable) ||
                   !currentProductIds.SequenceEqual(cardRequest.ProductIds ?? new List<int>());
        }

        public static ProductResponse MapToProductResponse(this Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                DiscountId = product.DiscountId,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                State = product.State,
                ImgPath = product.ImgUrl,
                DiscountedPrice = product.Discount != null ? product.Price * (1 - product.Discount.Percentage / 100) : (decimal?)null,
                Percentage = product.Discount?.Percentage,
            };
        }
    }
}