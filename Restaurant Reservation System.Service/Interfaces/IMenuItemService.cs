using Restaurant_Reservation_System.Service.DTOs.MenuItem;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant_Reservation_System.Service.Interfaces
{
    public interface IMenuItemService
    {
        Task<MenuItemDto> AddDishToMenuAsync(int id, CreateMenuItemDto dto, string? imagePath);
        Task<MenuItemDto?> GetMenuItemByIdAsync(int id);
        Task<bool> DeleteMenuItemAsync(int id);
    }
}
