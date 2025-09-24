using ic_tienda_business.Dtos.Otros;
using ic_tienda_business.Dtos.Responses;

namespace ic_tienda_business.IServices.Mobile
{
    public interface IFCMService
    {
        Task<string> GetAccessTokenAsync();
        Task<bool> SendNotificationAsync(NotificationResponse notification);
        Task SendOrderReadyNotification(int orderId);
    }
}