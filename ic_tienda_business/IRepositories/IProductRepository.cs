using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories
{
    public interface IProductRepository
    {
        Task<ProductResponse> GetByIdAsync(int id);
        Task<ProductResponse> AddAsync(ProductRequest productRequest);
        Task<ProductResponse> UpdateAsync(int id, ProductRequest productRequest);
        Task<PaginatedResponse<ProductResponse>> GetAllAsync(QueryObject query);
        Task DeleteAsync(int id);
        Task<bool> UpdateStatusAsync(int id, ProductStatusUpdateRequest productStatusUpdateRequest);
        Task<PaginatedResponse<ProductResponse>> GetAllProductDiscountAsync(QueryPagined query);
        Task<PaginatedResponseProduct<ProductResponse>> GetAllProductInCardAsync(CardQueryObject query);
        Task<bool> ProductAvailableAsync(int id);
    }
}