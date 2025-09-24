using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_business.IRepositories.Mobile;
using ic_tienda_business.IRepositories.Mobile.Jwt;
using ic_tienda_data.Services.Auth;
using ic_tienda_data.sources.BaseDeDatos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ic_tienda_data.Repositories.Mobile
{
    public class AuthMobileRepository : IAuthMobileRepository
    {
        private readonly IcTiendaDbContext _context;
        private readonly VerificationEmailService _emailService;
        private readonly IMemoryCache _memoryCache;
        private readonly IJwtTokenGeneratorUserMobile _jwtToken;
        public AuthMobileRepository(IcTiendaDbContext context,
        VerificationEmailService emailService, IMemoryCache cache, IJwtTokenGeneratorUserMobile jwtToken)
        {
            _context = context;
            _emailService = emailService;
            _memoryCache = cache;
            _jwtToken = jwtToken;
        }

        public async Task<string> GenerateJwtTokenAsync(UserProfileDto profile)
        {
            // Verificar permisos mínimos requeridos
            if (profile.Permissions == null ||
                !profile.Permissions.Any(p => p.Name == "pedidoVer") ||
                !profile.Permissions.Any(p => p.Name == "pedidoEditar"))
            {
                throw new UnauthorizedAccessException("El usuario no tiene los permisos requeridos");
            }

            return _jwtToken.GenerateToken(profile);
        }

        public async Task<UserProfileDto> GetUserProfileAsync(string email)
        {
            var user = await _context.Users
                            .Include(u => u.PermissionUsers)
                                .ThenInclude(u => u.Permission)
                            .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return null;

            return new UserProfileDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Rol = user.Role,
                Permissions = user.PermissionUsers?
                    .Select(pu => new PermissionDto
                    {
                        Id = pu.Permission.Id,
                        Name = pu.Permission.Name
                    }).ToList()
            };


        }

        public async Task<bool> InitVerificationProcessAsync(string email, string verificationType)
        {
            if (verificationType == "two-verification")
            {
                var code = GenerateRandomCode(6);
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

                _memoryCache.Set(email, code, cacheEntryOptions);
                // Ahora esperamos el resultado bool del método

                bool emailSent = await _emailService.SendVerificationCodeAsync(email, code);
                return emailSent;
            }
            else if (verificationType == "one-verification")
            {
                // Para biometría, solo verificamos que el usuario existe
                var userBiometric = await _context.Users.AnyAsync(u => u.Email == email);

                if (!userBiometric) return false;

                return true;
            }

            return false;
        }

        private string GenerateRandomCode(int length)
        {
            var random = new Random();
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public async Task<bool> ValidateCredentialsAsync(string email, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return false;

            return BCrypt.Net.BCrypt.Verify(password, user.Password);
        }

        public async Task<LoginMobileResponse> CompleteVerificationAsync(string email, string code = null)
        {
            // Verificación biométrica (one-verification)
            if (code == null)
            {
                var profile = await GetUserProfileAsync(email);
                if (profile == null)
                {
                    return new LoginMobileResponse { Success = false, Message = "Usuario no encontrado" };
                }

                var token = await GenerateJwtTokenAsync(profile);
                return new LoginMobileResponse
                {
                    Success = true,
                    Message = "Autenticación biométrica exitosa",
                    Token = token,
                    Profile = profile
                };
            }
            // Verificación con código (two-verification)
            if (!_memoryCache.TryGetValue(email, out string savedCode) || savedCode != code)
            {
                return new LoginMobileResponse { Success = false, Message = "Código inválido o expirado" };
            }

            var profileWithCode = await GetUserProfileAsync(email);
            if (profileWithCode == null)
            {
                return new LoginMobileResponse { Success = false, Message = "Usuario no encontrado" };
            }

            var tokenWithCode = await GenerateJwtTokenAsync(profileWithCode);
            return new LoginMobileResponse
            {
                Success = true,
                Message = "Autenticación con código exitosa",
                Token = tokenWithCode,
                Profile = profileWithCode
            };
        }
    }
}