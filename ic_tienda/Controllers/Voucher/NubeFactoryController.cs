using ic_tienda_business.Dtos.Requests.Voucher;
using ic_tienda_business.IServices.Voucher;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers.Voucher
{
    [ApiController]
    [Route("api/[controller]")]
    public class NubeFactoryController : ControllerBase
    {
        private readonly INubefactService _nubefactService;
        public NubeFactoryController(INubefactService nubefactService)
        {
            _nubefactService = nubefactService;
        }

        [HttpPost("emitir-comprobante")]
        public async Task<IActionResult> EmitirComprobante([FromBody] ComprobanteRequest request)
        {
            var response = await _nubefactService.EmitirComprobante(request);

            if (!string.IsNullOrEmpty(response.Errors))
                return BadRequest(response);

            return Ok(response);
        }
    }
}