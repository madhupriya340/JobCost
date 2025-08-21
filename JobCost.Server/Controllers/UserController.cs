using JobCost.Concerns.Common;
using JobCost.Concerns.DTOs;
using JobCost.Concerns.Models;
using JobCost.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobCost.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserProvider _userProvider;

        public UserController(IUserProvider userProvider)
        {
            _userProvider = userProvider;
        }

        [HttpPost("login")]
        public ApiResponse<string> Login(LoginDto loginDTO)
        {
            ApiResponse<string> apiResponse = new ApiResponse<string>();
            try
            {
                apiResponse.Data = _userProvider.GetAuthenticationToken(loginDTO);
                apiResponse.Success = true;
                return apiResponse;
            }
            catch (Exception ex)
            {
                apiResponse.ErrorMessage = ex.Message;
            }
            return apiResponse;
        }

        [HttpGet("users")]
        public async Task<ApiResponse<List<UserWithRolesAndPermissionsDto>>> GetAllUsers()
        {
            return await _userProvider.GetAllUsers();
        }

        [HttpGet("users/{id}")]
        public async Task<ApiResponse<UserWithRolesAndPermissionsDto>> GetUserById(int id)
        {
            return await _userProvider.GetUserById(id);
        }

        //[HttpPost("users")]
        //public async Task<ApiResponse<bool>> CreateUser([FromBody] UserWithRolesAndPermissionsDto dto)
        //{
        //    return await _userProvider.CreateUserAsync(dto.User, dto.RoleIds);
        //}

        [HttpPut("users")]
        public async Task<ApiResponse<bool>> UpdateUser([FromBody] UserWithRolesAndPermissionsDto dto)
        {
            return await _userProvider.UpdateUser(dto);
        }

        [HttpDelete("users/{id}")]
        public async Task<ApiResponse<bool>> DeleteUser(int id)
        {
           return  await _userProvider.DeleteUser(id);
        }

        [HttpGet("roles")]
        public async Task<ApiResponse<List<Role>>> GetAllRoles()
        {
            return await _userProvider.GetAllRoles();
        }

        [HttpPost("roles")]
        public async Task<ApiResponse<bool>> CreateRole([FromBody] AddRoleDto role)
        {
            return await _userProvider.CreateRole(role);
        }

        [HttpGet("permissions")]
        public async Task<ApiResponse<List<Permission>>> GetAllPermissions()
        {
            return await _userProvider.GetAllPermissions();
        }

        [HttpPost("role-permission")]
        public async Task<ApiResponse<bool>> AssignPermissionToRole([FromQuery] int roleId, [FromQuery] int permissionId)
        {
           return  await _userProvider.AssignPermissionToRole(roleId, permissionId);
        }
    }
}

