using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_data.Mapper;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_utils.Utilities;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
    public class OptionRepository : IOptionRepository
    {
        private readonly IcTiendaDbContext _context;
        public OptionRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<OptionResponse> AddAsync(OptionRequest optionRequest)
        {

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(optionRequest.Name))
                errors.Add("El nombre de opcion es requerido.");

            if (await _context.Options.AnyAsync(c => c.Name == optionRequest.Name))
                errors.Add("Ya existe una opcion con el mismo nombre.");

            if (errors.Any()) throw new ValidationException(errors);

            var item = optionRequest.ToOptionMap();

            _context.Options.Add(item);
            await _context.SaveChangesAsync();

            return item.MapOptionTo();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _context.Options.FindAsync(id);
            if (item != null)
            {
                _context.Options.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<PaginatedResponse<OptionResponse>> GetAllAsync(QueryObject query)
        {
            var queryable = _context.Options.AsQueryable();

            // Filtra los elementos si 'Search' tiene un valor.
            if (!string.IsNullOrEmpty(query.Search))
            {
                queryable = queryable.Where(x => EF.Functions.Like(EF.Property<string>(x, "Name"), $"%{query.Search}%"));
            }

            // Aplica ordenación si 'SortBy' tiene un valor.
            if (!string.IsNullOrEmpty(query.SortBy))
            {
                queryable = query.IsDecsending
                ? queryable.OrderByDescending(e => e.Name)
                : queryable.OrderBy(e => e.Name);
            }

            // Realiza la paginación.
            var totalCount = await queryable.CountAsync();
            var items = await queryable
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var mappedItems = items.MapOptionsTo();

            return new PaginatedResponse<OptionResponse>
            {
                Items = mappedItems,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<OptionAndDetailResponse> GetByIdAsync(int id)
        {
            var item = await _context.Options
                .Include(o => o.OptionDetails)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (item == null) throw new KeyNotFoundException($"El descuento con ID {id} no fue encontrado.");

            return item.MapOptionDetailTo();
        }

        public async Task<OptionResponse> UpdateAsync(int id, OptionRequest optionRequest)
        {
            var item = await _context.Options.FindAsync(id);

            var errors = new List<string>();


            if (item == null)
                throw new KeyNotFoundException("Opcion no encontrado.");

            if (!item.HasChanges(optionRequest))
                errors.Add("No cambios detectados.");

            if (string.IsNullOrWhiteSpace(optionRequest.Name))
                errors.Add("El nombre de opcion es requerido.");

            if (await _context.Options.AnyAsync(c => c.Name == optionRequest.Name && c.Id != id))
                errors.Add("Ya existe una opcion con el mismo nombre.");

            if (errors.Any()) throw new ValidationException(errors);

            item.MapUpdateFrom(optionRequest);

            await _context.SaveChangesAsync();

            return item.MapOptionTo();
        }
    }
}