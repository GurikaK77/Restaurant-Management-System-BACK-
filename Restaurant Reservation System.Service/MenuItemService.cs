using AutoMapper;
using Restaurant_Reservation_System.Dal.Repositories;
using Restaurant_Reservation_System.Data.Entities;
using Restaurant_Reservation_System.Service.DTOs.MenuItem;
using Restaurant_Reservation_System.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant_Reservation_System.Service
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IMenuRepository _menuRepository;
        private readonly IMapper _mapper;

        public MenuItemService(IMenuRepository menuRepository, IMenuItemRepository menuItemRepository, IMapper mapper)
        {
            _menuItemRepository = menuItemRepository;
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        public async Task<MenuItemDto?> GetMenuItemByIdAsync(int id)
        {
            var entity = await _menuItemRepository.GetByIdAsync(id);
            if (entity == null) return null;

            return _mapper.Map<MenuItemDto>(entity);
        }


        public async Task<bool> DeleteMenuItemAsync(int id)
        {
            var entity = await _menuItemRepository.GetByIdAsync(id);
            if (entity == null) return false;

            await _menuItemRepository.DeleteAsync(entity.Id);
            return true;
        }

        public async Task<MenuItemDto> AddDishToMenuAsync(int id, CreateMenuItemDto dto, string? imagePath)
        {
            var menu = await _menuRepository.GetByIdAsync(id);

            if (menu == null)
                throw new Exception("Menu not found");

            var menuItem = _mapper.Map<MenuItem>(dto);
            menuItem.MenuId = id;
            menuItem.ImageUrl = imagePath;

            await _menuItemRepository.AddAsync(menuItem);

            return _mapper.Map<MenuItemDto>(menuItem);
        }

       
    }
}
