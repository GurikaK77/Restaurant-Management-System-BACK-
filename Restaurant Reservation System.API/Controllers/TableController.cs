using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant_Reservation_System.Service.DTOs.Table;
using Restaurant_Reservation_System.Service.Interfaces;

namespace Restaurant_Reservation_System.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : ControllerBase
    {
        private readonly ITableService _tableService;

        public TableController(ITableService tableService)
        {
            _tableService = tableService;
        }

        [HttpGet("GetAllByRestaurant/{restaurantId}")]
        public async Task<IActionResult> GetAllByRestaurant(int restaurantId)
        {
            var tables = await _tableService.GetAllByRestaurantIdAsync(restaurantId);
            return Ok(tables);
        }

        
        [HttpGet("GetAvailable/{restaurantId}")]
        public async Task<IActionResult> GetAvailable(int restaurantId)
        {
            var tables = await _tableService.GetAvailableByRestaurantIdAsync(restaurantId);
            return Ok(tables);
        }

        
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var table = await _tableService.GetByIdAsync(id);

            if (table == null)
                return NotFound("Table not found.");

            return Ok(table);
        }

        [HttpPut("UpdateTableAvailability/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateAvailability([FromBody] UpdateTableAvailabilityDto dto)
        {
            try
            {
                await _tableService.UpdateAsync(dto);
                return Ok("Table availability updated successfully.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }


        [HttpPost("CreateTable")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateTableDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Request body cannot be empty." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _tableService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    new
                    {
                        message = "Table created successfully.",
                        data = result
                    }
                );
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred.",
                    detail = ex.Message
                });
            }
        }
    }
}