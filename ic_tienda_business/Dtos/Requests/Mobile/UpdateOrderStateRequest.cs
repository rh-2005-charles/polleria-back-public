using Microsoft.AspNetCore.Http;

namespace ic_tienda_business.Dtos.Requests.Mobile
{
    public class UpdateOrderStateRequest
    {
        public string NewState { get; set; }
        public string? MessageStatus { get; set; }
    }

    public class UpdateOrderImageRequest
    {
        public IFormFile? ImgPath { get; set; }
    }
}