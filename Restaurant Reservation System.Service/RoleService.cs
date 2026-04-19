using AutoMapper;
using Restaurant_Reservation_System.Data.Entities;
using Restaurant_Reservation_System.Service.DTOs.Role;
using Restaurant_Reservation_System.Service.Interfaces;
using RestaurantProject.DAL.Repositories;

namespace Restaurant_Reservation_System.Service
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public RoleService(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoleDTO>> GetAllRolesAsync()
        {
            var roles = await _roleRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<RoleDTO>>(roles);
        }

        public async Task<RoleDTO?> GetRolesByIdAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return null;
            return _mapper.Map<RoleDTO>(role);
        }
        public async Task<bool> DeleteRolesAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return false;
            await _roleRepository.DeleteAsync(id);
            return true;
        }

        public async Task<RoleDTO> CreateRolesAsync(CreateRoleDTO roleDto)
        {
            // 😎👍 დუბლიკატის შემოწმება
            var existing = await _roleRepository.GetAllAsync();
            if (existing.Any(r => r.Name.Equals(roleDto.Name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"'{roleDto.Name}' სახელის როლი უკვე არსებობს");

            Role role = _mapper.Map<Role>(roleDto);
            await _roleRepository.AddAsync(role);
            return _mapper.Map<RoleDTO>(role);
        }

        public async Task<bool> UpdateRolesAsync(int id, UpdateRoleDTO roleDto)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return false;
            _mapper.Map(roleDto, role);
            await _roleRepository.UpdateAsync(role);
            return true;
        }
    }
}
