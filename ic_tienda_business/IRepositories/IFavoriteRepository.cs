using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories
{
    public interface IFavoriteRepository
    {
        Task AddAsync(FavoriteRequest favoriteRequest);
        Task DeleteAsync(FavoriteRequest favoriteRequest);

        Task<PaginatedResponse<ProductResponse>> GetFavoritesByCustomerIdAsync(QueryObjectCustomer query);

        // Task<(IEnumerable<ProductDto> Items, int TotalCount)> GetFavoritesByCustomerIdAsync(
        //     int customerId,
        //     string? search = null,
        //     int pageNumber = 1,
        //     int pageSize = 10,
        //     string sortBy = "id",
        //     bool ascending = false);
        // Verifica si un producto es favorito de un cliente.
        Task<bool> IsProductFavoriteAsync(int customerId, int productId);
    }
}