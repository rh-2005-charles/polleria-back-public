using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices
{
    public interface IOptionDetailService
    {
        Task<OptionDetailResponse> GetByIdAsync(int id);
        Task<OptionDetailResponse> AddAsync(OptionDetailRequest optionDetailRequest);
        Task UpdateAsync(int id, OptionDetailRequest optionDetailRequest);
        Task DeleteAsync(int id);
        Task<PaginatedResponse<OptionDetailResponse>> GetAllAsync(QueryObject query);
    }
}