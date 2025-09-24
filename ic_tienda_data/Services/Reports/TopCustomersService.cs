using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.IRepositories.Reports;
using ic_tienda_business.IServices.Reports;

namespace ic_tienda_data.Services.Reports
{
    public class TopCustomersService : ITopCustomersService
    {
        private readonly ITopCustomersRepository _repository;

        public TopCustomersService(ITopCustomersRepository repository)
        {
            _repository = repository;
        }

        public async Task<OrderSummaryResponse> GetOrderSummary()
        {
            return await _repository.GetOrderSummary();
        }

        public async Task<IEnumerable<TopCustomersResponse>> GetTopCustomers(int top, string filterBy)
        {
            return await _repository.GetTopCustomers(top, filterBy);
        }

    }
}