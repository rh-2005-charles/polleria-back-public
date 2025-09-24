using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [IsLogin]
        [HasRoles("admin")]
        [HttpPost]
        public async Task<IActionResult> Add([FromForm] CompanyRequest companyRequest)
        {
            var response = await _companyService.AddAsync(companyRequest);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [IsLogin]
        [HasRoles("admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var response = await _companyService.GetAllAsync(query);
            return Ok(response);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllCustomer([FromQuery] QueryObject query)
        {
            var response = await _companyService.GetAllAsync(query);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _companyService.GetByIdAsync(id);
            return Ok(response);
        }

        [IsLogin]
        [HasRoles("admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] CompanyRequest companyRequest)
        {
            var response = await _companyService.UpdateAsync(id, companyRequest);
            return Ok(response);
        }
    }
}