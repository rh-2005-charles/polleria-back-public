using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices.Reports
{
    public interface ITopOptionsService
    {
        Task<IEnumerable<TopOptionsResponse>> GetTopOptionsAsync(ReportQueryObject query);
    }
}