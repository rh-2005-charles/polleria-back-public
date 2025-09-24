using ic_tienda_business.Admin.Dtos;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.Admin.Services
{
    public interface IAuthenticationUserService
    {
        Task<LoginUserResponse> LoginAsync(LoginUserRequest request);
        Task<UserAppProfile> RegisterAsync(RegisterUserRequest request);
        Task<UserAppProfile> GetUserByIdAsync(int userId);
        Task UpdateUserAsync(UpdateUserRequest request);
        Task AssignRoleToUserAsync(int userId, int roleId);
        Task RemoveRoleFromUserAsync(int userId, int roleId);
        Task<(IEnumerable<UserAppProfile> Items, int TotalCount, int PageNumber, int PageSize)> GetAllAsync(
            string? search = null,
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "id",
            bool ascending = false);

        // new
        Task<PaginatedResponse<UserAppProfile>> GetCompleteAsync(QueryObjectUser query);

    }
}
