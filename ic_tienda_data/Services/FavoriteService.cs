using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepository _favoriteRepository;
        public FavoriteService(IFavoriteRepository favoriteRepository)
        {
            _favoriteRepository = favoriteRepository;
        }

        public Task AddAsync(FavoriteRequest favoriteRequest)
        {
            return _favoriteRepository.AddAsync(favoriteRequest);
        }

        public Task DeleteAsync(FavoriteRequest favoriteRequest)
        {
            return _favoriteRepository.DeleteAsync(favoriteRequest);
        }

        public async Task<PaginatedResponse<ProductResponse>> GetFavoritesByCustomerIdAsync(QueryObjectCustomer query)
        {
            return await _favoriteRepository.GetFavoritesByCustomerIdAsync(query);
        }

        public async Task<bool> IsProductFavoriteAsync(int customerId, int productId)
        {
            return await _favoriteRepository.IsProductFavoriteAsync(customerId, productId);
        }
    }
}