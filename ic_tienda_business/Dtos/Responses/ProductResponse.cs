using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int? DiscountId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
        public bool? State { get; set; }
        public string? ImgPath { get; set; }

        public decimal? DiscountedPrice { get; set; }
        public decimal? Percentage { get; set; }
        public List<AllOptionResponse> OptionGroups { get; set; } = new List<AllOptionResponse>(); // List of associated Option Groups
        //public ICollection<MenuCardavailableDto> MenuCards { get; set; } = new List<MenuCardavailableDto>();
        public ICollection<CardavailableResponse> MenuCards { get; set; } = new List<CardavailableResponse>();
    }

    public class AllOptionResponse
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public bool? IsMultiple { get; set; }

        public ICollection<OptionDetailResponse> OptionRes { get; set; } = new List<OptionDetailResponse>();  // List of options in this group
    }

    public class ProductStatusUpdateResponse
    {
        public int Id { get; set; }
        public bool State { get; set; }
    }
}