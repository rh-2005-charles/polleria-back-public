using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices.Mobile
{
    public interface IOrderMobileService
    {
        Task<PaginatedResponse<OrderResponse>> GetAllInProcessDeliveryAsync(QueryObjectOrder query);
        Task<bool> UpdateOrderStateAsync(int orderId, UpdateOrderStateRequest request);
        Task<bool> UploadOrderImageAsync(int orderId, UpdateOrderImageRequest request);


        //Task<List<OrderFullDetailsResponse>> GetAllOrdersAsync();
        Task<PaginatedResponse<OrderFullDetailsResponse>> GetAllOrdersAsync(QueryObjectOrder query);
    }
}