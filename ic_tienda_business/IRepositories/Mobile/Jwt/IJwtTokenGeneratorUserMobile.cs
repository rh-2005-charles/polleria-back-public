using ic_tienda_business.Dtos.Responses.Mobile;

namespace ic_tienda_business.IRepositories.Mobile.Jwt
{
    public interface IJwtTokenGeneratorUserMobile
    {
        string GenerateToken(UserProfileDto userProfileMobile);
        UserProfileDto ValidateToken(string token);
    }
}