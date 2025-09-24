using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_data.Mapper;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using ic_tienda_utils.Utilities;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
    public class CardRepository : ICardRepository
    {
        private readonly IcTiendaDbContext _context;
        public CardRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<CardResponse> AddAsync(CardRequest cardRequest)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(cardRequest.Name))
                errors.Add("El nombre de la carta del menú es requerido.");

            if (await _context.Cards.AnyAsync(c => c.Name == cardRequest.Name))
                errors.Add("Ya existe una carta con el mismo nombre.");

            // Validar horas
            if (cardRequest.StartTime >= cardRequest.EndTime)
                errors.Add("La hora de inicio debe ser anterior a la hora de fin.");

            if (errors.Any()) throw new ValidationException(errors);

            var card = cardRequest.ToCardMap();

            _context.Cards.Add(card);
            await _context.SaveChangesAsync();

            // Manejar la asociación de productos
            List<int> productIds = new List<int>();
            if (cardRequest.ProductIds != null && cardRequest.ProductIds.Any())
            {
                var cardProducts = cardRequest.ProductIds.Select(productId => new CardProduct
                {
                    CardId = card.Id,
                    ProductId = productId
                }).ToList();

                _context.CardProducts.AddRange(cardProducts);
                await _context.SaveChangesAsync();
            }

            return card.MapCardTo(productIds);
        }

        public async Task DeleteAsync(int id)
        {
            var menuCard = await _context.Cards.FindAsync(id);
            if (menuCard != null)
            {
                _context.Cards.Remove(menuCard);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<PaginatedResponse<CardResponse>> GetAllAsync(CardQueryObject query)
        {
            var queryable = _context.Cards
                .Include(mc => mc.CardProducts)
                    .ThenInclude(mcp => mcp.Product)
                .AsQueryable();

            // Filtra los elementos si 'Search' tiene un valor.
            if (!string.IsNullOrEmpty(query.Search))
                queryable = queryable.Where(x => EF.Functions.Like(EF.Property<string>(x, "Name"), $"%{query.Search}%"));
#pragma warning disable CS8602
            // Filtrar por ID de categoría
            if (query.CategoryQueryId.HasValue)
                queryable = queryable.Where(mc => mc.CardProducts.Any(mcp => mcp.Product.CategoryId == query.CategoryQueryId));

            // Filtrar por productos con descuento
            if (query.OnlyDiscounted)
                queryable = queryable.Where(mc => mc.CardProducts
                    .Any(mcp => mcp.Product.DiscountId != null && mcp.Product.DiscountId > 0));

            // Filtro por precio mínimo y máximo
            if (query.MinPrice.HasValue)
                queryable = queryable.Where(mc => mc.CardProducts
                    .Any(mcp => mcp.Product.Price >= query.MinPrice));

            if (query.MaxPrice.HasValue)
                queryable = queryable.Where(mc => mc.CardProducts
                    .Any(mcp => mcp.Product.Price <= query.MaxPrice));
#pragma warning restore CS8602

            // Contar el total de elementos después de aplicar el filtro
            // var totalCount = await queryable.CountAsync();


            switch (query.SortBy?.ToLower())
            {
                case "id":
                    queryable = query.IsDecsending ? queryable.OrderByDescending(x => x.Id) : queryable.OrderBy(x => x.Id);
                    break;
                case "name":
                    queryable = query.IsDecsending ? queryable.OrderByDescending(x => x.Name) : queryable.OrderBy(x => x.Name);
                    break;
                case "starttime":
                    queryable = query.IsDecsending ? queryable.OrderByDescending(x => x.StartTime) : queryable.OrderBy(x => x.StartTime);
                    break;
                case "endtime":
                    queryable = query.IsDecsending ? queryable.OrderByDescending(x => x.EndTime) : queryable.OrderBy(x => x.EndTime);
                    break;
                default:
                    queryable = query.IsDecsending ? queryable.OrderByDescending(x => x.Id) : queryable.OrderBy(x => x.Id);
                    break;
            }

            // Realiza la paginación.
            var totalCount = await queryable.CountAsync();
            var items = await queryable
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            // Mapeo con el CardMapper
            var cardMap = items.Select(mc => mc.MapCardTo(mc.CardProducts.Select(mcp => mcp.ProductId).ToList())).ToList();

            return new PaginatedResponse<CardResponse>
            {
                Items = cardMap,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<CardResponse> GetByIdAsync(int id)
        {
            var menuCard = await _context.Cards
              .Include(mc => mc.CardProducts) // Incluye los productos asociados
                  .ThenInclude(mcp => mcp.Product) // Incluye detalles del producto
              .FirstOrDefaultAsync(mc => mc.Id == id);

            // if (menuCard == null) return null;
            if (menuCard == null) throw new NotFoundException(nameof(Card), id);

#pragma warning disable CS8602
            // Mapea los IDs de los productos
            var productIds = menuCard.CardProducts.Select(mcp => mcp.Product.Id).ToList();
#pragma warning restore CS8602

            return menuCard.MapCardTo(productIds);
        }

        public async Task<PaginatedResponseProduct<ProductResponse>> GetByIdFilterAsync(CardQueryObject query)
        {
            Console.WriteLine($"🔍 Iniciando consulta con CardQueryId: {query.CardQueryId}");
            Console.WriteLine($"Filtros: OnlyDiscounted={query.OnlyDiscounted}, CategoryQueryId={query.CategoryQueryId}, MinPrice={query.MinPrice}, MaxPrice={query.MaxPrice}, Search={query.Search}");

#pragma warning disable CS8602

            var queryable = _context.Cards
                .Include(mc => mc.CardProducts)
                    .ThenInclude(mcp => mcp.Product)
                    .ThenInclude(p => p.Discount)
                .Where(mc => mc.Id == query.CardQueryId)
                .AsQueryable();

            Console.WriteLine($"📌 Número de cartas encontradas: {await queryable.CountAsync()}");

            // Filtrar productos directamente si 'OnlyDiscounted' es true
            var productsQuery = queryable.SelectMany(mc => mc.CardProducts.Select(mcp => mcp.Product));

            if (query.OnlyDiscounted)
                productsQuery = productsQuery.Where(p => p.DiscountId != null && p.DiscountId > 0);

            // Filtro por ID de categoría
            if (query.CategoryQueryId.HasValue)
                productsQuery = productsQuery.Where(p => p.CategoryId == query.CategoryQueryId.Value);

            // Filtrar por rango de precios
            if (query.MinPrice.HasValue)
                productsQuery = productsQuery.Where(p => p.Price >= query.MinPrice.Value);

            if (query.MaxPrice.HasValue)
                productsQuery = productsQuery.Where(p => p.Price <= query.MaxPrice.Value);

            // Aplicar filtro de búsqueda
            if (!string.IsNullOrEmpty(query.Search))
                productsQuery = productsQuery.Where(p => p.Name.Contains(query.Search));


            // Contar el total de productos después de aplicar el filtro
            var totalCount = await productsQuery.CountAsync();

            // Obtener IDs de categorías únicas
            var categoryIds = await productsQuery.Select(p => p.CategoryId).Distinct().ToListAsync();

            // Aplicar ordenación dinámica
            switch (query.SortBy?.ToLower())
            {
                case "id":
                    productsQuery = query.IsDecsending ? productsQuery.OrderByDescending(p => p.Id) : productsQuery.OrderBy(p => p.Id);
                    break;
                case "name":
                    productsQuery = query.IsDecsending ? productsQuery.OrderByDescending(p => p.Name) : productsQuery.OrderBy(p => p.Name);
                    break;
                case "price":
                    productsQuery = query.IsDecsending ? productsQuery.OrderByDescending(p => p.Price) : productsQuery.OrderBy(p => p.Price);
                    break;
                default:
                    productsQuery = query.IsDecsending ? productsQuery.OrderByDescending(p => p.Id) : productsQuery.OrderBy(p => p.Id);
                    break;
            }
#pragma warning restore CS8602
#pragma warning disable CS8604

            // Obtener los datos paginados
            var products = await productsQuery
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var responseProduct = products.Select(p => p.MapToProductResponse()).ToList();

#pragma warning restore CS8604

            return new PaginatedResponseProduct<ProductResponse>
            {
                Items = responseProduct,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                CategoryIds = categoryIds
            };
        }

        public async Task<CardResponse> UpdateAsync(int id, CardRequest cardRequest)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) throw new NotFoundException(nameof(Card), id);

            // Obtener los IDs de productos actuales en la carta de menú
            var currentProductIds = await _context.CardProducts
                .Where(mcp => mcp.CardId == card.Id)
                .Select(mcp => mcp.ProductId)
                .ToListAsync();

            var errors = new List<string>();

            if (!card.HasChanges(cardRequest, currentProductIds))
                errors.Add("No se detectaron cambios.");

            if (string.IsNullOrWhiteSpace(cardRequest.Name))
                errors.Add("El nombre de la carta del menú es requerido.");

            if (await _context.Cards.AnyAsync(c => c.Name == cardRequest.Name && c.Id != id))
                errors.Add("Ya existe una carta con el mismo nombre.");

            // // Validaciones:
            if (cardRequest.StartTime >= cardRequest.EndTime)
                errors.Add("La hora de inicio debe ser anterior a la hora de fin.");


            if (errors.Any()) throw new ValidationException(errors);


            card.MapUpdateFrom(cardRequest);

            // Actualizar las asociaciones en la tabla intermedia
            if (cardRequest.ProductIds != null)
            {
                // Determinar productos a agregar y eliminar
                var productsToAdd = cardRequest.ProductIds.Except(currentProductIds);
                var productsToRemove = currentProductIds.Except(cardRequest.ProductIds);

                // Eliminar asociaciones obsoletas
                if (productsToRemove.Any())
                {
                    var associationsToRemove = _context.CardProducts
                        .Where(cp => cp.CardId == id && productsToRemove.Contains(cp.ProductId));
                    _context.CardProducts.RemoveRange(associationsToRemove);
                }

                // Agregar nuevas asociaciones
                var newAssociations = productsToAdd.Select(productId => new CardProduct
                {
                    CardId = id,
                    ProductId = productId
                });

                _context.CardProducts.AddRange(newAssociations);
            }

            await _context.SaveChangesAsync();

#pragma warning disable CS8604
            return card.MapCardTo(cardRequest.ProductIds);
#pragma warning restore CS8604
        }

        public async Task<bool> UpdateStatusAsync(int id, CardStateUpdateRequest cardStateUpdateRequest)
        {
            var card = await _context.Cards.FindAsync(id);

            if (card == null) return false;

            // Console.WriteLine($"Estado actual: {card.State}");
            // Console.WriteLine($"Nuevo estado recibido: {cardStateUpdateRequest.Status}");

            // Verificar si el estado ha cambiado
            if (card.State == cardStateUpdateRequest.Status)
                return false; // No hubo cambios


            // Actualizar el estado del Carta
            card.State = cardStateUpdateRequest.Status;

            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();
            Console.WriteLine($"Estado actualizado en la BD: {card.State}");
            return true;
        }
    }
}