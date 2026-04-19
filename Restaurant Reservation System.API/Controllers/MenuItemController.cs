using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Restaurant_Reservation_System.Service.DTOs.MenuItem;
using Restaurant_Reservation_System.Service.Interfaces;
using System;
using System.Threading.Tasks;

namespace Restaurant_Reservation_System.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        private readonly IMenuItemService _menuItemService;
        private readonly IImageService _imageService;
        private readonly IMenuService _menuService;
        private readonly IWebHostEnvironment _environment;

        public MenuItemController(IMenuService menuService, IMenuItemService menuItemService, IImageService imageService,IWebHostEnvironment environment)
        {
            _environment = environment;
            _menuItemService = menuItemService;
            _imageService = imageService;
            _menuService = menuService;
        }


        [HttpPost("{id}/items")]
        public async Task<IActionResult> AddDishToMenuAsync(int id, [FromForm] CreateMenuItemDto dto)
        {
            var existingMenu = await _menuService.GetByIdAsync(id);

            if (existingMenu == null)
                return NotFound();

            string? imagePath = null;

            if (dto.Image != null)
            {
                imagePath = await _imageService.SaveImageAsync(dto.Image, "menuitems", _environment.WebRootPath);
            }

            var result = await _menuItemService.AddDishToMenuAsync(id, dto, imagePath);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            var existingItem = await _menuItemService.GetMenuItemByIdAsync(id);

            if (existingItem == null)
                return NotFound();

            await _imageService.DeleteImage(existingItem.ImageUrl, _environment.WebRootPath);

            bool deleted = await _menuItemService.DeleteMenuItemAsync(id);

            if (!deleted)
                return BadRequest();

            return Ok("Menu item deleted successfully");
        }
    }
}
