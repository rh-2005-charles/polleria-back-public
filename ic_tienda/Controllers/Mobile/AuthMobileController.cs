using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_business.IServices.Mobile;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers.Mobile
{
    [Route("api/mobile/")]
    [ApiController]
    public class AuthMobileController : ControllerBase
    {
        private readonly IAuthMobileService _service;
        public AuthMobileController(IAuthMobileService service)
        {
            _service = service;
        }

        [HttpPost("validate-credentials")]
        public async Task<ActionResult<SimpleResponse>> ValidateCredentials([FromBody] LoginMobileRequest request)
        {
            var response = await _service.ValidateCredentialsAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpPost("init-verification")]
        public async Task<ActionResult<SimpleResponse>> InitVerification([FromBody] InitVerificationRequest request)
        {
            var response = await _service.InitVerificationAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpPost("complete-verification")]
        public async Task<ActionResult<LoginMobileResponse>> CompleteVerification([FromBody] CompleteVerificationRequest request)
        {
            var response = await _service.CompleteVerificationAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}