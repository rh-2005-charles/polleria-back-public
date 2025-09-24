using ic_tienda_business.Dtos.Reports;

namespace ic_tienda_business.IRepositories.Reports
{
    public interface ITopCustomersRepository
    {
        Task<IEnumerable<TopCustomersResponse>> GetTopCustomers(int top, string filterBy);

        Task<OrderSummaryResponse> GetOrderSummary();
    }
}