using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        public async Task<CompanyResponse> AddAsync(CompanyRequest companyRequest)
        {
            return await _companyRepository.AddAsync(companyRequest);
        }

        public async Task<PaginatedResponse<CompanyResponse>> GetAllAsync(QueryObject query)
        {
            return await _companyRepository.GetAllAsync(query);
        }

        public async Task<CompanyResponse> GetByIdAsync(int id)
        {
            return await _companyRepository.GetByIdAsync(id);
        }

        public async Task<CompanyResponse> UpdateAsync(int id, CompanyRequest companyRequest)
        {
            return await _companyRepository.UpdateAsync(id, companyRequest);
        }
    }
}