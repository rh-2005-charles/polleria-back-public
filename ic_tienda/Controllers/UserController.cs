using ic_tienda.Attributes;
using ic_tienda_business.Admin.Dtos;
using ic_tienda_business.Admin.Services;
using ic_tienda_business.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IAuthenticationUserService _authenticationUserService;

        private readonly IUserPermissionService _userPermissionService;
        public UserController(IAuthenticationUserService authenticationUserService, IUserPermissionService permissionService)
        {
            _authenticationUserService = authenticationUserService;
            _userPermissionService = permissionService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserRequest request)
        {
            try
            {
                var response = await _authenticationUserService.LoginAsync(request);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error en el servidor", error = ex.Message });
            }
        }

        [IsLogin]
        [HasRoles("admin")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
        {
            try
            {
                var profile = await _authenticationUserService.RegisterAsync(request);
                return CreatedAtAction(nameof(Login), new { id = profile.Id }, profile);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [IsLogin]
        public async Task<IActionResult> GetUserById(int id)
        {
            // Recupera el perfil del cliente desde el contexto
            var customerProfile = (UserDto?)HttpContext.Items["customerProfile"];

            // Verifica si el cliente está logeado y su ID coincide, o si el usuario es admin
            if ((customerProfile != null && customerProfile.Id == id) || User.IsInRole("admin"))
            {
                try
                {
                    var profile = await _authenticationUserService.GetUserByIdAsync(id);
                    return profile != null ? Ok(profile) : NotFound();
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "Error en el servidor", error = ex.Message });
                }
            }

            return Unauthorized(new { code = "403", message = "No tienes permisos para acceder a este perfil." });
        }

        [IsLogin]
        [HasRoles("admin")]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserRequest request)
        {
            try
            {
                await _authenticationUserService.UpdateUserAsync(request);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [IsLogin]
        [HasRoles("admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryObjectUser query)
        {
            try
            {
                var res = await _authenticationUserService.GetCompleteAsync(query);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }


        [IsLogin]
        [HasRoles("admin")]
        [HttpDelete("{userId}/permission")]
        public async Task<IActionResult> RemovePermission(int userId)
        {
            var result = await _userPermissionService.RemoveAllPermissionsAsync(userId);
            return Ok(result);
        }
    }
}