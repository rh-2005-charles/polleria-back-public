using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ic_tienda_business.Admin.Dtos;
using ic_tienda_business.Admin.Jwt;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ic_tienda_data.Admin.Jwt
{
#pragma warning disable CS8603
#pragma warning disable CS8604
    public class JwtTokenGeneratorUser : IJwtTokenGeneratorUser
    {
        private readonly IConfiguration _configuration;

        public JwtTokenGeneratorUser(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Generar token
        public string GenerateToken(UserAppProfile userAppProfile)
        {
            // 1. Define la clave de firma usando una clave secreta
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 2. Define los claims (información del usuario) que se incluirán en el token
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, userAppProfile.Email),
                new Claim(ClaimTypes.NameIdentifier, userAppProfile.Id.ToString()),
                 new Claim("UserType", "User") // Claim específico
            };

            // 3. Agrega los roles como claims
            foreach (var role in userAppProfile.Permissions)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Name));
            }

            // 4. Crea el token JWT con los detalles configurados
            var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],   // El emisor del token
                _configuration["Jwt:Audience"],  // La audiencia para la que está destinado el token
                claims,                          // Los claims que contienen la información del usuario
                expires: DateTime.Now.AddHours(5), // Fecha y hora de expiración del token
                signingCredentials: creds);      // Credenciales para firmar el token

            // 5. Genera y retorna el token JWT en formato de cadena
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Validar token
        public UserAppProfile ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]); // Clave secreta para validar el token

            try
            {
                // Configura los parámetros de validación del token
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true, // Valida la clave de firma
                    IssuerSigningKey = new SymmetricSecurityKey(key), // Clave secreta para validar
                    ValidateIssuer = true, // Valida el emisor 
                    ValidateAudience = true, // Valida la audiencia
                    ValidIssuer = _configuration["Jwt:Issuer"], // Emisor válido
                    ValidAudience = _configuration["Jwt:Audience"] // Audiencia válida
                }, out SecurityToken validatedToken);

                // Extrae el token validado como un JwtSecurityToken
                var jwtToken = (JwtSecurityToken)validatedToken;

                // Extrae los datos principales del token (claims) email, ID y el tipo de usuario
                var email = jwtToken.Claims.First(claim => claim.Type == ClaimTypes.Email).Value;

                var id = int.Parse(jwtToken.Claims.First(claim => claim.Type == ClaimTypes.NameIdentifier).Value);
                
                var userTypeClaim = jwtToken.Claims.FirstOrDefault(claim => claim.Type == "UserType");

                // Verifica si el tipo de usuario es válido
                if (userTypeClaim == null || userTypeClaim.Value != "User")
                {
                    throw new Exception("El token no es válido para un usuario.");
                }

                // Obtener los roles desde los claims
                // Extrae los roles del token y los convierte en una lista de permisos
                var roles = jwtToken.Claims
                    .Where(claim => claim.Type == ClaimTypes.Role) // Filtra los claims de tipo Role
                    .Select(claim => new PermissionApp
                    {
                        Id = 0, // Opcional: ID no proporcionado en los claims
                        Name = claim.Value // Nombre del rol
                    })
                    .ToList();

                // Retorna un objeto UserAppProfile con los datos extraídos del token
                return new UserAppProfile { Id = id, Email = email, Permissions = roles };
            }
            catch
            {
                // Si la validación falla, retorna null
                return null;
            }
        }


    }
#pragma warning restore CS8603
#pragma warning restore CS8604

}

