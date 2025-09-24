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
    public class OptionDetailRepository : IOptionDetailRepository
    {
        private readonly IcTiendaDbContext _context;
        public OptionDetailRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<OptionDetailResponse> AddAsync(OptionDetailRequest optionDetailRequest)
        {
            var errors = new List<string>();


            if (string.IsNullOrWhiteSpace(optionDetailRequest.Name))
                errors.Add("El nombre de detalle de opcion es requerido.");

            //if (await _context.OptionDetails.AnyAsync(c => c.Name == optionDetailRequest.Name))
            //    throw new ArgumentException("Ya existe un detalle de opcion con el mismo nombre.");

            if (errors.Any())
                throw new ValidationException(errors);

            var item = optionDetailRequest.ToOptionDetailMap();

            _context.OptionDetails.Add(item);
            await _context.SaveChangesAsync();

            return item.MapOptionDetailTo();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _context.OptionDetails.FindAsync(id);
            if (item != null)
            {
                _context.OptionDetails.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<PaginatedResponse<OptionDetailResponse>> GetAllAsync(QueryObject query)
        {
            var queryable = _context.OptionDetails.AsQueryable();

            // Filtra los elementos si 'Search' tiene un valor.
            if (!string.IsNullOrEmpty(query.Search))
            {
                queryable = queryable.Where(x => EF.Functions.Like(EF.Property<string>(x, "Name"), $"%{query.Search}%"));
            }

            // Aplica ordenación si 'SortBy' tiene un valor.
            if (!string.IsNullOrEmpty(query.SortBy))
            {
                queryable = query.IsDecsending
                ? queryable.OrderByDescending(e => e.Id)
                : queryable.OrderBy(e => e.Id);
            }

            // Realiza la paginación.
            var totalCount = await queryable.CountAsync();
            var items = await queryable
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var mappedItems = items.MapOptionDetailsTo();

            return new PaginatedResponse<OptionDetailResponse>
            {
                Items = mappedItems,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<OptionDetailResponse> GetByIdAsync(int id)
        {
            var item = await _context.OptionDetails.FindAsync(id);

            if (item == null) throw new KeyNotFoundException($"El detalle de opcion con ID {id} no fue encontrado.");

            return item.MapOptionDetailTo();
        }

        public async Task<OptionDetailResponse> UpdateAsync(int id, OptionDetailRequest optionDetailRequest)
        {
            var item = await _context.OptionDetails.FindAsync(id);

            if (item == null)
                throw new KeyNotFoundException("Detalle de opcion no encontrado.");

            var errors = new List<string>();

            if (!item.HasChanges(optionDetailRequest))
                errors.Add("No cambios detectados.");

            if (string.IsNullOrWhiteSpace(optionDetailRequest.Name))
                errors.Add("El nombre de detalle de opcion es requerido.");

            //if (await _context.OptionDetails.AnyAsync(c => c.Name == optionDetailRequest.Name && c.Id != id))
            //    throw new ArgumentException("Ya existe un detalle de opcion con el mismo nombre.");

            if (errors.Any())
                throw new ValidationException(errors);

            item.MapUpdateFrom(optionDetailRequest);

            await _context.SaveChangesAsync();

            return item.MapOptionDetailTo();
        }
    }
}