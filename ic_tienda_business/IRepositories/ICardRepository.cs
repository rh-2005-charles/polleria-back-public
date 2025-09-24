using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories
{
    public interface ICardRepository
    {
        Task<CardResponse> GetByIdAsync(int id);
        Task<CardResponse> AddAsync(CardRequest cardRequest);
        Task<CardResponse> UpdateAsync(int id, CardRequest cardRequest);

        Task<PaginatedResponse<CardResponse>> GetAllAsync(CardQueryObject query);
        Task<PaginatedResponseProduct<ProductResponse>> GetByIdFilterAsync(CardQueryObject query);

        Task DeleteAsync(int id);
        Task<bool> UpdateStatusAsync(int id, CardStateUpdateRequest cardStateUpdateRequest);
    }
}