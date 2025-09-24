using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices.Reports
{
    public interface ISalesReportService
    {
        Task<IEnumerable<SalesReportResponse>> GetSalesReport(SalesReportQueryObject query);
    }
}