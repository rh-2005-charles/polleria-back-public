using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories.Reports
{
    public interface ITopSoldProductsRepository
    {
        Task<IEnumerable<TopSoldProductsResponse>> GetTopSoldProducts(ReportQueryObject query);

        Task<SalesExcelReportResponse> GetSalesReportAsync(SalesExcelReportQueryObject query);
    }
}