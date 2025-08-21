using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JobCost.Concerns.Common;
using JobCost.Concerns.DTOs;
using JobCost.Concerns.Models;

namespace JobCost.Contracts
{
    public interface IUserProvider
    {
        Task<ApiResponse<List<UserWithRolesAndPermissionsDto>>> GetAllUsers();
        Task<ApiResponse<UserWithRolesAndPermissionsDto>> GetUserById(int id);
        Task<ApiResponse<bool>> CreateUser(User user, List<int> roleIds);
        Task<ApiResponse<bool>> UpdateUser(UserWithRolesAndPermissionsDto dto);
        Task<ApiResponse<bool>> DeleteUser(int id);

        Task<ApiResponse<List<Role>>> GetAllRoles();
        Task<ApiResponse<bool>> CreateRole(AddRoleDto role);

        Task<ApiResponse<List<Permission>>> GetAllPermissions();
        Task<ApiResponse<bool>> AssignPermissionToRole(int roleId, int permissionId);

        string GetAuthenticationToken(LoginDto loginDTO);

    }
}
