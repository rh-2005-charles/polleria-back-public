using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class OptionDetailService : IOptionDetailService
    {
        private readonly IOptionDetailRepository _optionDetailRepository;
        public OptionDetailService(IOptionDetailRepository optionDetailRepository)
        {
            _optionDetailRepository = optionDetailRepository;
        }

        public async Task<OptionDetailResponse> AddAsync(OptionDetailRequest optionDetailRequest)
        {
            return await _optionDetailRepository.AddAsync(optionDetailRequest);
        }

        public async Task DeleteAsync(int id)
        {
            await _optionDetailRepository.DeleteAsync(id);
        }

        public async Task<PaginatedResponse<OptionDetailResponse>> GetAllAsync(QueryObject query)
        {
            return await _optionDetailRepository.GetAllAsync(query);
        }

        public async Task<OptionDetailResponse> GetByIdAsync(int id)
        {
            return await _optionDetailRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(int id, OptionDetailRequest optionDetailRequest)
        {
            await _optionDetailRepository.UpdateAsync(id, optionDetailRequest);
        }
    }
}