using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
    public static class OptionDetailMapper
    {
        public static OptionDetailResponse MapOptionDetailTo(this OptionDetail optionDetail)
        {
            return new OptionDetailResponse
            {
                Id = optionDetail.Id,
                Name = optionDetail.Name,
                Price = optionDetail.Price,
                OptionId = optionDetail.OptionId,
            };
        }

        public static OptionDetail ToOptionDetailMap(this OptionDetailRequest optionDetailRequest)
        {
            return new OptionDetail
            {
                //Id = optionDetailRequest.Id,
                Name = optionDetailRequest.Name,
                Price = optionDetailRequest.Price,
                OptionId = optionDetailRequest.OptionId,
            };
        }

        public static bool HasChanges(this OptionDetail optionDetail, OptionDetailRequest optionDetailRequest)
        {
            return optionDetail.Name != optionDetailRequest.Name ||
                   optionDetail.Price != optionDetailRequest.Price ||
                   optionDetail.OptionId != optionDetailRequest.OptionId;
        }

        public static void MapUpdateFrom(this OptionDetail optionDetail, OptionDetailRequest optionDetailRequest)
        {
            optionDetail.Name = optionDetailRequest.Name;
            optionDetail.Price = optionDetailRequest.Price;
            optionDetail.OptionId = optionDetailRequest.OptionId;
        }

        public static List<OptionDetailResponse> MapOptionDetailsTo(this IEnumerable<OptionDetail> optionDetails)
        {
            return optionDetails.Select(optionDetail => optionDetail.MapOptionDetailTo()).ToList();
        }
    }
}