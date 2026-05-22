using Microsoft.AspNetCore.Mvc;
using SalesAPI.Models;
using SalesAPI.Services;

namespace SalesAPI.Controllers
{
    [Controller]
    [Route("api/[controller]")]
    public class SalesController : Controller
    {
        private readonly MongoDBService _mongoDBService;

        public SalesController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        [HttpGet("assortment")]
        public async Task<IActionResult> GetAssortment()
        {
            var assortment = await _mongoDBService.GetAssortmentAsync();
            return Ok(assortment);
        }


        [HttpPost("assortment")]
        public async Task<IActionResult> CreateAssortment([FromBody] Assortment assortment)
        {
            await _mongoDBService.CreateAssortmentAsync(assortment);
            return CreatedAtAction(nameof(GetAssortment), new { id = assortment.Id }, assortment);
        }

        [HttpGet("sales")]
        public async Task<IActionResult> GetAllSales()
        {
            var sales = await _mongoDBService.GetAllSalesAsync();
            return Ok(sales);
        }

  
        [HttpPost("sales")]
        public async Task<IActionResult> CreateSale([FromBody] SaleRecord sale)
        {
            await _mongoDBService.CreateSaleAsync(sale);
            return CreatedAtAction(nameof(GetAllSales), new { id = sale.Id }, sale);
        }

        [HttpGet("dates")]
        public async Task<IActionResult> GetAvailableDates()
        {
            var dates = await _mongoDBService.GetUniqueSaleDatesAsync();
            return Ok(dates);
        }

        [HttpGet("report/{date}")]
        public async Task<IActionResult> GetSalesReportByDate(string date)
        {
            if (!DateTime.TryParse(date, out DateTime parsedDate))
            {
                return BadRequest(new { error = "Неверный формат даты. Используйте формат: yyyy-MM-dd" });
            }

            var report = await _mongoDBService.GetSalesReportByDateAsync(parsedDate);

            if (report.Sales.Count == 0)
            {
                return NotFound(new { error = $"Продаж на дату {parsedDate:yyyy-MM-dd} не найдено" });
            }

            return Ok(report);
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetSalesReportByQuery([FromQuery] string date)
        {
            if (string.IsNullOrEmpty(date))
            {
                return BadRequest(new { error = "Параметр date обязателен" });
            }

            return await GetSalesReportByDate(date);
        }

    }
}