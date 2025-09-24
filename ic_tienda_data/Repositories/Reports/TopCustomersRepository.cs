using ic_tienda_business.Dtos.Reports;
using ic_tienda_business.IRepositories.Reports;
using ic_tienda_data.sources.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories.Reports
{
    public class TopCustomersRepository : ITopCustomersRepository
    {
        private readonly IcTiendaDbContext _context;

        public TopCustomersRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<OrderSummaryResponse> GetOrderSummary()
        {
            var totalOrder = await _context.Orders
                .Where(o => o.State == "Finalizado")
                .CountAsync();

            var TotalCustomers = await _context.Orders
                .Select(o => o.CustomerId)
                .Distinct()
                .CountAsync();

            return new OrderSummaryResponse
            {
                TotalOrders = totalOrder,
                TotalCustomers = TotalCustomers
            };
        }

        // Obtiene los clientes con más pedidos
        // Obtiene los clientes con mayor gasto total
        public async Task<IEnumerable<TopCustomersResponse>> GetTopCustomers(int top, string filterBy)
        {
            var query = _context.Customers
                .Include(c => c.Orders)
                .Select(c => new TopCustomersResponse
                {
                    CustomerId = c.Id,
                    Email = c.Email,
                    TotalOrders = c.Orders.Count,
                    TotalSpent = c.Orders.Sum(o => o.TotalAmount),
                    LastOrderDate = c.Orders.Max(o => o.Date)
                });

            // Filtro
            query = filterBy.ToLower() switch
            {
                "orders" => query.OrderByDescending(c => c.TotalOrders),
                "spent" => query.OrderByDescending(c => c.TotalSpent),
                _ => query.OrderByDescending(c => c.TotalOrders)
            };

            return await query.Take(top).ToListAsync();
        }


    }
}