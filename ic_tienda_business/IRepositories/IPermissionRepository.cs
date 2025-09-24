using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories
{
    public interface IPermissionRepository
    {
        Task<PaginatedResponse<PermissionResponse>> GetAllAsync(QueryObject query);
        Task AssignPermissionsUserAsync(int userId, List<int> permissionIds);
    }
}