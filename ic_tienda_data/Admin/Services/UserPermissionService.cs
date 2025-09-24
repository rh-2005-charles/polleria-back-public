using ic_tienda_business.Admin.Dtos;
using ic_tienda_business.Admin.Repositories;
using ic_tienda_business.Admin.Services;

namespace ic_tienda_data.Admin.Services
{
    public class UserPermissionService : IUserPermissionService
    {
        private readonly IUserPermissionRepository _repository;
        public UserPermissionService(IUserPermissionRepository repository)
        {
            _repository = repository;
        }

        public async Task<PermisionResponse> RemoveAllPermissionsAsync(int userId)
        {
            return await _repository.RemoveAllPermissionsAsync(userId);
        }
    }
}