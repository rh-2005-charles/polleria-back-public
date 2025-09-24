using Microsoft.AspNetCore.Http;

namespace ic_tienda_business.IServices.Images
{
    public interface IImageServiceLocal
    {
        Task<string> SaveImageAsync(IFormFile file);
    }
}