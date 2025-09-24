using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices.Mobile;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers.Mobile
{
    [Route("api/mobile/")]
    [ApiController]
    public class OrderMobileController : ControllerBase
    {
        private readonly IOrderMobileService _orderMobileService;

        public OrderMobileController(IOrderMobileService orderMobileService)
        {
            _orderMobileService = orderMobileService;
        }

        [HttpGet("order/in-process-delivery")]
        [HasRoles("pedidoVer", "pedidoEditar", "admin")]
        public async Task<ActionResult<PaginatedResponse<OrderResponse>>> GetAllInProcessDelivery([FromQuery] QueryObjectOrder query)
        {
            var result = await _orderMobileService.GetAllInProcessDeliveryAsync(query);
            return Ok(result);
        }

        [HttpPut("order/{orderId}/state")]
        [HasRoles("pedidoVer", "pedidoEditar", "admin")]
        public async Task<IActionResult> UpdateOrderState(int orderId, [FromBody] UpdateOrderStateRequest request)
        {
            var success = await _orderMobileService.UpdateOrderStateAsync(orderId, request);
            if (!success)
                return NotFound(new { message = "Pedido no encontrado o no se pudo actualizar" });

            return Ok(new { message = $"Estado del pedido actualizado a {request.NewState}" });
        }

        [HttpPost("{orderId}/upload-image")]
        [HasRoles("pedidoVer", "pedidoEditar", "admin")]
        public async Task<IActionResult> UploadOrderImage(int orderId, [FromForm] UpdateOrderImageRequest request)
        {
            var success = await _orderMobileService.UploadOrderImageAsync(orderId, request);

            if (!success)
                return NotFound("No se encontró la orden para actualizar la imagen.");

            return Ok(new { Message = "Imagen subida y guardada correctamente." });
        }

        //[HttpGet("order/full-details")]
        [HttpGet("order/process-delivery")]
        [HasRoles("pedidoVer", "pedidoEditar", "admin")]
        public async Task<IActionResult> GetAllOrders([FromQuery] QueryObjectOrder query)
        {
            var orders = await _orderMobileService.GetAllOrdersAsync(query);
            return Ok(orders);
        }

    }
}