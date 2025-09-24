using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories.Reports
{
    public interface ITopOptionsRepository
    {
        Task<IEnumerable<TopOptionsResponse>> GetTopOptionsAsync(ReportQueryObject query);
    }
}