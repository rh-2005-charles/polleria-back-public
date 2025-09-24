using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories.Reports;
using ic_tienda_business.IServices.Reports;

namespace ic_tienda_data.Services.Reports
{
    public class SalesReportService : ISalesReportService
    {
        private readonly ISalesReportRepository _repository;

        public SalesReportService(ISalesReportRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SalesReportResponse>> GetSalesReport(SalesReportQueryObject query)
        {
            return query.Period.ToLower() switch
            {
                "daily" => await _repository.GetDailySalesReport(query.StartDate, query.EndDate),
                "weekly" => await _repository.GetWeeklySalesReport(query.StartDate, query.EndDate),
                "monthly" => await _repository.GetMonthlySalesReport(query.StartDate, query.EndDate),
                _ => await _repository.GetDailySalesReport(query.StartDate, query.EndDate)
            };
        }
    }
}