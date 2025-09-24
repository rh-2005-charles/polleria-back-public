using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;

namespace ic_tienda_business.IRepositories
{
    public interface IAddressRepository
    {
        Task<AddressResponse> GetByIdAsync(int id);
        Task<AddressResponse> AddAsync(AddressRequest addressRequest);
        Task<AddressResponse> UpdateAsync(int id, AddressRequest addressRequest);

        Task<bool> DeteleAsync(int addressId, int customerId);
    }
}