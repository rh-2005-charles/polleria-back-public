using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices
{
    public interface IOptionService
    {
        Task<OptionAndDetailResponse> GetByIdAsync(int id);
        Task<OptionResponse> AddAsync(OptionRequest optionRequest);
        Task UpdateAsync(int id, OptionRequest optionRequest);
        Task DeleteAsync(int id);
        Task<PaginatedResponse<OptionResponse>> GetAllAsync(QueryObject query);
    }
}