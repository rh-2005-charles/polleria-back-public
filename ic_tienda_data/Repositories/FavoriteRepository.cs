using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_data.Mapper;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly IcTiendaDbContext _context;
        public FavoriteRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(FavoriteRequest favoriteRequest)
        {
            var favorite = new Favorite
            {
                CustomerId = favoriteRequest.CustomerId,
                ProductId = favoriteRequest.ProductId
            };

            // Verificar si ya existe
            var exists = await _context.Favorites
                .AnyAsync(f => f.CustomerId == favoriteRequest.CustomerId && f.ProductId == favoriteRequest.ProductId);

            if (!exists)
            {
                _context.Favorites.Add(favorite);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(FavoriteRequest favoriteRequest)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.CustomerId == favoriteRequest.CustomerId && f.ProductId == favoriteRequest.ProductId);

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<PaginatedResponse<ProductResponse>> GetFavoritesByCustomerIdAsync(QueryObjectCustomer query)
        {
            var queryable = _context.Favorites
                .Where(f => f.CustomerId == query.CustomerId)
                .Include(f => f.Product)
                .Select(f => f.Product)
                .AsQueryable();

#pragma warning disable CS8602
            // Filtrar por búsqueda
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                queryable = queryable.Where(p => p.Name.Contains(query.Search));
            }

            var totalCount = await queryable.CountAsync();

            // Aplicar ordenación
            queryable = query.SortBy.ToLower() switch
            {
                "name" => query.IsDecsending ? queryable.OrderBy(p => p.Name) : queryable.OrderByDescending(p => p.Name),
                "price" => query.IsDecsending ? queryable.OrderBy(p => p.Price) : queryable.OrderByDescending(p => p.Price),
                _ => query.IsDecsending ? queryable.OrderBy(p => p.Id) : queryable.OrderByDescending(p => p.Id),
            };

            var items = await queryable
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

#pragma warning disable CS8604

            var mappedItems = items
                .Select(p => p.ToProductResponseMap())
                .ToList();

#pragma warning restore CS8604
#pragma warning restore CS8602

            return new PaginatedResponse<ProductResponse>
            {
                Items = mappedItems,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };

        }

        public async Task<bool> IsProductFavoriteAsync(int customerId, int productId)
        {
            return await _context.Favorites
                .AnyAsync(f => f.CustomerId == customerId && f.ProductId == productId);
        }
    }
}