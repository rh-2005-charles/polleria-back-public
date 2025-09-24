using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepository;
        public AddressService(IAddressRepository addressRepository)
        {
            _addressRepository = addressRepository;
        }

        public async Task<AddressResponse> AddAsync(AddressRequest addressRequest)
        {
            return await _addressRepository.AddAsync(addressRequest);
        }

        public async Task<bool> DeteleAsync(int addressId, int customerId)
        {
            return await _addressRepository.DeteleAsync(addressId, customerId);
        }

        public async Task<AddressResponse> GetByIdAsync(int id)
        {
            return await _addressRepository.GetByIdAsync(id);
        }

        public async Task<AddressResponse> UpdateAsync(int id, AddressRequest addressRequest)
        {
            return await _addressRepository.UpdateAsync(id, addressRequest);
        }
    }
}