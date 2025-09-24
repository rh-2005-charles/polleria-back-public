using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;
using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_business.IServices.Auth;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ic_tienda_data.Services.Auth
{
    public class AuthGoogleService : IAuthGoogleService
    {
        private readonly IcTiendaDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly string _firebaseConfigPath;
        public AuthGoogleService(IcTiendaDbContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _context = context;

            // Obtiene la ruta del archivo de configuración de Firebase
            _firebaseConfigPath = Path.Combine(Directory.GetCurrentDirectory(),
                _configuration["Authentication:Firebase:CredentialPath"]);

            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    // Carga las credenciales desde el archivo JSON
                    Credential = GoogleCredential.FromFile(_firebaseConfigPath)
                });
            }

        }

        public async Task<AuthResponse> ExternalLoginAsync(ExternalAuthRequest externalAuth)
        {
            if (externalAuth == null || string.IsNullOrEmpty(externalAuth.Provider))
                return new AuthResponse { ErrorMessage = "Invalid authentication data." };

            if (externalAuth.Provider == "FirebaseGoogle")
            {
                FirebaseToken decodedToken;

                try
                {
                    // Verifica el token de Firebase
                    decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(externalAuth.IdToken);
                }
                catch (Exception ex)
                {
                    return new AuthResponse { ErrorMessage = "Invalid Firebase token:" + ex.Message };
                }

                // Obtiene el email del usuario
                var email = decodedToken.Claims["email"]?.ToString();
                if (string.IsNullOrEmpty(email))
                    return new AuthResponse { ErrorMessage = "Email not found in token." };

                // Busca o crea el usuario en tu base de datos
                var customer = _context.Customers.FirstOrDefault(u => u.Email == email);

                if (customer == null)
                {
                    customer = new Customer
                    {
                        Email = email,
                        IsEmailVerified = true,
                        Password = "firebase-auth",
                        VerificationToken = null
                    };

                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();
                }

                // Genera el token JWT de tu aplicación
                var token = GenerateJwtToken(customer);

                return new AuthResponse
                {
                    IsAuthSuccessful = true,
                    Token = token,
                    Provider = externalAuth.Provider,
                    Customer = new CustomerDto
                    {
                        Id = customer.Id,
                        Email = customer.Email,
                        IsEmailVerified = customer.IsEmailVerified
                    }
                };

            }

            return new AuthResponse { ErrorMessage = "Provider not supported." };
        }

        private string GenerateJwtToken(Customer customer)
        {
            var jwtKey = _configuration["Jwt:Key"];

            if (string.IsNullOrEmpty(jwtKey))
                throw new ArgumentException("Jwt:Key no está configurado en appsettings.json");

            var claims = new[]
            {
                new Claim(ClaimTypes.Email, customer.Email),
                new Claim(ClaimTypes.NameIdentifier, customer.Id.ToString()),
                new Claim("UserType", "Customer") // Mismo claim que en login tradicional
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Misma duración que el login tradicional (5 horas)
            var expires = DateTime.Now.AddHours(5);

            var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],
                _configuration["Jwt:Audience"],
                claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}