using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant_Reservation_System.Service.DTOs.Role;
using Restaurant_Reservation_System.Service.Interfaces;

namespace Restaurant_Reservation_System.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // მხოლოდ ადმინს აქვს წვდომა
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet("GetAllRoles")]
        public async Task<ActionResult<IEnumerable<RoleDTO>>> GetAll()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("GetRolesById/{id:int}")]
        public async Task<ActionResult<RoleDTO>> GetById(int id)
        {
            var role = await _roleService.GetRolesByIdAsync(id);
            if (role == null)
                return NotFound("Role not found");
            return Ok(role);
        }


        [HttpPost("CreateRoles")]
        //😎👍 აქაც დავსვი დუბლიკატის შემოწმება, რომ არ შექმნას იგივე სახელის როლი
        public async Task<ActionResult<RoleDTO>> Create(CreateRoleDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var role = await _roleService.CreateRolesAsync(model);
                return Ok(role);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("UpdateRoles/{id:int}")]
        public async Task<ActionResult> Update(int id, UpdateRoleDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _roleService.UpdateRolesAsync(id, model);
            if (!result)
                return NotFound("Role not found");
            return Ok("Role updated successfully");
        }

        [HttpDelete("DeleteRoles/{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _roleService.DeleteRolesAsync(id);
            if (!result)
                return NotFound("Role not found");
            return Ok("Role deleted successfully");
        }
    }
}
