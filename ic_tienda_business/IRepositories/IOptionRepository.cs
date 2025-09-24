using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories
{
    public interface IOptionRepository
    {
        Task<OptionResponse> AddAsync(OptionRequest optionRequest);
        Task<PaginatedResponse<OptionResponse>> GetAllAsync(QueryObject query);
        Task<OptionAndDetailResponse> GetByIdAsync(int id);
        Task<OptionResponse> UpdateAsync(int id, OptionRequest optionRequest);
        Task DeleteAsync(int id);

        // Task<bool> ExistsByOptionDetailIdAsync(int id);
    }
}