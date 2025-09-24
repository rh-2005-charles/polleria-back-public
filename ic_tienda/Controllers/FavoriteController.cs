using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriteController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpPost("{customerId}")]
        [IsLogin]
        public async Task<IActionResult> AddToFavorites(int customerId, [FromBody] FavoriteRequest request)
        {
            // Recupera el perfil del cliente desde el contexto
            var customerProfile = (CustomerResponse?)HttpContext.Items["customerProfile"];

            // Verifica si el cliente está logeado y si el ID coincide
            if (customerProfile == null || customerProfile.Id != customerId)
            {
                return Unauthorized(new { code = "403", message = "No tienes permisos para agregar un favorito." });

            }

            request.CustomerId = customerId;
            await _favoriteService.AddAsync(request);
            return CreatedAtAction(nameof(GetFavorites), new { customerId = request.CustomerId }, request);
            //return NoContent(); // 204 No Content
        }

        [HttpDelete("{customerId}")]
        [IsLogin]
        public async Task<IActionResult> RemoveFromFavorites(int customerId, [FromBody] FavoriteRequest request)
        {
            // Recupera el perfil del cliente desde el contexto
            var customerProfile = (CustomerResponse?)HttpContext.Items["customerProfile"];

            // Verifica si el cliente está logeado y si el ID coincide
            if (customerProfile == null || customerProfile.Id != customerId)
            {
                return Unauthorized(new { code = "403", message = "No tienes permisos para eliminar un favorito." });
            }

            //request.CustomerId = customerId;
            await _favoriteService.DeleteAsync(request);
            return NoContent(); // 204 No Content
        }

        [HttpGet("customer/{customerId}")]
        [IsLogin]
        public async Task<IActionResult> GetFavorites(int customerId, [FromQuery] QueryObjectCustomer query)
        {
            // Recupera el perfil del cliente desde el contexto
            var customerProfile = (CustomerResponse?)HttpContext.Items["customerProfile"];

            if (customerProfile == null || customerProfile.Id != customerId)
            {
                return Unauthorized(new { code = "403", message = "No tienes permisos para acceder a los favoritos de este cliente." });
            }

            query.CustomerId = customerId;
            var response = await _favoriteService.GetFavoritesByCustomerIdAsync(query);
            return Ok(response);
        }

        [HttpGet("customer/{customerId}/product/{productId}")]
        [IsLogin]
        public async Task<IActionResult> IsFavorite(int customerId, int productId)
        {
            // Recupera el perfil del cliente desde el contexto
            var customerProfile = (CustomerResponse?)HttpContext.Items["customerProfile"];

            // Verifica si el cliente está logeado y si el ID coincide
            if (customerProfile == null || customerProfile.Id != customerId)
            {
                return Unauthorized(new { code = "403", message = "No tienes permisos para verificar este favorito." });
            }

            var isFavorite = await _favoriteService.IsProductFavoriteAsync(customerId, productId);
            return Ok(isFavorite);
        }
    }
}