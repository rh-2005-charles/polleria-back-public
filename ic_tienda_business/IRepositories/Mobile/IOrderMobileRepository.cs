using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories.Mobile
{
    public interface IOrderMobileRepository
    {
        Task<PaginatedResponse<OrderResponse>> GetAllInProcessDeliveryAsync(QueryObjectOrder query);
        Task<bool> UpdateOrderStateAsync(int orderId, UpdateOrderStateRequest request);

        Task<bool> UpdateOrderImageAsync(int orderId, UpdateOrderImageRequest request);

        Task<PaginatedResponse<OrderFullDetailsResponse>> GetAllOrdersWithDetailsAsync(QueryObjectOrder query);
    }
}