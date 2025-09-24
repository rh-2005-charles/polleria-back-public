using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories.Reports;
using ic_tienda_business.IServices.Reports;

namespace ic_tienda_data.Services.Reports
{
    public class TopOptionsService : ITopOptionsService
    {
        private readonly ITopOptionsRepository _repository;
        public TopOptionsService(ITopOptionsRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TopOptionsResponse>> GetTopOptionsAsync(ReportQueryObject query)
        {
            if (query.TopN <= 0) query.TopN = 10;
            if (query.StartDate != null && query.EndDate != null && query.StartDate > query.EndDate)
                throw new ArgumentException("La fecha de inicio no puede ser mayor que la fecha de fin.");

            return await _repository.GetTopOptionsAsync(query);
        }
    }
}