using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories
{
    public interface IOptionDetailRepository
    {
        Task<OptionDetailResponse> AddAsync(OptionDetailRequest optionDetailRequest);
        Task<PaginatedResponse<OptionDetailResponse>> GetAllAsync(QueryObject query);
        Task<OptionDetailResponse> GetByIdAsync(int id);
        Task<OptionDetailResponse> UpdateAsync(int id, OptionDetailRequest optionDetailRequest);
        Task DeleteAsync(int id);
    }
}