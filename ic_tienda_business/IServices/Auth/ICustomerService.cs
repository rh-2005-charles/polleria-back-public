using ic_tienda_business.Dtos.Otros;
using ic_tienda_business.Dtos.Requests.Auth;
using ic_tienda_business.Dtos.Requests.VerificationCode;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IServices.Auth
{
    public interface ICustomerService
    {
        Task<CustomerResponse> RegisterAsync(CustomerRegisterRequest customerRegisterRequest);
        Task<CustomerResponse> VerifyEmailAsync(string token);
        Task<LoginResponseCustomer> LoginAsync(CustomerLoginRequest customerLogin);
        Task<CustomerResponse> GetByIdAsync(int id);
        //Task<CustomerRequest> AddAsync(CustomerRequest customerRequest);
        Task<CustomerResponse> UpdateEmailAsync(int id, CustomerRequest customerRequest);
        Task<PaginatedResponse<CustomerDetailResponse>> GetAllAsync(QueryObject query);
        Task DeleteAsync(int id);
        Task<string> ForgotPasswordAsync(ForgotPasswordRequest request);
        Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
        Task<CustomerDetailResponse> GetCustomerDetailsAsync(int customerId);
        Task<PaginatedResponse<AddressResponse>> GetAddressByCustomerIdAsync(int id, QueryObjectCustomer query);
        //Task<CustomerResponse> GetByVerificationTokenAsync(string token);
        //Task<CustomerResponse> GetByEmailAsync(string email);
        //Task<bool> ExistsByEmailAsync(string email);

        // new para verificaion de email
        Task<LoginResponseCustomer> VerifyEmailAndLoginAsync(VerificationRequest request);
    }
}