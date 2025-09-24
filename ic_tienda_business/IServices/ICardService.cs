using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices
{
    public interface ICardService
    {
        Task<CardResponse> GetByIdAsync(int id);
        Task<CardResponse> AddAsync(CardRequest cardRequest);
        Task UpdateAsync(int id, CardRequest cardRequest);
        Task DeleteAsync(int id);

        Task<PaginatedResponse<CardResponse>> GetAllAsync(CardQueryObject query);
        Task<PaginatedResponseProduct<ProductResponse>> GetByIdFilterAsync(CardQueryObject query);

        Task<bool> UpdateStatusAsync(int id, CardStateUpdateRequest cardStateUpdateRequest);
    }
}