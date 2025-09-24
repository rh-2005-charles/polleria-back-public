using ic_tienda_business.Dtos.Responses.Auth;

namespace ic_tienda_business.IServices.Auth
{
    public interface IAuthGoogleService
    {
        Task<AuthResponse> ExternalLoginAsync(ExternalAuthRequest externalAuth);
    }
}