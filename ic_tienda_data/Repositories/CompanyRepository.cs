using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices.Images;
using ic_tienda_data.Mapper;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using ic_tienda_utils.Utilities;
using ic_tienda_utils.Validations;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly IcTiendaDbContext _context;
        private readonly IImageService _image;

        public CompanyRepository(IcTiendaDbContext context, IImageService imageService)
        {
            _context = context;
            _image = imageService;
        }

        public async Task<CompanyResponse> AddAsync(CompanyRequest companyRequest)
        {
            // Validaciones básicas de formato
            var validationErrors = new List<string>();

            if (string.IsNullOrEmpty(companyRequest.Name))
                validationErrors.Add("El nombre es requerido");

            if (string.IsNullOrEmpty(companyRequest.Ruc) || companyRequest.Ruc.Length != 11)
                validationErrors.Add("El RUC debe tener 11 caracteres");

            if (companyRequest.BusinessClosingTimeLab <= companyRequest.BusinessOpeningTimeLab)
                validationErrors.Add("La hora de cierre laboral debe ser después de la hora de apertura");

            if (companyRequest.BusinessClosingTimeFin <= companyRequest.BusinessOpeningTimeFin)
                validationErrors.Add("La hora de cierre de fin de semana debe ser después de la hora de apertura");

            if (validationErrors.Any())
                throw new ValidationException(validationErrors);

            // Validación de negocio (422)
            if (await _context.Companies.AnyAsync(c => c.Ruc == companyRequest.Ruc))
                throw new UnprocessableEntityException("Ya existe una compañía con este RUC");


#pragma warning disable CS8604
            DataValidator.ValidateRequiredImage(companyRequest.ImgPath, "Logo Empresa");
#pragma warning restore CS8604

            var company = new Company
            {
                Name = companyRequest.Name,
                Email = companyRequest.Email,
                Ruc = companyRequest.Ruc,
                Location = companyRequest.Location,
                PhoneN = companyRequest.PhoneN,
                BusinessOpeningTimeLab = companyRequest.BusinessOpeningTimeLab,
                BusinessClosingTimeLab = companyRequest.BusinessClosingTimeLab,
                BusinessOpeningTimeFin = companyRequest.BusinessOpeningTimeFin,
                BusinessClosingTimeFin = companyRequest.BusinessClosingTimeFin,
                BusinessDays = companyRequest.BusinessDays
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            if (companyRequest.ImgPath != null && companyRequest.ImgPath.Length > 0)
                company.LogoUrl = await _image.UploadImageAsync(companyRequest.ImgPath, $"compania_{company.Id}");

            await _context.SaveChangesAsync();
            return company.MapCompanyTo();
        }

        public async Task<PaginatedResponse<CompanyResponse>> GetAllAsync(QueryObject query)
        {
            var queryable = _context.Companies.AsQueryable();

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
            var mappedItems = items.MapCompaniesTo();

            return new PaginatedResponse<CompanyResponse>
            {
                Items = mappedItems,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<CompanyResponse> GetByIdAsync(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
                throw new NotFoundException(nameof(Company), id);

            return company.MapCompanyTo();
        }

        public async Task<CompanyResponse> UpdateAsync(int id, CompanyRequest companyRequest)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
                throw new NotFoundException(nameof(Company), id);

            // Validaciones básicas
            var errors = new List<string>();

            // Verificar si hay cambios reales
            var hasChanges = company.Name != companyRequest.Name ||
                            company.Email != companyRequest.Email ||
                            company.Ruc != companyRequest.Ruc ||
                            company.Location != companyRequest.Location ||
                            company.PhoneN != companyRequest.PhoneN ||
                            company.BusinessOpeningTimeLab != companyRequest.BusinessOpeningTimeLab ||
                            company.BusinessClosingTimeLab != companyRequest.BusinessClosingTimeLab ||
                            company.BusinessOpeningTimeFin != companyRequest.BusinessOpeningTimeFin ||
                            company.BusinessClosingTimeFin != companyRequest.BusinessClosingTimeFin ||
                            company.BusinessDays != companyRequest.BusinessDays ||
                            (companyRequest.ImgPath != null && companyRequest.ImgPath.Length > 0);


            if (!hasChanges)
                errors.Add("No se detectaron cambios para actualizar");


            if (string.IsNullOrEmpty(companyRequest.Name))
                errors.Add("El nombre es requerido");

            if (companyRequest.BusinessClosingTimeLab <= companyRequest.BusinessOpeningTimeLab)
                errors.Add("La hora de cierre laboral debe ser después de la hora de apertura");

            // Validación de negocio para RUC duplicado
            if (await _context.Companies.AnyAsync(c => c.Id != id && c.Ruc == companyRequest.Ruc))
                errors.Add("El RUC ya está siendo usado por otra compañía");


            if (errors.Any())
                throw new ValidationException(errors);

            company.MapCompanyUpdateTo(companyRequest);

            // Manejar la imagen solo si se proporciona una nueva
            if (companyRequest.ImgPath != null && companyRequest.ImgPath.Length > 0)
            {
                // Eliminar la imagen anterior si existe
                if (!string.IsNullOrEmpty(company.LogoUrl))
                {
                    var fileName = _image.GetPublicIdFromUrl(company.LogoUrl);

                    await _image.DeleteImageAsync(fileName);
                }

                // Subir la nueva imagen a Cloudinary usando ImageService
                var imageUrl = await _image.UploadImageAsync(companyRequest.ImgPath, $"compania_{company.Id}");
                company.LogoUrl = imageUrl;
            }

            await _context.SaveChangesAsync();

            return company.MapCompanyTo();
        }
    }
}