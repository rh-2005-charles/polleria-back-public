using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class CardService : ICardService
    {
        private readonly ICardRepository _cardRepository;
        public CardService(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public async Task<CardResponse> AddAsync(CardRequest cardRequest)
        {
            return await _cardRepository.AddAsync(cardRequest);
        }

        public async Task DeleteAsync(int id)
        {
            await _cardRepository.DeleteAsync(id);
        }

        public async Task<PaginatedResponse<CardResponse>> GetAllAsync(CardQueryObject query)
        {
            return await _cardRepository.GetAllAsync(query);
        }

        public async Task<CardResponse> GetByIdAsync(int id)
        {
            return await _cardRepository.GetByIdAsync(id);
        }

        public async Task<PaginatedResponseProduct<ProductResponse>> GetByIdFilterAsync(CardQueryObject query)
        {
            return await _cardRepository.GetByIdFilterAsync(query);
        }

        public async Task UpdateAsync(int id, CardRequest cardRequest)
        {
            await _cardRepository.UpdateAsync(id, cardRequest);
        }

        public async Task<bool> UpdateStatusAsync(int id, CardStateUpdateRequest cardStateUpdateRequest)
        {
            return await _cardRepository.UpdateStatusAsync(id, cardStateUpdateRequest);
        }
    }
}