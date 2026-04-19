using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_Reservation_System.Dal.Repositories;
using Restaurant_Reservation_System.Data;
using Restaurant_Reservation_System.Data.Entities;
using Restaurant_Reservation_System.Service;
using Restaurant_Reservation_System.Service.DTOs;
using Restaurant_Reservation_System.Service.DTOs.Person;
using Restaurant_Reservation_System.Service.DTOs.Role;
using Restaurant_Reservation_System.Service.DTOs.User;
using Restaurant_Reservation_System.Service.Helpers;
using Restaurant_Reservation_System.Service.Interfaces;
using System.Security.Claims;

namespace Restaurant_Reservation_System.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        public readonly IPersonService _personalService;
        private readonly RestaurantContext _context;
        private readonly IConfiguration _config;

        public UserController(IConfiguration config, IUserService service, IPersonService personService, RestaurantContext context)
        {
            _service = service;
            _personalService = personService;
            _context = context;
            _config = config;
        }

        // ამოიღებს JWT-დან მიმდინარე მომხმარებლის ID-ს
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == "http://schemas.xmlsoap.org/ws/2005/identity/claims/nameidentifier");

            if (userIdClaim == null) return null;
            return int.Parse(userIdClaim.Value);
        }

        // ამოწმებს - არის თუ არა მიმდინარე მომხმარებელი ადმინი
        private bool IsCurrentUserAdmin()
        {
            return User.IsInRole("Admin");
        }

        // -------------------------------------------------------------------
        // საერთო მეთოდები - მუშაობს როგორც User-ისთვის (საკუთარი ID),
        // ასევე Admin-ისთვის (ნებისმიერი ID გადაეცემა პარამეტრად)
        // -------------------------------------------------------------------

        /// <summary>
        /// მიმდინარე User-ის პროფილი (GET /api/User/GetProfile)
        /// Admin-ი იყენებს GetUserById-ს AdminController-იდან
        /// </summary>
        [Authorize]
        [HttpGet("GetProfile")]
        public async Task<ActionResult<UserPersonDTO>> GetProfile()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var profile = await _service.GetByIdAsync(userId.Value);
            return Ok(profile);
        }

        /// <summary>
        /// პროფილის მიღება ID-ით - გამოიყენება Admin-ის მიერ პირდაპირ,
        /// ან User-ის მიერ საკუთარი ID-ით (GET /api/User/GetById/{id})
        /// </summary>
        [Authorize]
        [HttpGet("GetById/{id:int}")]
        public async Task<ActionResult<UserPersonDTO>> GetById(int id)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null) return Unauthorized();

            // მხოლოდ ადმინს შეუძლია სხვის პროფილის ნახვა
            if (currentUserId.Value != id && !IsCurrentUserAdmin())
                return Forbid();

            var user = await _service.GetByIdAsync(id);
            if (user == null) return NotFound("User not found");

            return Ok(user);
        }

        /// <summary>
        /// მიმდინარე User-ის როლები (GET /api/User/GetRolesById)
        /// </summary>
        [Authorize]
        [HttpGet("GetRolesById")]
        public async Task<ActionResult<IEnumerable<RoleDTO>>> GetUserRolesById()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized("Invalid token");

            var roles = await _service.GetRolesById(userId.Value);
            if (roles == null || !roles.Any())
                return NotFound("User has no roles");

            return Ok(roles);
        }

        /// <summary>
        /// ნებისმიერი User-ის როლები ID-ით - გამოიყენება Admin-ის მიერ,
        /// ან User-ის მიერ საკუთარი ID-ით (GET /api/User/GetRoles/{id})
        /// </summary>
        [Authorize]
        [HttpGet("GetRoles/{id:int}")]
        public async Task<ActionResult<IEnumerable<RoleDTO>>> GetRoles(int id)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null) return Unauthorized("Invalid token");

            // მხოლოდ ადმინს შეუძლია სხვის როლების ნახვა
            if (currentUserId.Value != id && !IsCurrentUserAdmin())
                return Forbid();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("User not found");

            var roles = await _service.GetRolesById(id);
            if (roles == null || !roles.Any())
                return NotFound("User has no roles");

            return Ok(roles);
        }

        /// <summary>
        /// პროფილის განახლება - User საკუთარს, Admin ნებისმიერის
        /// (PUT /api/User/UpdateProfile)        -> User-ი იყენებს JWT-დან
        /// (PUT /api/User/UpdateProfile/{id})   -> Admin-ი იყენებს ID-ით
        /// </summary>
        /// 
        //----------------------------------------------------------------------------------------
        //[Authorize]
        //[HttpPut("UpdateProfile/{id:int}")]
        //public async Task<ActionResult<AuthResponseDTO>> UpdateProfile(UpdateUserDTO model)
        //{
        //    var userId = GetCurrentUserId();
        //    if (userId == null)
        //        return Unauthorized(new AuthResponseDTO { Status = false, Message = "Invalid token" });

        //    return await UpdateProfileById(userId.Value, model);
        //}
        //---------------------------------------------------------------------------------------------
        //ეს დაკომენტარებული იყო ორიგინალშიც
        //[Authorize(Roles = "Admin")]
        [HttpPut("UpdateProfile/{id:int}")]
        public async Task<ActionResult<AuthResponseDTO>> UpdateProfileById(int id, UpdateUserDTO model)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return Unauthorized(new AuthResponseDTO { Status = false, Message = "Invalid token" });

            // მხოლოდ ადმინს შეუძლია სხვის პროფილის განახლება
            if (currentUserId.Value != id && !IsCurrentUserAdmin())
                return Forbid();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _service.GetByIdAsync(id);
            if (user == null)
                return NotFound(new AuthResponseDTO { Status = false, Message = "User not found" });

            var result = await _service.UpdateAsync(id, model);
            if (!result)
                return BadRequest(new AuthResponseDTO { Status = false, Message = "Update failed" });

            return Ok(new AuthResponseDTO { Status = true, Message = "Profile updated" });
        }

        /// <summary>
        /// პირადი ინფოს განახლება - მხოლოდ User საკუთარი
        /// (PUT /api/User/UpdatePersonalInfo)
        /// </summary>
        [Authorize]
        [HttpPut("UpdatePersonalInfo/{id:int}")]
        public async Task<ActionResult<AuthResponseDTO>> UpdatePersonalInfo(UpdatePersonDTO model)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new AuthResponseDTO { Status = false, Message = "Invalid token" });

            var user = await _service.GetByIdAsync(userId.Value);
            if (user == null)
                return BadRequest(new AuthResponseDTO { Status = false, Message = "User doesn't exist" });

            bool res = await _personalService.UpdateAsync(user.person.Id, model);
            if (!res)
                return BadRequest(new AuthResponseDTO { Status = false, Message = "Update failed" });

            return Ok(new AuthResponseDTO { Status = true, Message = "Personal info updated" });
        }

        /// <summary>
        /// User-ის წაშლა - User საკუთარს, Admin ნებისმიერს
        /// (DELETE /api/User/DeleteProfile)      -> User-ი JWT-დან
        /// (DELETE /api/User/DeleteProfile/{id}) -> Admin-ი ID-ით
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpDelete("DeleteProfile")]
        public async Task<ActionResult<AuthResponseDTO>> Delete()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new AuthResponseDTO { Status = false, Message = "Invalid token" });

            return await DeleteById(userId.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteProfile/{id:int}")]
        public async Task<ActionResult<AuthResponseDTO>> DeleteById(int id)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return Unauthorized(new AuthResponseDTO { Status = false, Message = "Invalid token" });

            // მხოლოდ ადმინს შეუძლია სხვის წაშლა
            if (currentUserId.Value != id && !IsCurrentUserAdmin())
                return Forbid();

            var user = await _service.GetByIdAsync(id);
            if (user == null)
                return BadRequest(new AuthResponseDTO { Status = false, Message = "User doesn't exist" });

            bool res = await _service.DeleteAsync(id);
            if (!res)
                return BadRequest(new AuthResponseDTO { Status = false, Message = "Delete failed" });

            return Ok(new AuthResponseDTO { Status = true, Message = "Deleted successfully" });
        }

        // -------------------------------------------------------------------
        // Auth მეთოდები
        // -------------------------------------------------------------------

        [HttpPost("Register")]
        public async Task<ActionResult<AuthResponseDTO>> Register(RegisterUserDTO model)
        {
            if (ModelState.IsValid)
            {
                AuthResponseDTO res = await _service.RegisterAsync(model);
                if (res.Status == false) return BadRequest(res);
                return Ok(res);
            }
            return BadRequest(new AuthResponseDTO { Status = false, Message = "Registration Failed" });
        }

        [HttpPost("Login")]
        public async Task<ActionResult<AuthResponseDTO>> Login(LoginUserDTO model)
        {
            if (ModelState.IsValid)
            {
                var result = await _service.LoginAsync(model);
                if (result.Status)
                {
                    var loggedUser = await _service.GetByUsernameAsync(model.Username);
                    List<RoleDTO> userRoles = (await _service.GetRolesById(loggedUser.Id)).ToList();
                    var token = TokenHelper.TokenGeneration(loggedUser.Id, loggedUser.Username, userRoles, _config);

                    HttpContext.Response.Cookies.Append("Token", token);

                    return Ok(new AuthResponseDTO { Status = true, Message = token });
                }

                return Unauthorized(result.Message);
            }

            return BadRequest();
        }

        [Authorize]
        [HttpPost("Logout")]
        public async Task<ActionResult<AuthResponseDTO>> Logout(string token)
        {
            HttpContext.Response.Cookies.Delete("Token");

            return new AuthResponseDTO { Status = true, Message = "Logged out successfully" };
        }
    }
}