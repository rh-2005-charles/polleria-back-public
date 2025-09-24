using ic_tienda_business.Admin.Dtos;

namespace ic_tienda_business.Admin.Services
{
    public interface IUserPermissionService
    {
        Task<PermisionResponse> RemoveAllPermissionsAsync(int userId);
    }
}