using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Responses.Mobile;

namespace ic_tienda_business.IServices.Mobile
{
    public interface IAuthMobileService
    {
        //  Task<LoginMobileResponse> LoginAsync(LoginMobileRequest request);
        //  Task<LoginMobileResponse> VerifyCodeAsync(VerifyCodeRequest request);

        // otros
        Task<SimpleResponse> ValidateCredentialsAsync(LoginMobileRequest request);
        Task<SimpleResponse> InitVerificationAsync(InitVerificationRequest request);
        Task<LoginMobileResponse> CompleteVerificationAsync(CompleteVerificationRequest request);


    }
}