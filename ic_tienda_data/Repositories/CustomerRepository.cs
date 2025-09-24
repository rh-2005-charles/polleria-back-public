using ic_tienda_business.Dtos.Requests.Auth;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_data.Mapper;
using ic_tienda_data.Mapper.Auth;
using ic_tienda_data.sources.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
#pragma warning disable CS8604
#pragma warning disable CS8602
#pragma warning disable CS8601

    public class CustomerRepository : ICustomerRepository
    {
        private readonly IcTiendaDbContext _context;
        public CustomerRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<CustomerResponse> AddAsync(CustomerResponse customerResponse)
        {
            var customer = CustomerMapper.MapToCustomer(customerResponse);

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            customerResponse.Id = customer.Id;
            return customerResponse;
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsByEmailAsync(string email) =>
            await _context.Customers.AnyAsync(c => c.Email == email);
        // public async Task<bool> ExistsByEmailAsync(string email)
        // {await _context.Customers.AnyAsync(c => c.Email == email);}

        public async Task<PaginatedResponse<AddressResponse>> GetAddressByCustomerIdAsync(int id, QueryObjectCustomer query)
        {
            var queryable = _context.Addresses.AsQueryable();

            queryable = queryable.Where(a => a.CustomerId == id);

            // Aplicar filtro de búsqueda si se proporciona
            if (!string.IsNullOrEmpty(query.Search))
            {
                queryable = queryable.Where(a => a.Location.Contains(query.Search) || a.Reference.Contains(query.Search));
            }

            var totalCount = await queryable.CountAsync();

            var items = await queryable
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var mappedItems = items.MapToAddressDtoList();

            return new PaginatedResponse<AddressResponse>
            {
                Items = mappedItems,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<PaginatedResponse<CustomerDetailResponse>> GetAllAsync(QueryObject query)
        {
            var queryable = _context.Customers
                .Include(c => c.CustomerDetail)
                .Where(c => c.CustomerDetail != null)
                .AsQueryable();

            if (!string.IsNullOrEmpty(query.Search))
            {
                queryable = queryable.Where(c => c.CustomerDetail.Names.Contains(query.Search));
            }

            // Contar el total de elementos después de aplicar el filtro
            var totalCount = await queryable.CountAsync();

            var items = await queryable
               .Skip((query.PageNumber - 1) * query.PageSize)
               .Take(query.PageSize)
               .ToListAsync();

            var mappedItems = items.Select(c => c.CustomerDetail.MapCustomerDetailTo()).ToList();

            return new PaginatedResponse<CustomerDetailResponse>
            {
                Items = mappedItems,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<CustomerResponse> GetByEmailAsync(string email)
        {
            var customer = await _context.Customers.SingleOrDefaultAsync(c => c.Email == email);
            if (customer == null) return null;

            return new CustomerResponse
            {
                Id = customer.Id,
                Email = customer.Email,
                Password = customer.Password,
                IsEmailVerified = customer.IsEmailVerified
            };
        }

        public async Task<CustomerResponse> GetByIdAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) throw new KeyNotFoundException($"El cliente con ID {id} no fue encontrado.");

            return customer.MapToCustomerDto();
        }

        public async Task<CustomerResponse> GetByVerificationTokenAsync(string token)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.VerificationToken == token);

            // Verificar si el token es válido y no ha expirado
            if (customer == null)
            {
                // Puedes lanzar una excepción o manejar el error aquí
                throw new InvalidOperationException("El token es inválido.");
            }

#pragma warning disable CS8603
            // Convertir a CustomerDto
            return customer == null ? null : new CustomerResponse
            {
                Id = customer.Id,
                Email = customer.Email,
                IsEmailVerified = customer.IsEmailVerified,
                VerificationToken = customer.VerificationToken
            };
#pragma warning restore CS8603
        }

        public async Task<CustomerDetailResponse> GetCustomerDetailsAsync(int customerId)
        {
            var customer = await _context.Customers
                 .Include(c => c.CustomerDetail)
                 .FirstOrDefaultAsync(c => c.Id == customerId);

            //if (customer == null) throw new Exception("Cliente no encontrado.");
            //if (customer.CustomerDetail == null) throw new Exception("El cliente no tiene detalles registrados.");

            if (customer == null || customer.CustomerDetail == null)
            {
                return null;
            }

            return customer.CustomerDetail.MapToCustomerDetailResponse(customerId);
        }

        public async Task<CustomerResponse> UpdateEmailAsync(int id, CustomerRequest customerRequest)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) throw new KeyNotFoundException($"Customer no encontrado.");

            // Actualiza el correo si se proporciona
            if (!string.IsNullOrEmpty(customerRequest.Email))
            {
                customer.Email = customerRequest.Email;
                customer.IsEmailVerified = false; // Resetear verificación
                customer.VerificationToken = customerRequest.VerificationToken;
            }

            // Actualiza la contraseña si se proporciona
            if (!string.IsNullOrEmpty(customerRequest.Password))
            {
                customer.Password = BCrypt.Net.BCrypt.HashPassword(customerRequest.Password); // Encriptar la nueva contraseña
                customer.IsEmailVerified = customerRequest.IsEmailVerified;
            }

            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();

            return customer.MapCustomer();
        }

        public async Task<bool> UpdateEmailVerificationStatusAsync(string email, bool isVerified)
        {
            var customer = await _context.Customers
           .FirstOrDefaultAsync(c => c.Email == email);

            if (customer == null)
                return false;

            customer.IsEmailVerified = isVerified;
            _context.Customers.Update(customer);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdatePasswordAsync(string email, string newPasswordHash)
        {
            var customer = await _context.Customers
           .FirstOrDefaultAsync(c => c.Email == email);

            if (customer == null)
                return false;

            customer.Password = newPasswordHash;
            _context.Customers.Update(customer);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<CustomerResponse> VerifyEmailAsync(CustomerVerifyEmailRequest customerVerifyEmailRequest)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.VerificationToken == customerVerifyEmailRequest.VerificationToken);

            //if (customer == null) return null;
            if (customer == null) throw new KeyNotFoundException($"Customer no encontrado.");

            // Actualiza el estado de verificación
            customer.IsEmailVerified = true; // Marcar como verificado
            customer.VerificationToken = null; // Limpiar el token

            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();

            return customer.MapCustomerTo();
        }
    }

#pragma warning restore CS8604
#pragma warning restore CS8602
#pragma warning restore CS8601

}