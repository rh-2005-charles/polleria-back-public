using ic_tienda_business.Dtos.Reports;

namespace ic_tienda_business.IServices.Reports
{
    public interface ITopCustomersService
    {
        Task<IEnumerable<TopCustomersResponse>> GetTopCustomers(int top, string filterBy);

        Task<OrderSummaryResponse> GetOrderSummary();
    }
}