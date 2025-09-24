using ic_tienda_business.Dtos.Responses.Mobile;

namespace ic_tienda_business.IRepositories.Mobile
{
    public interface IAuthMobileRepository
    {
        Task<bool> ValidateCredentialsAsync(string email, string password);
        Task<UserProfileDto> GetUserProfileAsync(string email);
        // Task<bool> SaveVerificationCodeAsync(string email, string code);
        // Task<bool> ValidateVerificationCodeAsync(string email, string code);
        Task<string> GenerateJwtTokenAsync(UserProfileDto profile);

        // new 
        Task<bool> InitVerificationProcessAsync(string email, string verificationType);
        Task<LoginMobileResponse> CompleteVerificationAsync(string email, string code = null);
    }
}