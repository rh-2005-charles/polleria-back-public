using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices
{
    public interface IDiscountService
    {
        Task<DiscountResponse> GetByIdAsync(int id);
        Task<DiscountResponse> AddAsync(DiscountRequest discountRequest);
        Task UpdateAsync(int id, DiscountRequest discountRequest);
        Task DeleteAsync(int id);
        Task<PaginatedResponse<DiscountResponse>> GetAllAsync(QueryObject query);
    }
}