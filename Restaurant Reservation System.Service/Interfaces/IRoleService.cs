using Restaurant_Reservation_System.Service.DTOs.Role;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant_Reservation_System.Service.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDTO>> GetAllRolesAsync();
        Task<RoleDTO?> GetRolesByIdAsync(int id);
        Task<RoleDTO> CreateRolesAsync(CreateRoleDTO roleDto); 
        Task<bool> UpdateRolesAsync(int id, UpdateRoleDTO roleDto);
        Task<bool> DeleteRolesAsync(int id);
    }
}
