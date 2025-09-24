using ic_tienda_business.Admin.Dtos;

namespace ic_tienda_business.Admin.Jwt
{
    public interface IJwtTokenGeneratorUser
    {
        string GenerateToken(UserAppProfile userAppProfile);
        UserAppProfile ValidateToken(string token);
    }
}