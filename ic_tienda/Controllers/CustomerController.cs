using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests.Auth;
using ic_tienda_business.Dtos.Requests.VerificationCode;
using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IAuthGoogleService _service;

        public CustomerController(ICustomerService customerService, IAuthGoogleService authGoogleService)
        {
            _customerService = customerService;
            _service = authGoogleService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CustomerRegisterRequest request)
        {
            var response = await _customerService.RegisterAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] CustomerLoginRequest request)
        {
            var response = await _customerService.LoginAsync(request);
            return Ok(response);
        }

        [HttpGet("{id}")]
        [IsLogin]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _customerService.GetByIdAsync(id);
            return response != null ? Ok(response) : NotFound();
        }

        [HttpGet("details/{id}")]
        [IsLogin]
        public async Task<IActionResult> GetCustomerDetails(int id)
        {
            var response = await _customerService.GetCustomerDetailsAsync(id);
            return response != null ? Ok(response) : NotFound();
        }

        [HttpGet("addresses/{id}")]
        [IsLogin]
        public async Task<IActionResult> GetAddresses(int id, [FromQuery] QueryObjectCustomer query)
        {
            // Recupera el perfil del cliente desde el contexto
            var customerProfile = (CustomerResponse?)HttpContext.Items["customerProfile"];

            // Verifica si el cliente está logeado y su ID coincide o si el usuario es admin
            if (customerProfile != null && customerProfile.Id == id || User.IsInRole("admin"))
            {
                //query.CustomerId = id;

                var response = await _customerService.GetAddressByCustomerIdAsync(id, query);

                return Ok(response);
            }
            return Unauthorized(new { code = "403", message = "No tienes permisos para acceder a estas direcciones." });
        }


        [HttpGet]
        [IsLogin]
        [HasRoles("admin", "clienteVer")]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var response = await _customerService.GetAllAsync(query);
            return Ok(response);
        }

        [IsLogin]
        [HttpPut("{id}/update-email")]
        public async Task<IActionResult> UpdateEmail(int id, [FromBody] CustomerRequest request)
        {
            var response = await _customerService.UpdateEmailAsync(id, request);
            return Ok(response);
        }

        [HttpGet("verify")]
        public async Task<IActionResult> VerifyEmail([FromQuery] string token)
        {
            var response = await _customerService.VerifyEmailAsync(token);
            return response.IsEmailVerified ? Ok(response) : BadRequest("Token inválido o cuenta ya verificada.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _customerService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("LoginGoogle")]
        public async Task<IActionResult> ExternalLogin([FromBody] ExternalAuthRequest externalAuth)
        {
            var authResponse = await _service.ExternalLoginAsync(externalAuth);

            if (!authResponse.IsAuthSuccessful)
                return BadRequest(authResponse.ErrorMessage);

            return Ok(authResponse);
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerificationRequest request)
        {
            try
            {
                var response = await _customerService.VerifyEmailAndLoginAsync(request);
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }


        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            try
            {
                var message = await _customerService.ForgotPasswordAsync(request);
                return Ok(new { message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            try
            {
                var result = await _customerService.ResetPasswordAsync(request);
                return Ok(new { message = "Contraseña restablecida exitosamente" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }
    }
}