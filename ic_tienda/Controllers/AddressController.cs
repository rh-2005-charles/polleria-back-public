using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Otros;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpPost("{id}")]
        [IsLogin]
        public async Task<IActionResult> Add(int id, [FromBody] AddressRequest addressRequest)
        {
            // Recupera el perfil del cliente desde el contexto
            var customerProfile = (CustomerResponse?)HttpContext.Items["customerProfile"];

            // Verifica si el cliente está logeado y si el ID coincide
            if (customerProfile == null || customerProfile.Id != id)
            {
                return Unauthorized(new { code = "403", message = "No tienes permisos para crear una dirección para este cliente." });
            }
            try
            {
                addressRequest.CustomerId = id;

                var response = await _addressService.AddAsync(addressRequest);

                return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }

        [HttpGet("{id}")]
        [IsLogin]
        public async Task<IActionResult> GetById(int id)
        {
            //throw new Exception("Falla forzada en la base de datos para pruebas.");

            var response = await _addressService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPut("{customerId}/{id}")]
        [IsLogin]
        public async Task<IActionResult> Update(int id, int customerId, [FromBody] AddressRequest addressRequest)
        {
            if (id != addressRequest.Id)
            {
                return BadRequest("El ID proporcionado no coincide con el ID de la dirección.");
            }

            if (customerId != addressRequest.CustomerId)
            {
                return BadRequest("El ID proporcionado no coincide con el ID cliente.");
            }

            var response = await _addressService.UpdateAsync(id, addressRequest);
            return Ok(response);
        }

        [HttpDelete("{addressId}/{customerId}")]
        [IsLogin]
        public async Task<IActionResult> Delete(int addressId, int customerId)
        {
            // Recupera el perfil del cliente desde el contexto
            var customerProfile = (CustomerResponse?)HttpContext.Items["customerProfile"];

            // Verifica si el cliente está logeado y si el ID coincide
            if (customerProfile == null || customerProfile.Id != customerId)
            {
                return Unauthorized(new GeneralResponse
                {
                    Success = false,
                    TitleMessage = "Acceso no autorizado",
                    TextMessage = "No tienes permisos para eliminar direcciones de este cliente."
                });
            }

            var result = await _addressService.DeteleAsync(addressId, customerId);

            if (!result)
            {
                return BadRequest(new GeneralResponse
                {
                    Success = false,
                    TitleMessage = "Error al eliminar",
                    TextMessage = "No se pudo eliminar la dirección."
                });
            }

            return Ok(new GeneralResponse
            {
                Success = true,
                TitleMessage = "Dirección eliminada",
                TextMessage = "La dirección se eliminó correctamente."
            });
        }
    }
}