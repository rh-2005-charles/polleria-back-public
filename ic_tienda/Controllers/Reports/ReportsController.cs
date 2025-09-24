using ic_tienda.Attributes;
using ic_tienda_business.Helpers;
using ic_tienda_business.IServices.Reports;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers.Reports
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly ISalesReportService _salesReportService;
        private readonly ITopSoldProductsService _topSoldProductsService;
        private readonly ITopCustomersService _topCustomersService;
        private readonly ITopOptionsService _optionsService;
        public ReportsController(ISalesReportService salesReportService, ITopSoldProductsService topSoldProductsService,
        ITopCustomersService topCustomersService, ITopOptionsService optionsService
        )
        {
            _salesReportService = salesReportService;
            _topSoldProductsService = topSoldProductsService;
            _topCustomersService = topCustomersService;
            _optionsService = optionsService;
        }

        [HttpGet("sales")]
        [IsLogin]
        [HasRoles("admin", "panelAdministrador")]
        public async Task<IActionResult> GetSalesReport([FromQuery] SalesReportQueryObject query)
        {
            try
            {
                var report = await _salesReportService.GetSalesReport(query);
                return Ok(report);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }


        // Correct
        [HttpGet("top-products")]
        [IsLogin]
        [HasRoles("admin", "panelAdministrador")]
        public async Task<IActionResult> GetTopSoldProducts([FromQuery] ReportQueryObject query)
        {
            try
            {
                var report = await _topSoldProductsService.GetTopSoldProducts(query);
                return Ok(report);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }


        [HttpGet("top-customers")]
        [IsLogin]
        [HasRoles("admin", "panelAdministrador")]
        public async Task<IActionResult> GetTopCustomers([FromQuery] int top, [FromQuery] string filterBy)
        {
            if (filterBy.ToLower() != "orders" && filterBy.ToLower() != "spent")
            {
                return BadRequest("El parámetro filterBy debe ser 'orders' o 'spent'");
            }

            var customers = await _topCustomersService.GetTopCustomers(top, filterBy);
            return Ok(customers);
        }


        [HttpGet("order-sumary")]
        [IsLogin]
        [HasRoles("admin", "panelAdministrador")]
        public async Task<IActionResult> GetOrderSumary()
        {
            try
            {
                var result = await _topCustomersService.GetOrderSummary();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpGet("top-options")]
        [IsLogin]
        [HasRoles("admin", "panelAdministrador")]
        public async Task<IActionResult> GetTopOptions([FromQuery] ReportQueryObject query)
        {
            try
            {
                var result = await _optionsService.GetTopOptionsAsync(query);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpGet("order-report-excel")]
        [IsLogin]
        [HasRoles("admin", "panelAdministrador")]
        public async Task<IActionResult> GetOrderReportExcel([FromQuery] SalesExcelReportQueryObject query)
        {
            try
            {
                var result = await _topSoldProductsService.GetSalesReportAsync(query);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}