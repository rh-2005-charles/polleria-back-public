using System.Text.Json;
using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories.Reports;
using ic_tienda_data.Mapper.Reports;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories.Reports
{
    public class TopSoldProductsRepository : ITopSoldProductsRepository
    {
        private readonly IcTiendaDbContext _context;

        public TopSoldProductsRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<SalesExcelReportResponse> GetSalesReportAsync(SalesExcelReportQueryObject query)
        {
            // Validar parámetros
            ValidateRequest(query);

            var queryAble = _context.Orders
                .Include(o => o.Customer)
                    .ThenInclude(o => o.CustomerDetail)
                .Include(o => o.OrderDetails)
                .Where(o => o.State == "Finalizado")
                .AsQueryable();

            // aplicar filtros
            queryAble = ApplyDateFilter(queryAble, query);

            var orders = await queryAble.ToListAsync();

            var result = new SalesExcelReportResponse
            {
                TotalOrders = orders.Count,
                TotalSales = orders.Sum(o => o.TotalAmount),
                Orders = orders.Select(OrderReportMapper.MapOrderDto).ToList()
            };

            return result;
        }

        private void ValidateRequest(SalesExcelReportQueryObject query)
        {
            if (query.Date == null && (query.StartDate == null || query.EndDate == null))
            {
                throw new ArgumentException("Debe proporcionar una fecha específica o un rango de fechas");
            }

            if (query.StartDate != null && query.EndDate != null && query.StartDate > query.EndDate)
            {
                throw new ArgumentException("La fecha de inicio no puede ser mayor que la fecha de fin");
            }
        }

        private IQueryable<Order> ApplyDateFilter(IQueryable<Order> queryable, SalesExcelReportQueryObject query)
        {
            if (query.Date != null)
            {
                var date = query.Date.Value.Date;
                return queryable.Where(o => o.Date.Date == date);
            }

            if (query.StartDate != null && query.EndDate != null)
            {
                var startDate = query.StartDate.Value.Date;
                var endDate = query.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                return queryable.Where(o => o.Date >= startDate && o.Date <= endDate);
            }

            return queryable;
        }

        // otro grafico
        public async Task<IEnumerable<TopSoldProductsResponse>> GetTopSoldProducts(ReportQueryObject query)
        {
#pragma warning disable CS8602
            var queryAble = _context.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.Order)
                .Where(od => od.Order.State == "Finalizado")
                .AsQueryable();

            // Filtrar por rango de fechas (si se proporciona)
            if (query.StartDate != null && query.EndDate != null)
            {
                queryAble = queryAble.Where(od => od.Order.Date >= query.StartDate && od.Order.Date <= query.EndDate);
            }

            var result = await queryAble
                .GroupBy(od => new { od.ProductId, od.ProductName })
                .Select(g => new TopSoldProductsResponse
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName ?? "Nombre no disponible",
                    TotalQuantitySold = g.Sum(od => od.ProductQuantity),
                    TotalRevenue = g.Sum(od => od.SubTotal),
                    AveragePrice = g.Average(od => od.ProductPrice),
                })
                .OrderByDescending(p => p.TotalQuantitySold)
                .Take(query.TopN)
                .ToListAsync();

#pragma warning restore CS8602
            return result;
        }
    }
}