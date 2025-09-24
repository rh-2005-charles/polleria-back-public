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
    public class OptionDetailController : ControllerBase
    {
        private readonly IOptionDetailService _optionDetailService;
        public OptionDetailController(IOptionDetailService optionDetailService)
        {
            _optionDetailService = optionDetailService;
        }

        [HttpPost]
        [IsLogin]
        [HasRoles("admin", "opcionCrear")]
        public async Task<IActionResult> Create([FromForm] OptionDetailRequest itemRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return bad request if model state is invalid
            }

            var createItem = await _optionDetailService.AddAsync(itemRequest);
            return CreatedAtAction(nameof(GetById), new { id = createItem.Id }, createItem);
        }

        [HttpGet]
        [IsLogin]
        [HasRoles("admin")]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var items = await _optionDetailService.GetAllAsync(query);
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _optionDetailService.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(item);
        }

        [HttpPut("{id}")]
        [IsLogin]
        [HasRoles("admin", "opcionEditar")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] OptionDetailRequest itemRequest)
        {
            await _optionDetailService.UpdateAsync(id, itemRequest);

            return Ok(new { message = "Opcion detail actualizada exitosamente." });
        }

        [HttpDelete("{id}")]
        [IsLogin]
        [HasRoles("admin", "opcionEliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            await _optionDetailService.DeleteAsync(id);
            return Ok(new { message = "Descuento eliminado exitosamente." });
        }
    }
}