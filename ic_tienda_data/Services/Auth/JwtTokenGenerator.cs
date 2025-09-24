using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_business.IServices.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ic_tienda_data.Services.Auth
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly IConfiguration _configuration;

        public JwtTokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
        }

#pragma warning disable CS8604
        public string GenerateToken(CustomerResponse customer)
        {
            // 1. Define la clave de firma usando una clave secreta
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            // 2. Define los claims (información del usuario) que se incluirán en el token
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, customer.Email),
                new Claim(ClaimTypes.NameIdentifier, customer.Id.ToString()),
                new Claim("UserType", "Customer") // Claim específico
            };
            // 3. Crea el token JWT con los detalles configurados
            var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],   // El emisor del token
                _configuration["Jwt:Audience"],  // La audiencia para la que está destinado el token
                claims,                          // Los claims que contienen la información del usuario
                expires: DateTime.Now.AddHours(5), // Fecha y hora de expiración del token
                signingCredentials: creds);      // Credenciales para firmar el token

            // 4. Genera y retorna el token JWT en formato de cadena

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public CustomerResponse ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

#pragma warning restore CS8604
            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidAudience = _configuration["Jwt:Audience"]
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;

                // Extraer el email, ID y el tipo de usuario
                var email = jwtToken.Claims.First(claim => claim.Type == ClaimTypes.Email).Value;
                var idClaim = jwtToken.Claims.FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier);
                var userTypeClaim = jwtToken.Claims.FirstOrDefault(claim => claim.Type == "UserType");

                if (idClaim == null || userTypeClaim == null || userTypeClaim.Value != "Customer")
                {
                    throw new Exception("El token no es válido para un cliente.");
                }

                var id = int.Parse(idClaim.Value);

                Console.WriteLine($"Token validado: Email: {email}, ID: {id}"); // Agrega esta línea

                return new CustomerResponse { Id = id, Email = email };
            }
            catch (SecurityTokenException ex)
            {
                Console.WriteLine($"Error de validación de token: {ex.Message}");
                throw new KeyNotFoundException($"Error de validación de token"); ;
                //return null;
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error de formato: {ex.Message}");
                //return null;
                throw new KeyNotFoundException($"Error de formato"); ;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                // return null;
                throw new KeyNotFoundException($"Error inesperado"); ;

            }
        }
    }
}