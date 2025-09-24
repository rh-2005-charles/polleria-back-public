using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
    public static class OptionMapper
    {
        public static OptionResponse MapOptionTo(this Option option)
        {
            return new OptionResponse
            {
                Id = option.Id,
                Name = option.Name,
                IsMultiple = option.IsMultiple,
            };
        }

        public static OptionAndDetailResponse MapOptionDetailTo(this Option option)
        {
            return new OptionAndDetailResponse
            {
                Id = option.Id,
                Name = option.Name,
                IsMultiple = option.IsMultiple,
                OptionDetails = option.OptionDetails?.Select(od => new OptionDetailResponse
                {
                    Id = od.Id,
                    Name = od.Name,
                    Price = od.Price,
                    OptionId = od.OptionId
                }).ToList() ?? new List<OptionDetailResponse>()
            };
        }

        public static Option ToOptionMap(this OptionRequest optionRequest)
        {
            return new Option
            {
                //Id = optionRequest.Id,
                Name = optionRequest.Name,
                IsMultiple = optionRequest.IsMultiple,
            };
        }

        public static bool HasChanges(this Option option, OptionRequest optionRequest)
        {
            return option.Name != optionRequest.Name ||
                   option.IsMultiple != optionRequest.IsMultiple;

        }

        public static void MapUpdateFrom(this Option option, OptionRequest optionRequest)
        {
            option.Name = optionRequest.Name;
            option.IsMultiple = optionRequest.IsMultiple;
        }

        public static List<OptionResponse> MapOptionsTo(this IEnumerable<Option> options)
        {
            return options.Select(option => option.MapOptionTo()).ToList();
        }
    }
}