using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories.Reports;
using ic_tienda_business.IServices.Reports;

namespace ic_tienda_data.Services.Reports
{
    public class TopSoldProductsService : ITopSoldProductsService
    {
        private readonly ITopSoldProductsRepository _repository;

        public TopSoldProductsService(ITopSoldProductsRepository repository)
        {
            _repository = repository;
        }

        public async Task<SalesExcelReportResponse> GetSalesReportAsync(SalesExcelReportQueryObject query)
        {
            return await _repository.GetSalesReportAsync(query);
        }

        public async Task<IEnumerable<TopSoldProductsResponse>> GetTopSoldProducts(ReportQueryObject query)
        {
            if (query.TopN <= 0) query.TopN = 10; // Valor por defecto
            if (query.StartDate != null && query.EndDate != null && query.StartDate > query.EndDate)
                throw new ArgumentException("La fecha de inicio no puede ser mayor que la fecha de fin.");

            return await _repository.GetTopSoldProducts(query);
        }
    }
}