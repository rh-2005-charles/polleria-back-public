using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.IRepositories;
using ic_tienda_data.Mapper;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_utils.Utilities;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
    public class CustomerDetailRepository : ICustomerDetailRepository
    {
        private readonly IcTiendaDbContext _context;
        public CustomerDetailRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<CustomerDetailResponse> AddAsync(CustomerDetailRequest customerDetailRequest)
        {
            var customerDetail = customerDetailRequest.MapToCustomerDetail();

            var errors = new List<string>();

            // Validaciones de campos requeridos
            if (string.IsNullOrWhiteSpace(customerDetailRequest.CustomerType))
                errors.Add("El tipo de cliente es requerido");

            if (string.IsNullOrWhiteSpace(customerDetailRequest.DocumentType))
                errors.Add("El tipo de documento es requerido");

            if (string.IsNullOrWhiteSpace(customerDetailRequest.DocumentNumber))
                errors.Add("El número de documento es requerido");

            if (string.IsNullOrWhiteSpace(customerDetailRequest.Names))
                errors.Add("Los nombres son requeridos");

            if (string.IsNullOrWhiteSpace(customerDetailRequest.PhoneN))
                errors.Add("El número de teléfono es requerido");

            if (string.IsNullOrWhiteSpace(customerDetailRequest.FiscalAddress) &&
                   customerDetailRequest.DocumentType?.ToUpper() == "RUC")
                errors.Add("La dirección fiscal es requerida para RUC");

            if (await _context.CustomerDetails.AnyAsync(c => c.DocumentNumber == customerDetailRequest.DocumentNumber))
                errors.Add("Ya existe ese numero de documento registrado");

            if (errors.Any())
                throw new ValidationException(errors);

            _context.CustomerDetails.Add(customerDetail);
            await _context.SaveChangesAsync();

            return customerDetail.MapCustomerDetailTo();
        }

        public async Task<CustomerDetailResponse> GetByIdAsync(int id)
        {
            var customerDetail = await _context.CustomerDetails.FindAsync(id);
            if (customerDetail == null) throw new KeyNotFoundException("Detalle de Cliente no encontrado.");

            return customerDetail.MapCustomerDetailTo();
        }

        public async Task<CustomerDetailResponse> UpdateAsync(int id, CustomerDetailRequest customerDetailRequest)
        {
            var customerDetail = await _context.CustomerDetails.FindAsync(id);
            if (customerDetail == null) throw new KeyNotFoundException("CustomerDetail no encontrado");

            if (!customerDetail.HasChanges(customerDetailRequest))
            {
                throw new InvalidOperationException("No cambios detectados.");
            }

            customerDetail.UpdateFromRequest(customerDetailRequest);

            await _context.SaveChangesAsync();

            return customerDetail.MapCustomerDetailTo();

        }
    }
}