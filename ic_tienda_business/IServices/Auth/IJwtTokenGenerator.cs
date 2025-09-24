using ic_tienda_business.Dtos.Responses.Auth;

namespace ic_tienda_business.IServices.Auth
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(CustomerResponse customer);
        CustomerResponse ValidateToken(string token);
        // CustomerDto ValidateToken(string token);


       
    }
}