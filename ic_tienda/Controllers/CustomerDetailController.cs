using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerDetailController : ControllerBase
    {
        private readonly ICustomerDetailService _customerDetailService;

        public CustomerDetailController(ICustomerDetailService customerDetailService)
        {
            _customerDetailService = customerDetailService;
        }

        [HttpPost("{id}")]
        [IsLogin]
        public async Task<IActionResult> Add(int id, [FromBody] CustomerDetailRequest customerDetailRequest)
        {
            id = customerDetailRequest.CustomerId;
            var response = await _customerDetailService.AddAsync(customerDetailRequest);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpGet("{id}")]
        [IsLogin]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _customerDetailService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPut("{id}")]
        [IsLogin]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerDetailRequest customerDetailRequest)
        {
            var response = await _customerDetailService.UpdateAsync(id, customerDetailRequest);
            return Ok(response);
        }
    }
}