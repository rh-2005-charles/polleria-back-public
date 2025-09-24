using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        [HasRoles("admin", "crearProducto")]
        public async Task<IActionResult> Add([FromForm] ProductRequest productRequest)
        {
            var product = await _productService.AddAsync(productRequest);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var products = await _productService.GetAllAsync(query);
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        [HttpGet("discounts")]
        public async Task<IActionResult> GetAllProductDiscount([FromQuery] QueryPagined query)
        {
            var products = await _productService.GetAllProductDiscountAsync(query);
            return Ok(products);
        }

        [HttpGet("cards")]
        public async Task<IActionResult> GetAllProductInCard([FromQuery] CardQueryObject query)
        {
            var products = await _productService.GetAllProductInCardAsync(query);
            return Ok(products);
        }

        [HttpGet("availability/{id}")]
        public async Task<IActionResult> GetAvailability(int id)
        {
            await _productService.ProductAvailableAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        [IsLogin]
        [HasRoles("admin", "editarProducto")]
        public async Task<IActionResult> Update(int id, [FromForm] ProductRequest itemRequest)
        {
            await _productService.UpdateAsync(id, itemRequest);
            return Ok(new { message = "Producto actualizada exitosamente." });
        }

        [HttpPut("status/{id}")]
        [IsLogin]
        [HasRoles("admin", "editarProducto")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] ProductStatusUpdateRequest itemRequest)
        {
            bool isUpdated = await _productService.UpdateStatusAsync(id, itemRequest);
            if (!isUpdated)
            {
                return NoContent(); // No hubo cambios en el estado
            }
            return Ok(new { message = "Producto estado actualizada exitosamente." });
        }

        [HttpDelete("{id}")]
        [HasRoles("admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteAsync(id);
            return Ok(new { message = "Producto eliminada exitosamente." });
        }

    }
}