using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices
{
    public interface IProductService
    {
        Task<ProductResponse> GetByIdAsync(int id);
        Task<ProductResponse> AddAsync(ProductRequest productRequest);
        Task UpdateAsync(int id, ProductRequest productRequest);
        Task<PaginatedResponse<ProductResponse>> GetAllAsync(QueryObject query);
        Task DeleteAsync(int id);
        Task<bool> UpdateStatusAsync(int id, ProductStatusUpdateRequest productStatusUpdateRequest);
        Task<PaginatedResponse<ProductResponse>> GetAllProductDiscountAsync(QueryPagined query);
        Task<PaginatedResponseProduct<ProductResponse>> GetAllProductInCardAsync(CardQueryObject query);
        Task<bool> ProductAvailableAsync(int id);
    }
}