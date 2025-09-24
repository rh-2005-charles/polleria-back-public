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
    public class DiscountRepository : IDiscountRepository
    {
        private readonly IcTiendaDbContext _context;
        public DiscountRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<DiscountResponse> AddAsync(DiscountRequest discountRequest)
        {
            var errors = new List<string>();

            if (await _context.Discounts.AnyAsync(c => c.Name == discountRequest.Name))
                errors.Add("Ya existe un descuento con el mismo nombre.");

            var today = DateTime.UtcNow;
            var sixHours = today.AddHours(-6);
            if (discountRequest.StartDate < sixHours)
                errors.Add("La fecha de inicio no puede ser anterior a la fecha actual.");

            if (discountRequest.EndDate <= discountRequest.StartDate)
                errors.Add("La fecha de finalización debe ser posterior a la fecha de inicio.");

            // Validar porcentaje
            if (discountRequest.Percentage < 0.01m || discountRequest.Percentage > 100m)
                errors.Add("El porcentaje debe estar entre 0.01 y 100.");

            if (errors.Any())
                throw new ValidationException(errors);

            var discount = discountRequest.ToDiscountMap();

            _context.Discounts.Add(discount);
            await _context.SaveChangesAsync();

            return discount.MapDiscountTo();
        }

        public async Task DeleteAsync(int id)
        {
            var discount = await _context.Discounts.FindAsync(id);
            if (discount != null)
            {
                _context.Discounts.Remove(discount);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<PaginatedResponse<DiscountResponse>> GetAllAsync(QueryObject query)
        {
            var queryable = _context.Discounts.AsQueryable();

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

            var mappedItems = items.MapDiscountsTo();

            return new PaginatedResponse<DiscountResponse>
            {
                Items = mappedItems,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<DiscountResponse> GetByIdAsync(int id)
        {
            var discount = await _context.Discounts.FindAsync(id);
            if (discount == null) throw new KeyNotFoundException($"El descuento con ID {id} no fue encontrado.");

            return discount.MapDiscountTo();
        }

        public async Task<DiscountResponse> UpdateAsync(int id, DiscountRequest discountRequest)
        {

            // Buscar la categoría existente por ID
            var discount = await _context.Discounts.FindAsync(id);

            if (discount == null) throw new NotFoundException(nameof(Discount), id);

            var errors = new List<string>();

            if (!discount.HasChanges(discountRequest))
                errors.Add("No cambios detectados.");

            if (await _context.Discounts.AnyAsync(c => c.Name == discountRequest.Name && c.Id != id))
                errors.Add("Ya existe un descuento con el mismo nombre.");

            // Validar fechas
            var today = DateTime.UtcNow;
            var sixHours = today.AddHours(-6);
            if (discountRequest.StartDate < sixHours)
                errors.Add("La fecha de inicio no puede ser anterior a la fecha actual.");


            if (discountRequest.EndDate <= discountRequest.StartDate)
                errors.Add("La fecha de finalización debe ser posterior a la fecha de inicio.");

            // Validar porcentaje
            if (discountRequest.Percentage < 0.01m || discountRequest.Percentage > 100m)
                errors.Add("El porcentaje debe estar entre 0.01 y 100.");

            if (errors.Any())
                throw new ValidationException(errors);

            discount.MapUpdateFrom(discountRequest);

            await _context.SaveChangesAsync();

            return discount.MapDiscountTo();
        }
    }
}