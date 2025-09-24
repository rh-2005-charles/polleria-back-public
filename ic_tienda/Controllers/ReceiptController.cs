using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiptController : ControllerBase
    {
        private readonly IReceiptService _receiptService;

        public ReceiptController(IReceiptService receiptService)
        {
            _receiptService = receiptService;
        }

        [HttpPost]
        [IsLogin]
        [HasRoles("admin", "generarComprobante")]
        public async Task<IActionResult> AddReceipt([FromBody] ReceiptRequest receiptRequest)
        {
            var result = await _receiptService.AddAsync(receiptRequest);
            return CreatedAtAction(nameof(GetReceiptById), new { id = result.Id }, result);
        }

        [HttpGet]
        [IsLogin]
        [HasRoles("admin", "generarComprobante")]
        public async Task<IActionResult> GetAll([FromQuery] QueryObjectReceipt query)
        {
            var result = await _receiptService.GetAllAsync(query);
            if (result == null) return NotFound();
            return Ok(result);
        }


        [HttpGet("{orderId}/pdf-url")]
        [IsLogin]
        [HasRoles("admin", "generarComprobante")]
        public async Task<IActionResult> GetReceiptPdfUrl(int orderId)
        {
            var pdfUrl = await _receiptService.GetPdfUrlAsync(orderId);

            if (pdfUrl == null)
            {
                return NotFound(new
                {
                    Message = $"No se encontró el recibo para la orden con ID {orderId} o no tiene PDF asociado"
                });
            }

            return Ok(new { PdfUrl = pdfUrl });
        }


        [HttpGet("{id}")]
        [IsLogin]
        [HasRoles("admin", "generarComprobante")]
        public async Task<IActionResult> GetReceiptById(int id)
        {
            var result = await _receiptService.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("order/{orderId}")]
        [IsLogin]
        [HasRoles("admin", "generarComprobante")]
        public async Task<IActionResult> GetReceiptByOrderId(int orderId)
        {
            // var result = await _receiptService.GetByOrderIdAsync(orderId);
            // //if (result == null) return NotFound();
            // return Ok(result);

            try
            {
                var result = await _receiptService.GetByOrderIdAsync(orderId);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ocurrió un error inesperado.", details = ex.Message });
            }
        }

        [HttpGet("next-number")]
        [IsLogin]
        [HasRoles("admin", "generarComprobante")]
        public async Task<IActionResult> GetNextReceiptNumber([FromQuery] string type)
        {
            var result = await _receiptService.GetNextReceiptNumberAsync(type);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [IsLogin]
        [HasRoles("admin", "generarComprobante")]
        public async Task<IActionResult> UpdateReceipt(int id, [FromBody] UpdateReceiptRequest updateReceiptRequest)
        {
            var result = await _receiptService.UpdateAsync(id, updateReceiptRequest);
            return Ok(result);
        }

        [HttpPost("send-email/{customerId}")]
        [IsLogin]
        [HasRoles("admin", "generarComprobante")]
        public async Task<IActionResult> SendReceiptEmail(int customerId, IFormFile file)
        {
            await _receiptService.SendReceiptEmailAsync(customerId, file);
            return NoContent();
        }
    }
}