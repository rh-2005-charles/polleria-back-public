using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class OptionService : IOptionService
    {
        private readonly IOptionRepository _optionRepository;
        public OptionService(IOptionRepository optionRepository)
        {
            _optionRepository = optionRepository;
        }

        public async Task<OptionResponse> AddAsync(OptionRequest optionRequest)
        {
            return await _optionRepository.AddAsync(optionRequest);
        }

        public async Task DeleteAsync(int id)
        {
            await _optionRepository.DeleteAsync(id);
        }

        public async Task<PaginatedResponse<OptionResponse>> GetAllAsync(QueryObject query)
        {
            return await _optionRepository.GetAllAsync(query);
        }

        public async Task<OptionAndDetailResponse> GetByIdAsync(int id)
        {
            return await _optionRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(int id, OptionRequest optionRequest)
        {
            await _optionRepository.UpdateAsync(id, optionRequest);
        }
    }
}