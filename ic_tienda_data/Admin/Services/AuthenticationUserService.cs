using ic_tienda_business.Admin.Dtos;
using ic_tienda_business.Admin.Jwt;
using ic_tienda_business.Admin.Repositories;
using ic_tienda_business.Admin.Services;
using ic_tienda_business.Helpers;

namespace ic_tienda_data.Admin.Services
{
    public class AuthenticationUserService : IAuthenticationUserService
    {
        private readonly IAuthenticationUserRepository _authenticationUserRepository;
        private readonly IJwtTokenGeneratorUser _jwtTokenGenerator;

        public AuthenticationUserService(IAuthenticationUserRepository authenticationUserRepository, IJwtTokenGeneratorUser jwtTokenGenerator)
        {
            _authenticationUserRepository = authenticationUserRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }
        public async Task<LoginUserResponse> LoginAsync(LoginUserRequest request)
        {
            // Obtener el usuario por correo
            var userDto = await _authenticationUserRepository.GetUserByEmailWithPasswordAsync(request.Email);
            if (userDto == null || userDto.Email != request.Email)
            {
                throw new UnauthorizedAccessException("Credenciales inválidas");
            }

            // Verificar la contraseña encriptada
            if (!BCrypt.Net.BCrypt.Verify(request.Password, userDto.Password))
            {
                throw new Exception("Credenciales incorrectas.");
            }

            // Obtener los roles del usuario
            var roles = await _authenticationUserRepository.GetUserRolesAsync(userDto.Id);

            // Generar el perfil del usuario
            var user = new UserAppProfile
            {
                Id = userDto.Id, //Id en UserDto
                Name = userDto.Name,
                Email = userDto.Email,
                Rol = userDto.Rol,
                Permissions = roles.ToList() // Conversión a List<RolApp>
            };

            // Generar el token JWT
            var token = _jwtTokenGenerator.GenerateToken(user);

            return new LoginUserResponse
            {
                Token = token,
                Profile = user // Devolver el perfil del usuario
            };
        }

        public async Task<UserAppProfile> RegisterAsync(RegisterUserRequest request)
        {
            // Crear un nuevo usuario
            int userId = await _authenticationUserRepository.CreateUserAsync(request);

            // Retornar el perfil del nuevo usuario sin roles inicialmente
            return new UserAppProfile
            {
                Id = userId,
                Name = request.Name,
                Email = request.Email,
                Rol = request.Rol,
                Permissions = new List<PermissionApp>() // Inicialmente sin roles
            };
        }

        public async Task<UserAppProfile> GetUserByIdAsync(int userId)
        {
            return await _authenticationUserRepository.GetUserByIdAsync(userId);
        }

        public async Task UpdateUserAsync(UpdateUserRequest request)
        {
            await _authenticationUserRepository.UpdateUserAsync(request);
        }

        public async Task AssignRoleToUserAsync(int userId, int roleId)
        {
            await _authenticationUserRepository.AssignRoleToUserAsync(userId, roleId);
        }

        public async Task RemoveRoleFromUserAsync(int userId, int roleId)
        {
            await _authenticationUserRepository.RemoveRoleFromUserAsync(userId, roleId);
        }

        public async Task<(IEnumerable<UserAppProfile> Items, int TotalCount, int PageNumber, int PageSize)> GetAllAsync(string? search = null, int pageNumber = 1, int pageSize = 10, string sortBy = "id", bool ascending = false)
        {
            var result = await _authenticationUserRepository.GetAllAsync(search, pageNumber, pageSize, sortBy, ascending);
            return (result.Items, result.TotalCount, pageNumber, pageSize);
        }

        public async Task<PaginatedResponse<UserAppProfile>> GetCompleteAsync(QueryObjectUser query)
        {
            return await _authenticationUserRepository.GetCompleteAsync(query);
        }
    }
}