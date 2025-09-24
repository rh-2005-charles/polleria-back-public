using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.IRepositories.Reports;
using ic_tienda_data.sources.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories.Reports
{
    public class SalesReportRepository : ISalesReportRepository
    {
        private readonly IcTiendaDbContext _context;

        public SalesReportRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SalesReportResponse>> GetDailySalesReport(DateTime startDate, DateTime endDate)
        {
            var orders = await _context.Orders
                .Include(o => o.Payment)
                .Include(o => o.Customer)
                .Where(o => o.Date >= startDate && o.Date <= endDate)
                .ToListAsync();

            var report = orders
                .GroupBy(o => o.Date.Date)
                .Select(g => new SalesReportResponse
                {
                    Date = g.Key,
                    Period = "Diario",
                    TotalOrders = g.Count(),
                    TotalSales = g.Sum(o => o.TotalAmount),
                    AverageOrderValue = g.Average(o => o.TotalAmount),
                    MostUsedPaymentMethod = g.GroupBy(o => o.Payment?.Type)
                        .OrderByDescending(g2 => g2.Count())
                        .FirstOrDefault()?.Key ?? "N/A",
                    UniqueCustomers = g.Select(o => o.CustomerId).Distinct().Count()
                })
                .OrderBy(r => r.Date)
                .ToList();

            return report;
        }

        public async Task<IEnumerable<SalesReportResponse>> GetMonthlySalesReport(DateTime startDate, DateTime endDate)
        {
            var orders = await _context.Orders
                .Include(o => o.Payment)
                .Include(o => o.Customer)
                .Where(o => o.Date >= startDate && o.Date <= endDate)
                .ToListAsync();

            var report = orders
                .GroupBy(o => new { o.Date.Year, o.Date.Month })
                .Select(g => new SalesReportResponse
                {
                    Date = new DateTime(g.Key.Year, g.Key.Month, 1),
                    Period = "Mensual",
                    TotalOrders = g.Count(),
                    TotalSales = g.Sum(o => o.TotalAmount),
                    AverageOrderValue = g.Average(o => o.TotalAmount),
                    MostUsedPaymentMethod = g.GroupBy(o => o.Payment?.Type)
                                           .OrderByDescending(g2 => g2.Count())
                                           .FirstOrDefault()?.Key ?? "N/A",
                    UniqueCustomers = g.Select(o => o.CustomerId).Distinct().Count()
                })
                .OrderBy(r => r.Date)
                .ToList();

            return report;
        }

        public async Task<IEnumerable<SalesReportResponse>> GetWeeklySalesReport(DateTime startDate, DateTime endDate)
        {
            var orders = await _context.Orders
                .Include(o => o.Payment)
                .Include(o => o.Customer)
                .Where(o => o.Date >= startDate && o.Date <= endDate)
                .ToListAsync();

            var report = orders
                .GroupBy(o => new { Year = o.Date.Year, Week = System.Globalization.ISOWeek.GetWeekOfYear(o.Date) })
                .Select(g => new SalesReportResponse
                {
                    Date = new DateTime(g.Key.Year, 1, 1).AddDays((g.Key.Week - 1) * 7), // Fecha del primer día de la semana
                    Period = "Semanal",
                    TotalOrders = g.Count(),
                    TotalSales = g.Sum(o => o.TotalAmount),
                    AverageOrderValue = g.Average(o => o.TotalAmount),
                    MostUsedPaymentMethod = g.GroupBy(o => o.Payment?.Type)
                                           .OrderByDescending(g2 => g2.Count())
                                           .FirstOrDefault()?.Key ?? "N/A",
                    UniqueCustomers = g.Select(o => o.CustomerId).Distinct().Count()
                })
                .OrderBy(r => r.Date)
                .ToList();

            return report;
        }
    }
}