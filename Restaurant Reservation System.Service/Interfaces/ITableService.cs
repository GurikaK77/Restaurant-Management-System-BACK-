using Restaurant_Reservation_System.Data.Entities;
using Restaurant_Reservation_System.Service.DTOs.Table;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant_Reservation_System.Service.Interfaces
{
    public interface ITableService
    {
        Task<IEnumerable<TableDto>> GetAllByRestaurantIdAsync(int restaurantId);
        Task<TableDto?> GetByIdAsync(int id);
        Task<IEnumerable<TableDto>> GetAvailableByRestaurantIdAsync(int restaurantId);
        Task<TableDto> CreateAsync(CreateTableDto tableDto);
        Task UpdateAsync(UpdateTableAvailabilityDto tableDto);
    }
}

