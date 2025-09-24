using ic_tienda.Attributes;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        [HttpPost("{userId}/assign-permissions")]
        [IsLogin]
        [HasRoles("admin")]
        public async Task<IActionResult> AssignPermissionsToUser(int userId, [FromBody] List<int> permissionIds)
        {
            await _permissionService.AssignPermissionsUserAsync(userId, permissionIds);
            return Ok("Permisos asigandos al usuario correctamente");
        }

        [HttpGet]
        [IsLogin]
        [HasRoles("admin")]
        public async Task<IActionResult> GetAllPermissions([FromQuery] QueryObject query)
        {
            var result = await _permissionService.GetAllAsync(query);
            return Ok(result);
        }
    }
}