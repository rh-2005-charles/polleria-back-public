using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices.Images;
using ic_tienda_data.Mapper;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using ic_tienda_utils.Utilities;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IcTiendaDbContext _context;
        private readonly IImageService _image;
        public CategoryRepository(IcTiendaDbContext context, IImageService imageFirebase)
        {
            _context = context;
            _image = imageFirebase;
        }

        public async Task<CategoryResponse> AddAsync(CategoryRequest categoryRequest)
        {

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(categoryRequest.Name))
                errors.Add("El nombre de la categoría es requerido.");

            if (await _context.Categories.AnyAsync(c => c.Name == categoryRequest.Name))
                errors.Add("Ya existe una categoría con el mismo nombre.");

            if (categoryRequest.ImgPath == null || categoryRequest.ImgPath.Length == 0)
                errors.Add("La imagen de la categoría es requerida.");

            if (errors.Any())
                throw new ValidationException(errors);

            var category = new Category
            {
                Name = categoryRequest.Name,
                Description = categoryRequest.Description,
                ImgUrl = "temp_url" // Inicialmente, la URL de la imagen es nula
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

#pragma warning disable CS8604
            category.ImgUrl = await _image.UploadImageAsync(categoryRequest.ImgPath, $"categoria_{category.Id}");
#pragma warning restore CS8604

            await _context.SaveChangesAsync();
            return category.MapCategoryTo();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                // throw new NotFoundException($"No se encontró la categoría con ID {id}.");
                throw new NotFoundException(nameof(Category), id);
            }

            if (category != null)
            {
                // Eliminar la imagen asociada si existe
                if (!string.IsNullOrEmpty(category.ImgUrl))
                {
                    var fileName = _image.GetPublicIdFromUrl(category.ImgUrl);
                    Console.WriteLine($"Intentando eliminar imagen con PublicId: {fileName}");
                    await _image.DeleteImageAsync(fileName);
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<PaginatedResponse<CategoryResponse>> GetAllAsync(QueryObject query)
        {
            var queryable = _context.Categories.AsQueryable();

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

            // Usamos el método MapCategoriesTo para mapear los items
            var mappedItems = items.MapCategoriesTo();

            return new PaginatedResponse<CategoryResponse>
            {
                Items = mappedItems,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<IEnumerable<CategoryResponse>> GetAllCategoryInCardAsync()
        {
#pragma warning disable CS8602
            // Obtener solo los menús activos
            var activeMenuCards = await _context.Cards
                .Where(m => m.State) // Filtrar solo menús activos
                .Include(m => m.CardProducts) // Incluir productos del menú
                    .ThenInclude(mp => mp.Product) // Incluir los productos en la relación
                        .ThenInclude(p => p.Category) // Incluir la categoría del producto
                .ToListAsync();

            // Obtener los IDs de las categorías asociadas a los productos de menús activos
            var categoryIds = activeMenuCards
                .SelectMany(m => m.CardProducts)
                .Select(mp => mp.Product.CategoryId) // Usar id_category para obtener la categoría
                .Distinct()
                .ToList();

#pragma warning restore CS8602

            // Obtener las categorías filtradas por los IDs
            var categories = await _context.Categories
                .Where(c => categoryIds.Contains(c.Id))
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ImgPath = c.ImgUrl,
                })
                .ToListAsync();

            return categories;
        }

        public async Task<CategoryResponse> GetByIdAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) throw new NotFoundException(nameof(Category), id);

            return category.MapCategoryTo();
        }

        public async Task<CategoryResponse> UpdateAsync(int id, CategoryRequest categoryRequest)
        {
            var errors = new List<string>();

            var category = await _context.Categories.FindAsync(id);
            if (category == null) throw new NotFoundException(nameof(Category), id);

            // Verificar si hay cambios en el nombre, descripción o imagen
            var hasChanges = category.Name != categoryRequest.Name ||
                            category.Description != categoryRequest.Description ||
                            (categoryRequest.ImgPath != null && categoryRequest.ImgPath.Length > 0);

            // Verificar si hay cambios en el nombre, descripción o imagen
            if (!hasChanges) errors.Add("No se detectaron cambios.");

            if (string.IsNullOrWhiteSpace(categoryRequest.Name))
                errors.Add("El nombre de la categoría es requerido.");

            if (category.Name != categoryRequest.Name &&
                await _context.Categories.AnyAsync(c => c.Name == categoryRequest.Name && c.Id != id))
            {
                errors.Add("Ya existe una categoria con el mismo nombre.");
            }

            if (errors.Any())
                throw new ValidationException(errors);

            // Actualiza el nombre y descripción
            category.Name = categoryRequest.Name;
            category.Description = categoryRequest.Description;

            // Manejar la imagen solo si se proporciona una nueva
            if (categoryRequest.ImgPath != null && categoryRequest.ImgPath.Length > 0)
            {
                // Eliminar la imagen anterior si existe
                if (!string.IsNullOrEmpty(category.ImgUrl))
                {
                    var fileName = _image.GetPublicIdFromUrl(category.ImgUrl);

                    await _image.DeleteImageAsync(fileName);
                }

                // Subir la nueva imagen a Cloudinary usando ImageService
                var imageUrl = await _image.UploadImageAsync(categoryRequest.ImgPath, $"categoria_{category.Id}");
                category.ImgUrl = imageUrl;
            }

            await _context.SaveChangesAsync();

            return category.MapCategoryTo();
        }
    }
}