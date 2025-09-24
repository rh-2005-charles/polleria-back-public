using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices
{
    public interface IFavoriteService
    {
        Task AddAsync(FavoriteRequest favoriteRequest);
        Task DeleteAsync(FavoriteRequest favoriteRequest);
        Task<PaginatedResponse<ProductResponse>> GetFavoritesByCustomerIdAsync(QueryObjectCustomer query);
        Task<bool> IsProductFavoriteAsync(int customerId, int productId);
    }
}