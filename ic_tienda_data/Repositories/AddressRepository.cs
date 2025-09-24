using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.IRepositories;
using ic_tienda_data.Mapper;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using ic_tienda_utils.Utilities;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
    public class AddressRepository : IAddressRepository
    {
        private readonly IcTiendaDbContext _context;
        public AddressRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<AddressResponse> AddAsync(AddressRequest addressRequest)
        {
            var address = AddressMapper.MapToEntity(addressRequest);

            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();

            return AddressMapper.MapToAddressDto(address);
        }

        public async Task<bool> DeteleAsync(int addressId, int customerId)
        {
            var item = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.CustomerId == customerId);

            if (item == null) throw new NotFoundException($"La dirección con ID {addressId} no existe o no pertenece al cliente con ID {customerId}");

            _context.Addresses.Remove(item);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<AddressResponse> GetByIdAsync(int id)
        {
            var address = await _context.Addresses.FindAsync(id);

            if (address == null) throw new NotFoundException(nameof(Address), id);

            return AddressMapper.MapToAddressDto(address);
        }

        public async Task<AddressResponse> UpdateAsync(int id, AddressRequest addressRequest)
        {
            var address = await _context.Addresses.FindAsync(id);

            if (address == null) throw new NotFoundException(nameof(Address), id);

            AddressMapper.UpdateEntity(address, addressRequest);

            await _context.SaveChangesAsync();

            return AddressMapper.MapToAddressDto(address);
        }


    }
}