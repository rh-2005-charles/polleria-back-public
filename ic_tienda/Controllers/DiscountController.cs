using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountService _discountService;
        public DiscountController(IDiscountService discountService)
        {
            _discountService = discountService;
        }

        [HttpPost]
        [IsLogin]
        [HasRoles("admin", "descuentoCrear")]
        public async Task<IActionResult> Create([FromForm] DiscountRequest itemRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return bad request if model state is invalid
            }

            var createItem = await _discountService.AddAsync(itemRequest);
            return CreatedAtAction(nameof(GetById), new { id = createItem.Id }, createItem);
        }

        [HttpGet]
        [IsLogin]
        [HasRoles("admin")]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var items = await _discountService.GetAllAsync(query);
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _discountService.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(item);
        }

        [HttpPut("{id}")]
        [IsLogin]
        [HasRoles("admin", "descuentoEditar")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] DiscountRequest itemRequest)
        {
            await _discountService.UpdateAsync(id, itemRequest);

            return Ok(new { message = "Descuento actualizada exitosamente." });
        }

        [HttpDelete("{id}")]
        [IsLogin]
        [HasRoles("admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _discountService.DeleteAsync(id);
            return NoContent();
        }
    }
}