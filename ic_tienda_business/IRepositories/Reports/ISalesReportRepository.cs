using ic_tienda_business.Dtos.Reports;

namespace ic_tienda_business.IRepositories.Reports
{
    public interface ISalesReportRepository
    {
        Task<IEnumerable<SalesReportResponse>> GetDailySalesReport(DateTime startDate, DateTime endDate);
        Task<IEnumerable<SalesReportResponse>> GetWeeklySalesReport(DateTime startDate, DateTime endDate);
        Task<IEnumerable<SalesReportResponse>> GetMonthlySalesReport(DateTime startDate, DateTime endDate);


        // new
        //  Task<IEnumerable<SalesReportResponse>> GetSalesReport();
    }
}