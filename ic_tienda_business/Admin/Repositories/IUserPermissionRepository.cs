using ic_tienda_business.Admin.Dtos;

namespace ic_tienda_business.Admin.Repositories
{
    public interface IUserPermissionRepository
    {
        Task<PermisionResponse> RemoveAllPermissionsAsync(int userId);
    }
}