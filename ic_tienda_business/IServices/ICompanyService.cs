using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices
{
    public interface ICompanyService
    {
        Task<CompanyResponse> GetByIdAsync(int id);
        Task<CompanyResponse> AddAsync(CompanyRequest companyRequest);
        Task<CompanyResponse> UpdateAsync(int id, CompanyRequest companyRequest);
        Task<PaginatedResponse<CompanyResponse>> GetAllAsync(QueryObject query);
    }
}