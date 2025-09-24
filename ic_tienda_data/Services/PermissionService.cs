using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices.Auth;

namespace ic_tienda_data.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository;
        public PermissionService(IPermissionRepository permissionRepository)
        {
            _permissionRepository = permissionRepository;
        }

        public async Task AssignPermissionsUserAsync(int userId, List<int> permissionIds)
        {
            await _permissionRepository.AssignPermissionsUserAsync(userId, permissionIds);
        }

        public async Task<PaginatedResponse<PermissionResponse>> GetAllAsync(QueryObject query)
        {
            return await _permissionRepository.GetAllAsync(query);
        }
    }
}