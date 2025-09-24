using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardController : ControllerBase
    {
        private readonly ICardService _cardService;
        public CardController(ICardService cardService)
        {
            _cardService = cardService;
        }

        [HttpPost]
        [IsLogin]
        [HasRoles("admin", "cartaCrear")]
        public async Task<IActionResult> Create(CardRequest itemRequest)//[FromForm]
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return bad request if model state is invalid
            }

            var createItem = await _cardService.AddAsync(itemRequest);
            return CreatedAtAction(nameof(GetById), new { id = createItem.Id }, createItem);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] CardQueryObject query)
        {
            var items = await _cardService.GetAllAsync(query);
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _cardService.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(item);
        }

        [HttpGet("{id}/products")]
        //[HttpGet("{id}/products")]
        //public async Task<IActionResult> GetByIdFilterAsync(int id, [FromQuery] CardQueryObject query)
        public async Task<IActionResult> GetByIdFilterAsync(int id, [FromQuery] CardQueryObject query)
        {
            query.CardQueryId = id;
            var item = await _cardService.GetByIdFilterAsync(query);
            if (item == null) return NotFound();

            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, CardRequest itemRequest)//[FromForm]
        {
            await _cardService.UpdateAsync(id, itemRequest);

            return Ok(new { message = "Carta actualizada exitosamente." });
        }

        [HttpPut("status/{id}")]
        [IsLogin]
        [HasRoles("admin", "cartaEditar")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] CardStateUpdateRequest itemRequest)//[FromForm]
        {
            bool isUpdated = await _cardService.UpdateStatusAsync(id, itemRequest);

            if (!isUpdated)
            {
                return NoContent(); // No hubo cambios en el estado
            }

            return Ok(new { message = "Carta actualizada exitosamente." });
        }

        [HttpDelete("{id}")]
        [IsLogin]
        [HasRoles("admin", "cartaEliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            await _cardService.DeleteAsync(id);
            return Ok(new { message = "Carta eliminada exitosamente." });
        }


    }
}