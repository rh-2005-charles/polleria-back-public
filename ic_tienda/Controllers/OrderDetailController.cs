using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        private readonly IOrderDetailService _orderDetailService;
        public OrderDetailController(IOrderDetailService orderDetailService)
        {
            _orderDetailService = orderDetailService;
        }

        [HttpPost]
        public async Task<IActionResult> AddOrderDetail([FromBody] OrderDetailRequest request)
        {
            var result = await _orderDetailService.AddAsync(request);
            return CreatedAtAction(nameof(GetOrderDetailById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        [IsLogin]
        public async Task<IActionResult> GetOrderDetailById(int id)
        {
            var result = await _orderDetailService.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}