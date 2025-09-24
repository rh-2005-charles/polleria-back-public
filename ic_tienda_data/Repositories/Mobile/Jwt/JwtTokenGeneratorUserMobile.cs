using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_business.IRepositories.Mobile.Jwt;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ic_tienda_data.Repositories.Mobile.Jwt
{
#pragma warning disable CS8603
#pragma warning disable CS8604
    public class JwtTokenGeneratorUserMobile : IJwtTokenGeneratorUserMobile
    {
        private readonly IConfiguration _configuration;
        public JwtTokenGeneratorUserMobile(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(UserProfileDto userProfileMobile)
        {
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, userProfileMobile.Email),
                new Claim(ClaimTypes.NameIdentifier, userProfileMobile.Id.ToString()),
                new Claim("UserType", "UserMobile")
            };

            foreach (var role in userProfileMobile.Permissions)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Name));
            }

            var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],
                _configuration["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddHours(10),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public UserProfileDto ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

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
                }, out SecurityToken validatedToken
                );

                var jwtToken = (JwtSecurityToken)validatedToken;

                var email = jwtToken.Claims.First(claim => claim.Type == ClaimTypes.Email).Value;

                var id = int.Parse(jwtToken.Claims.First(claim => claim.Type == ClaimTypes.NameIdentifier).Value);

                var userTypeClaim = jwtToken.Claims.FirstOrDefault(claim => claim.Type == "UserType");

                if (userTypeClaim == null || userTypeClaim.Value != "UserMobile")
                {
                    throw new Exception("El token no es válido para un usuario de mobile.");
                }

                var roles = jwtToken.Claims
                            .Where(claim => claim.Type == ClaimTypes.Role)
                            .Select(claim => new PermissionDto
                            {
                                Id = 0,
                                Name = claim.Value
                            }).ToList();

                return new UserProfileDto { Id = id, Email = email, Permissions = roles };


            }
            catch
            {
                return null;
            }
        }
    }
#pragma warning restore CS8603
#pragma warning restore CS8604
}