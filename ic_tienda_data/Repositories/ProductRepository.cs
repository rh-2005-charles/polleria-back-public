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

#pragma warning disable CS8602
    public class ProductRepository : IProductRepository
    {
        private readonly IcTiendaDbContext _context;
        private readonly IImageService _image;
        public ProductRepository(IcTiendaDbContext context, IImageService imageFirebase)
        {
            _context = context;
            _image = imageFirebase;
        }

        //Correcto
        public async Task<ProductResponse> AddAsync(ProductRequest productRequest)
        {
            var errors = new List<string>();


            if (string.IsNullOrWhiteSpace(productRequest.Name))
                errors.Add("El nombre del producto es requerido.");

            if (productRequest.Price <= 0)
                errors.Add("El precio debe ser mayor que 0.");

            if (productRequest.Stock <= 0)
                errors.Add("El stock no puede ser negativo.");

            if (!await _context.Categories.AnyAsync(c => c.Id == productRequest.CategoryId))
                errors.Add("La categoría especificada no existe.");

            if (productRequest.DiscountId.HasValue && !await _context.Discounts
               .AnyAsync(d => d.Id == productRequest.DiscountId.Value))
                errors.Add("El descuento especificado no existe.");

            if (await _context.Products.AnyAsync(c => c.Name == productRequest.Name))
                errors.Add("Ya existe un producto con el mismo nombre.");

            if (errors.Any()) throw new ValidationException(errors);


            var product = ProductMapper.ToProductMap(productRequest);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            if (productRequest.ImgPath != null && productRequest.ImgPath.Length > 0)
            {
                product.ImgUrl = await _image.UploadImageAsync(productRequest.ImgPath, $"producto_{product.Id}");
                await _context.SaveChangesAsync();
            }


            // Crear registros en la tabla intermedia para los grupos de opciones
            if (productRequest.OptionIds != null && productRequest.OptionIds.Any())
            {
                var optionGroupProducts = productRequest.OptionIds.Select(optionIds => new OptionProduct
                {
                    ProductId = product.Id,
                    OptionId = optionIds
                }).ToList();

                _context.OptionProducts.AddRange(optionGroupProducts);
                await _context.SaveChangesAsync();
            }

            return product.ToProductResponseMap();
        }

        //Correcto
        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        //Correcto
        public async Task<PaginatedResponse<ProductResponse>> GetAllAsync(QueryObject query)
        {
            var productRes = _context.Products
                 .Include(p => p.Category)  // Incluye la categoría si la búsqueda por categoría es necesaria
                 .Include(p => p.Discount)  // Incluye el descuento si la búsqueda por descuento es necesaria
                 .AsQueryable();

            // Aplicar filtro de búsqueda
            if (!string.IsNullOrEmpty(query.Search))
            {
                productRes = productRes.Where(p => p.Name.Contains(query.Search));
            }


            // Aplicar ordenación dinámica
            switch (query.SortBy?.ToLower())
            {
                case "id":
                    productRes = query.IsDecsending ? productRes.OrderBy(p => p.Id) : productRes.OrderByDescending(p => p.Id);
                    break;
                case "name":
                    productRes = query.IsDecsending ? productRes.OrderBy(p => p.Name) : productRes.OrderByDescending(p => p.Name);
                    break;
                case "price":
                    productRes = query.IsDecsending ? productRes.OrderBy(p => p.Price) : productRes.OrderByDescending(p => p.Price);
                    break;
                case "stock":
                    productRes = query.IsDecsending ? productRes.OrderBy(p => p.Stock) : productRes.OrderByDescending(p => p.Stock);
                    break;
                case "discount":
                    productRes = query.IsDecsending ? productRes.OrderBy(p => p.Discount != null ? p.Discount.Percentage : 0)
                                    : productRes.OrderByDescending(p => p.Discount != null ? p.Discount.Percentage : 0);
                    break;
                default:
                    // Ordenación por defecto si sortBy no coincIde con ninguna propiedad
                    productRes = query.IsDecsending ? productRes.OrderBy(p => p.Id) : productRes.OrderByDescending(p => p.Id);
                    break;
            }

            var totalCount = await productRes.CountAsync();
            // Obtener los datos paginados
            var products = await productRes
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();


            var productResponses = products.Select(p => ProductMapper
                .MapToProductResponse(p, new List<AllOptionResponse>(),
                new List<CardavailableResponse>())).ToList();

            // if (query.PageNumber < 1) query.PageNumber = 1;
            // if (query.PageSize <= 0) query.PageSize = 10;

            var response = new PaginatedResponse<ProductResponse>
            {
                Items = productResponses,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
                //falta las categorias ids
            };

            return response;

        }

        //Correcto
        public async Task<PaginatedResponse<ProductResponse>> GetAllProductDiscountAsync(QueryPagined query)
        {
            var queryable = _context.Products
                .Include(p => p.Discount) // Incluir información del descuento
                .Include(p => p.CardProducts) // Incluir productos de menús
                    .ThenInclude(mcp => mcp.Card) // Incluir información del menú
                .Where(p => p.DiscountId != null && // Debe tener descuento
                            p.CardProducts.Any(mcp => mcp.Card.State)) // Estar en un menú activo
                .AsQueryable();

            var productResponses = queryable.Select(product => product.ToProductResponseMap());

            // Contar el total antes de la paginación
            var totalCount = await queryable.CountAsync();

            // Aplicar paginación
            var products = await queryable
                 .Skip((query.PageNumber - 1) * query.PageSize)
                 .Take(query.PageSize)
                 .ToListAsync();

            // Mapear los resultados
            // var mappedProducts = products.Select(product =>
            //     ProductMapper.MapToProductResponse(
            //         product,
            //         ProductMapper.MapOptionToResponse(product.OptionProducts.ToList()),
            //         ProductMapper.MapCardToResponse(product.CardProducts.ToList())
            //     )).ToList();

            // Usar el método de mapeo ya definido en ProductMapper
            //var (mappedProducts, _) = ProductMapper.MapProductsToResponses(products);

            var mappedProducts = products.Select(p => p.ToProductResponseMap()).ToList();
            // Retornar la respuesta paginada
            return new PaginatedResponse<ProductResponse>
            {
                Items = mappedProducts,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        //Correcto
        public async Task<PaginatedResponseProduct<ProductResponse>> GetAllProductInCardAsync(CardQueryObject query)
        {
            var items = _context.Cards
            .Where(mc => mc.State == true)
            .Include(mc => mc.CardProducts)
                .ThenInclude(mcp => mcp.Product)
                .ThenInclude(p => p.Discount)
            .SelectMany(mc => mc.CardProducts.Select(mcp => mcp.Product))
            .Distinct() // Asegurarse de que no se repitan los productos
            .AsQueryable();


            if (query.OnlyDiscounted)
            {
                items = items.Where(p => p.DiscountId != null && p.DiscountId > 0);
            }

            // Filtrar por ID de categoría
            if (query.CategoryQueryId.HasValue)
            {
                items = items.Where(p => p.CategoryId == query.CategoryQueryId.Value);
            }

            // Filtrar por rango de precios
            if (query.MinPrice.HasValue)
            {
                items = items.Where(p => p.Price >= query.MinPrice.Value);
            }
            if (query.MaxPrice.HasValue)
            {
                items = items.Where(p => p.Price <= query.MaxPrice.Value);
            }

            // Aplicar filtro de búsqueda
            if (!string.IsNullOrEmpty(query.Search))
            {
                items = items.Where(p => p.Name.Contains(query.Search));
            }

            // Contar el total de productos después de aplicar el filtro
            var totalCount = await items.CountAsync();

            // Aplicar ordenación dinámica
            switch (query.SortBy.ToLower())
            {
                case "id":
                    items = query.IsDecsending ? items.OrderBy(p => p.Id) : items.OrderByDescending(p => p.Id);
                    break;
                case "name":
                    items = query.IsDecsending ? items.OrderBy(p => p.Name) : items.OrderByDescending(p => p.Name);
                    break;
                case "price":
                    items = query.IsDecsending ? items.OrderBy(p => p.Price) : items.OrderByDescending(p => p.Price);
                    break;
                default:
                    items = query.IsDecsending ? items.OrderBy(p => p.Id) : items.OrderByDescending(p => p.Id);
                    break;
            }

            // Obtener los datos paginados
            var productPagined = await items
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

#pragma warning disable CS8604

            var mappedProducts = productPagined.Select(p => p.ToProductResponseMap()).ToList();

#pragma warning restore CS8604

            return new PaginatedResponseProduct<ProductResponse>
            {
                Items = mappedProducts,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
            };
        }

        //Correcto
        public async Task<ProductResponse> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category) // Incluye la categoría
                .Include(p => p.Discount) // Incluye el descuento
                .Include(p => p.OptionProducts) // Incluye los grupos de opciones
                .ThenInclude(ogp => ogp.Option) // Incluye las opciones dentro de cada grupo
                    .ThenInclude(o => o.OptionDetails)
                    .Include(p => p.CardProducts) // Incluye los productos de menú
                    .ThenInclude(mcp => mcp.Card)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) throw new KeyNotFoundException($"El producto con ID {id} no fue encontrado.");

            // Mapea los grupos de opciones
            //var optionMap = ProductMapper.MapOptionsToResponse(product.OptionProducts);
            var optionMap = ProductMapper.MapOptionToResponse(product.OptionProducts.ToList());

            // Mapea las tarjetas de menú
            var menuCards = ProductMapper.MapCardToResponse(product.CardProducts.ToList());

            var productRespose = ProductMapper.MapToProductResponse(product, optionMap, menuCards);

            return productRespose;
        }

        //Correcto
        public async Task<bool> ProductAvailableAsync(int id)
        {
            var productWithMenuCards = await _context.CardProducts
                .Where(mcp => mcp.ProductId == id)
                .Include(mcp => mcp.Card) // Incluir los detalles de todas las cartas
                .ToListAsync();

            // Si no encontramos el producto en ninguna carta, devolver false
            if (productWithMenuCards == null || productWithMenuCards.Count == 0)
            {
                Console.WriteLine("No se encontró el producto en ninguna carta.");
                return false;
            }

            // Iterar sobre todas las cartas
            foreach (var item in productWithMenuCards)
            {
                var menuCard = item.Card;

                // Verificar si la carta está activa
                if (!menuCard.State)
                {
                    Console.WriteLine($"La carta {menuCard.Name} no está activa.");
                    continue; // Si la carta no está activa, continuar con la siguiente carta
                }

                // Obtener el día actual (en formato 0=Domingo, 1=Lunes, ..., 6=Sábado)
                var currentDay = (int)DateTime.Now.DayOfWeek;
                Console.WriteLine($"Día actual (formato 0-6): {currentDay}");

                // Ajustar el día de la semana para que lunes sea 1 y domingo sea 7
                if (currentDay == 0)
                {
                    currentDay = 7;  // Domingo se convierte en 7
                }

                Console.WriteLine($"Día ajustado para que lunes = 1, domingo = 7: {currentDay}");

                // Convertir el número entero de currentDay a DayOfWeek, que es un enum
                DayOfWeek dayEnum = (DayOfWeek)((currentDay % 7)); // Usa currentDay % 7 para ajustarlo al formato 0-6
                Console.WriteLine($"Día como DayOfWeek: {dayEnum}");

                // Imprimir los días disponibles para este producto en la carta
                Console.WriteLine("Días disponibles en la carta: " + string.Join(", ", menuCard.DayAvailable));

                // Verificar si el producto está disponible en el día actual (compara como DayOfWeek)
                if (!menuCard.DayAvailable.Contains(dayEnum)) // Comparar con el enum DayOfWeek
                {
                    Console.WriteLine($"El producto no está disponible en el día actual: {dayEnum}");
                    continue; // Si no está disponible en este día, continuar con la siguiente carta
                }

                // Obtener la hora actual
                var currentTime = DateTime.Now.TimeOfDay;
                Console.WriteLine($"Hora actual: {currentTime}");

                // Imprimir las horas de disponibilidad
                Console.WriteLine($"Horario de disponibilidad: {menuCard.StartTime} - {menuCard.EndTime}");

                // Verificar si la hora actual está dentro del rango de la carta
                if (currentTime < menuCard.StartTime || currentTime > menuCard.EndTime)
                {
                    Console.WriteLine($"La hora actual ({currentTime}) está fuera del rango: {menuCard.StartTime} - {menuCard.EndTime}");
                    continue; // Si la hora no está dentro del rango, continuar con la siguiente carta
                }

                // Si pasa todas las validaciones, devolver true
                Console.WriteLine("El producto está disponible en esta carta.");
                return true;
            }
            // Si después de revisar todas las cartas no está disponible, devolver false
            Console.WriteLine("El producto no está disponible en ninguna carta.");
            return false;
        }

        //Correcto
        public async Task<ProductResponse> UpdateAsync(int id, ProductRequest productRequest)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                throw new KeyNotFoundException("Producto no encontrado.");

            // Obtener los IDs de opciones actuales en el producto
            var currentOptionIds = await _context.OptionProducts
                .Where(mcp => mcp.ProductId == product.Id)
                .Select(mcp => mcp.OptionId)
                .ToListAsync();

            // Usar HasChanges correctamente
            if (!product.HasChanges(productRequest, currentOptionIds))
            {
                return product.ToProductResponseMap(); // Retorna sin actualizar si no hay cambios
            }

            var errors = new List<string>();

            // Validaciones de datos
            if (string.IsNullOrWhiteSpace(productRequest.Name))
                errors.Add("El nombre del producto es requerido.");

            if (productRequest.Price <= 0) errors.Add("El precio debe ser mayor que 0.");

            if (productRequest.Stock < 0) errors.Add("El stock no puede ser negativo.");

            if (!await _context.Categories.AnyAsync(c => c.Id == productRequest.CategoryId))
                errors.Add("La categoría especificada no existe.");

            if (productRequest.DiscountId.HasValue && !await _context.Discounts
                .AnyAsync(d => d.Id == productRequest.DiscountId.Value))
                errors.Add("El descuento especificado no existe.");

            // if (await _context.Products.AnyAsync(c => c.Name == productRequest.Name))
            //     errors.Add("Ya existe un producto con el mismo nombre.");

            if (product.Name != productRequest.Name &&
                    await _context.Products.AnyAsync(c => c.Name == productRequest.Name))
            {
                errors.Add("Ya existe un producto con el mismo nombre.");
            }

            if (errors.Any())
                throw new ValidationException(errors);

            product.MapUpdateFrom(productRequest);

            // Manejar la imagen solo si se proporciona una nueva
            if (productRequest.ImgPath != null && productRequest.ImgPath.Length > 0)
            {
                // Eliminar la imagen anterior si existe
                if (!string.IsNullOrEmpty(product.ImgUrl))
                {
                    var fileName = _image.GetPublicIdFromUrl(product.ImgUrl);

                    await _image.DeleteImageAsync(fileName);
                }

                // Subir la nueva imagen a Cloudinary usando ImageService
                var imageUrl = await _image.UploadImageAsync(productRequest.ImgPath, $"product_{product.Id}");
                product.ImgUrl = imageUrl;
            }

            // Actualizar las asociaciones en la tabla intermedia
            // Eliminar siempre las asociaciones existentes
            var existingAssociations = _context.OptionProducts.Where(ogp => ogp.ProductId == product.Id);
            _context.OptionProducts.RemoveRange(existingAssociations);

            // Si.OptionIds no es nulo ni vacío, agregamos las nuevas asociaciones
            if (productRequest.OptionIds != null && productRequest.OptionIds.Any())
            {
                var newAssociations = productRequest.OptionIds.Select(optionIds => new OptionProduct
                {
                    ProductId = product.Id,
                    OptionId = optionIds
                }).ToList();

                _context.OptionProducts.AddRange(newAssociations);
                await _context.SaveChangesAsync();
            }

            // Actualizar el descuento si se proporciona
            product.CategoryId = productRequest.CategoryId;
            product.DiscountId = productRequest.DiscountId;

            await _context.SaveChangesAsync();

            return product.ToProductResponseMap();

        }

        //Correcto
        public async Task<bool> UpdateStatusAsync(int id, ProductStatusUpdateRequest productStatusUpdateRequest)
        {
            // Buscar el producto existente por ID
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException("Producto no encontrado.");
            }

            // Verificar si el estado ha cambiado
            if (product.State == productStatusUpdateRequest.Status)
            {
                return false; // No hubo cambios
            }

            // Actualizar el estado del producto
            product.State = productStatusUpdateRequest.Status;

            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();

            return true; // Indica que la actualización se realizó correctamente
        }
    }

#pragma warning restore CS8602
}