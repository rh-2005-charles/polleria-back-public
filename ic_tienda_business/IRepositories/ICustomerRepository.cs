using ic_tienda_business.Dtos.Requests.Auth;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories
{
    public interface ICustomerRepository
    {
        Task<CustomerResponse> GetByIdAsync(int id);
        //Task<CustomerResponse> AddAsync(CustomerRequest customerRequest);
        //Task<CustomerRequest> AddAsync(CustomerRequest customerRequest);
        Task<CustomerResponse> AddAsync(CustomerResponse customerResponse);

        Task<CustomerResponse> GetByVerificationTokenAsync(string token);
        Task<CustomerResponse> VerifyEmailAsync(CustomerVerifyEmailRequest customerVerifyEmailRequest);
        Task<CustomerResponse> UpdateEmailAsync(int id, CustomerRequest customerRequest);
        Task DeleteAsync(int id);
        Task<CustomerResponse> GetByEmailAsync(string email);
        Task<PaginatedResponse<CustomerDetailResponse>> GetAllAsync(QueryObject query);
        Task<bool> ExistsByEmailAsync(string email);
        Task<CustomerDetailResponse> GetCustomerDetailsAsync(int customerId);
        Task<PaginatedResponse<AddressResponse>> GetAddressByCustomerIdAsync(int id, QueryObjectCustomer query);

        //Task<(IEnumerable<AdressDto> Items, int TotalCount)> GetAddressByCustomerIdAsync();

        //  Task<(IEnumerable<AdressDto> Items, int TotalCount)> GetAddressByCustomerIdAsync(
        //      int customerId,
        //      string? search = null,
        //      int pageNumber = 1,
        //      int pageSize = 10,
        //      string sortBy = "id",
        //      bool ascending = false);

        // actualizar verificado y email
        Task<bool> UpdatePasswordAsync(string email, string newPasswordHash);
        Task<bool> UpdateEmailVerificationStatusAsync(string email, bool isVerified);
    }
}