using ic_tienda_business.Admin.Dtos;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.Admin.Repositories
{
    public interface IAuthenticationUserRepository
    {
        Task<UserAppProfile> GetUserByEmailAsync(string email);
        Task<UserDto> GetUserByEmailWithPasswordAsync(string email);
        Task<int> CreateUserAsync(RegisterUserRequest userRequest);
        Task<IEnumerable<PermissionApp>> GetUserRolesAsync(int userId);
        Task<UserAppProfile> GetUserByIdAsync(int userId);
        Task UpdateUserAsync(UpdateUserRequest userRequest);
        Task AssignRoleToUserAsync(int userId, int roleId);
        Task RemoveRoleFromUserAsync(int userId, int roleId);
        Task<(IEnumerable<UserAppProfile> Items, int TotalCount)> GetAllAsync(
        string? search = null,
        int pageNumber = 1,
        int pageSize = 10,
        string sortBy = "id",
        bool ascending = false);

        Task<PaginatedResponse<UserAppProfile>> GetCompleteAsync(QueryObjectUser query);
    }
}