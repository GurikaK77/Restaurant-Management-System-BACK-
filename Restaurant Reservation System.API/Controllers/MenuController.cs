using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Restaurant_Reservation_System.Service.DTOs;
using Restaurant_Reservation_System.Service.DTOs.Menu;
using Restaurant_Reservation_System.Service.DTOs.MenuItem;
using Restaurant_Reservation_System.Service.Interfaces;
using System;
using System.Threading.Tasks;

namespace Restaurant_Reservation_System.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Customer")]
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _menuService;
        private readonly IMenuItemService _menuItemService;
        private readonly IImageService _imageService;
        private readonly IWebHostEnvironment _environment;

        public MenuController(
            IWebHostEnvironment environment,
            IImageService imageService,
            IMenuService menuService,
            IMenuItemService menuItemService)
        {
            _menuService = menuService;
            _menuItemService = menuItemService;
            _environment = environment;
            _imageService = imageService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("CreateMenu")]
        public async Task<ActionResult<MenuDTO>> CreateMenu([FromBody] CreateMenuDTO model)
        {
            var menu = await _menuService.CreateAsync(model);
            return Ok(menu);
        }

        [HttpPost("CreateMenuWithImage")]
        public async Task<IActionResult> AddMenuWithImage([FromForm] CreateMenuDTO dto)
        {
            try
            {
                string? imagePath = await _imageService.SaveImageAsync(dto.Image, "menus", _environment.WebRootPath);
                dto.Image = null;
                var result = await _menuService.CreateMenuWithImageAsync(dto, imagePath);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("deleteMenuWithImage{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var menu = await _menuService.GetByIdAsync(id);
            if (menu == null) return NotFound();

            await _imageService.DeleteImage(menu.ImageUrl, _environment.WebRootPath);
            await _menuService.DeleteAsync(id);

            return Ok("Deleted successfully");
        }

        [HttpPut("UpdateMenu/{id:int}")]
        public async Task<ActionResult<bool>> UpdateMenu(int id, UpdateMenuDTO model)
        {
            var menu = await _menuService.UpdateAsync(id, model);
            return Ok(menu);
        }

        [HttpDelete("DeleteMenu/{id:int}")]
        public async Task<ActionResult<bool>> RemoveMenu(int id)
        {
            var res = await _menuService.DeleteAsync(id);
            return Ok(res);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var menus = await _menuService.GetAllAsync();
            return Ok(menus);
        }

        [HttpGet("GetDishById/{id}")]
        public async Task<IActionResult> GetDishById(int id)
        {
            var dish = await _menuItemService.GetMenuItemByIdAsync(id);
            if (dish == null) return NotFound("Dish not found.");

            return Ok(dish);
        }

        

        [Authorize(Roles = "Admin")]
        [HttpPost("AddDish/{id}")]
        public async Task<ActionResult<AuthResponseDTO>> AddDishToMenu(int id, [FromForm] CreateMenuItemDto dto)
        {
            try
            {
                string? imagePath = null;
                if (dto.Image != null)
                    imagePath = await _imageService.SaveImageAsync(dto.Image, "menuitems", _environment.WebRootPath);

                await _menuItemService.AddDishToMenuAsync(id, dto, imagePath);

                return new AuthResponseDTO { Status = true, Message = "Dish Added Successfully" };
            }
            catch (Exception ex)
            {
                return new AuthResponseDTO { Status = false, Message = ex.Message };
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("RemoveDish/{dishId}")]
        public async Task<ActionResult<AuthResponseDTO>> RemoveDishFromMenu(int dishId)
        {
            var deleted = await _menuItemService.DeleteMenuItemAsync(dishId);
            if (!deleted) return new AuthResponseDTO { Status = false, Message = "Dish Not Found" };

            return new AuthResponseDTO { Status = true, Message = "Dish Removed Successfully" };
        }
    }
}