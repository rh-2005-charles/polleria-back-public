using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class DiscountService : IDiscountService
    {
        private readonly IDiscountRepository _discountRepository;
        public DiscountService(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
        }

        public async Task<DiscountResponse> AddAsync(DiscountRequest discountRequest)
        {
            return await _discountRepository.AddAsync(discountRequest);
        }

        public async Task DeleteAsync(int id)
        {
            await _discountRepository.DeleteAsync(id);
        }

        public async Task<PaginatedResponse<DiscountResponse>> GetAllAsync(QueryObject query)
        {
            return await _discountRepository.GetAllAsync(query);
        }

        public async Task<DiscountResponse> GetByIdAsync(int id)
        {
            return await _discountRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(int id, DiscountRequest discountRequest)
        {
            await _discountRepository.UpdateAsync(id, discountRequest);
        }
    }
}