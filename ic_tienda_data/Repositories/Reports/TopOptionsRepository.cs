using System.Text.Json;
using System.Text.Json.Serialization;
using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories.Reports;
using ic_tienda_data.sources.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories.Reports
{
    public class TopOptionsRepository : ITopOptionsRepository
    {
        private readonly IcTiendaDbContext _context;
        public TopOptionsRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TopOptionsResponse>> GetTopOptionsAsync(ReportQueryObject query)
        {
            var queryable = _context.OrderDetails
                .Include(od => od.Order)
                .Where(od => od.Order.State == "Finalizado" && od.Options != null)
                .AsQueryable();

            // Filtrar por rango de fechas
            if (query.StartDate != null && query.EndDate != null)
            {
                queryable = queryable.Where(od =>
                    od.Order.Date >= query.StartDate &&
                    od.Order.Date <= query.EndDate
                );
            }

            var orderDetails = await queryable.ToListAsync();

            var optionsData = new List<(string Category, string Name, int Quantity, int OrderId)>();

            foreach (var orderDetail in orderDetails)
            {
                if (string.IsNullOrEmpty(orderDetail.Options)) continue;

                try
                {
                    var optionsDict = JsonSerializer.Deserialize<Dictionary<string, List<OptionItem>>>(orderDetail.Options);

                    if (optionsDict != null)
                    {
                        foreach (var category in optionsDict)
                        {
                            foreach (var item in category.Value)
                            {
                                optionsData.Add((
                                    category.Key,
                                    item.Name,
                                    item.Quantity,
                                    orderDetail.OrderId
                                ));
                            }
                        }
                    }
                }
                catch (JsonException)
                {
                    continue;
                }
            }

            // Agrupar y contar
            var result = optionsData
                .GroupBy(x => new { x.Category, x.Name })
                .Select(g => new TopOptionsResponse
                {
                    OptionName = g.Key.Category,
                    OptionValue = g.Key.Name,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalOrders = g.Select(x => x.OrderId).Distinct().Count()
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(query.TopN)
                .ToList();

            return result;
        }


        
    }
}