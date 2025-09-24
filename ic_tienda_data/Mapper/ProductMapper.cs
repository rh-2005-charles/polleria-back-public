using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
#pragma warning disable CS8602
    public static class ProductMapper
    {
        public static List<AllOptionResponse> MapOptionToResponse(List<OptionProduct> optionProducts)
        {
            return optionProducts
                .Select(ogp => new AllOptionResponse
                {
                    Id = ogp.Option.Id,
                    Name = ogp.Option.Name,
                    IsMultiple = ogp.Option.IsMultiple,
                    OptionRes = ogp.Option.OptionDetails.Select(option => new OptionDetailResponse
                    {
                        Id = option.Id,
                        Name = option.Name,
                        Price = option.Price,
                        OptionId = option.OptionId
                    }).ToList()
                }).ToList();
        }

        public static List<CardavailableResponse> MapCardToResponse(List<CardProduct> cardProducts)
        {
            return cardProducts
                .Select(mcp => new CardavailableResponse
                {
                    Name = mcp.Card.Name,
                    StartTime = mcp.Card.StartTime,
                    EndTime = mcp.Card.EndTime,
                    State = mcp.Card.State,
                    DayAvailable = mcp.Card.DayAvailable
                }).ToList();
        }

        public static (decimal? discountedPrice, decimal? percentage) CalculateDiscountedPrice(Product product)
        {
            decimal? discountedPrice = null;
            decimal? percentage = null;

            if (product.Discount != null)
            {
                percentage = product.Discount.Percentage;
                discountedPrice = product.Price * (1 - percentage.Value / 100);
            }

            return (discountedPrice, percentage);
        }

        public static ProductResponse MapToProductResponse(Product product, List<AllOptionResponse> optionGroups,
        List<CardavailableResponse> menuCards)
        {
            var (discountedPrice, percentage) = CalculateDiscountedPrice(product);

            return new ProductResponse
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name,
                DiscountId = product.DiscountId,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                State = product.State,
                ImgPath = product.ImgUrl,
                DiscountedPrice = discountedPrice,
                Percentage = percentage,
                OptionGroups = optionGroups,
                MenuCards = menuCards
            };
        }

        public static Product ToProductMap(this ProductRequest productRequest)
        {
            return new Product
            {
                Name = productRequest.Name,
                Description = productRequest.Description,
                Price = productRequest.Price,
                Stock = productRequest.Stock,
                State = productRequest.State,
                CategoryId = productRequest.CategoryId,
                DiscountId = productRequest.DiscountId,
            };
        }

        public static ProductResponse ToProductResponseMap(this Product product)
        {
            var (discountedPrice, percentage) = ProductMapper.CalculateDiscountedPrice(product);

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
                DiscountedPrice = discountedPrice,
                Percentage = percentage
            };
            throw new InvalidOperationException("No se detectaron cambios.");
        }

        public static bool HasChanges(this Product product, ProductRequest productRequest, List<int> currentOptionIds)
        {
            return product.Name != productRequest.Name ||
                   product.Description != productRequest.Description ||
                   product.Price != productRequest.Price ||
                   product.Stock != productRequest.Stock ||
                   product.State != productRequest.State ||
                  (productRequest.ImgPath != null && productRequest.ImgPath.Length > 0) ||
                   product.CategoryId != productRequest.CategoryId ||
                   product.DiscountId != productRequest.DiscountId ||
                   !currentOptionIds.SequenceEqual(productRequest.OptionIds ?? new List<int>());
        }

        public static void MapUpdateFrom(this Product product, ProductRequest productRequest)
        {
            product.Name = productRequest.Name;
            product.Description = productRequest.Description;
            product.Price = productRequest.Price;
            product.Stock = productRequest.Stock;
            product.State = productRequest.State;
        }
#pragma warning restore CS8602

    }
}