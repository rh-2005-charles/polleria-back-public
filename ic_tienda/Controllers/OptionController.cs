using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OptionController : ControllerBase
    {
        private readonly IOptionService _optionService;
        public OptionController(IOptionService optionService)
        {
            _optionService = optionService;
        }

        [HttpPost]
        [IsLogin]
        [HasRoles("admin", "opcionCrear")]
        public async Task<IActionResult> Create([FromForm] OptionRequest itemRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return bad request if model state is invalid
            }

            var createItem = await _optionService.AddAsync(itemRequest);
            return CreatedAtAction(nameof(GetById), new { id = createItem.Id }, createItem);
        }

        [HttpGet]
        [IsLogin]
        [HasRoles("admin")]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var items = await _optionService.GetAllAsync(query);
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _optionService.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(item);
        }

        [HttpPut("{id}")]
        [IsLogin]
        [HasRoles("admin", "opcionEditar")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] OptionRequest itemRequest)
        {
            await _optionService.UpdateAsync(id, itemRequest);

            return Ok(new { message = "Opcion actualizado exitosamente." });
        }

        [HttpDelete("{id}")]
        [IsLogin]
        [HasRoles("admin", "opcionEliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            await _optionService.DeleteAsync(id);

            return Ok(new { message = "Opcion eliminado exitosamente." });
            //return NoContent();
        }
    }
}