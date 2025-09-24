using Microsoft.AspNetCore.Http;

namespace ic_tienda_business.Dtos.Requests
{
    public class ProductRequest
    {
        public int? CategoryId { get; set; }
        public int? DiscountId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
        public bool? State { get; set; }
        public IFormFile? ImgPath { get; set; }
        public List<int>? OptionIds { get; set; }
    }

    public class ProductStatusUpdateRequest
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        //public bool State { get; set; }
    }
}