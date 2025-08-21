using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using JobCost.Concerns.Common;
using JobCost.Concerns.Constants;
using JobCost.Concerns.DTOs;
using JobCost.Concerns.Models;
using JobCost.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace JobCost.Providers
{
    public class UserProvider : IUserProvider
    {
        private readonly IConfiguration _configuration;
        private IDataAccessProvider _dataAccessProvider;

        public UserProvider(IConfiguration configuration, IDataAccessProvider dataAccessProvider)
        {
            _configuration = configuration;
            _dataAccessProvider = dataAccessProvider;
            _roles.AddRange(new[]
            {
            new Role { Id = 1, Name = "Admin" },
            new Role { Id = 2, Name = "Reader" },
        });

            _permissions.AddRange(new[]
            {
            new Permission { Id = 1, Name = "Add Job" },
            new Permission { Id = 2, Name = "View Job" },
        });

            _users.AddRange(new[]
            {
            new User { Id = 1, Username = "madhu", Email = "madhu@gmail.com" },
            new User { Id = 2, Username = "priya", Email = "priya@gmail.com" }
        });

            _userRoles.AddRange(new[]
            {
            new UserRoles { UserId = 1, RoleId = 1 },
            new UserRoles { UserId = 2, RoleId = 2 }
        });

            _rolePermissions.AddRange(new[]
            {
            new RolePermission {Id=1, RoleId = 1, PermissionId = 1 },
            new RolePermission {Id=2, RoleId = 1, PermissionId = 2 },
            new RolePermission {Id=3, RoleId = 2, PermissionId = 2 },
        });
        }

        private readonly List<User> _users = new();
        private readonly List<Role> _roles = new();
        private readonly List<Permission> _permissions = new();
        private readonly List<UserRoles> _userRoles = new();
        private readonly List<RolePermission> _rolePermissions = new();

        public string GetAuthenticationToken(LoginDto loginDTO)
        {
            try
            {
                //User user = _dataAccessProvider.GetItem<User>(
                //    Constants.StoredProcedures.GetUser,
                //    new { Email = loginDTO.Email },
                //    true
                //);

                var user = _users.FirstOrDefault(u => u.Email == loginDTO.Email);
                Role role = _roles.FirstOrDefault(r => _userRoles.Any(ur => ur.UserId == user.Id && ur.RoleId == r.Id));

                bool isValidUser = true;

                Claim[] claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, _configuration[Constants.Jwt.Subject]),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(Constants.Login.Email, user.Email),
                    new Claim(Constants.Login.Role, role.Name),
                };

                SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration[Constants.Jwt.Key]));
                SigningCredentials signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                JwtSecurityToken token = new JwtSecurityToken(
                    issuer: _configuration[Constants.Jwt.Issuer],
                    audience: _configuration[Constants.Jwt.Audience],
                    claims: claims,
                    expires: DateTime.UtcNow.AddDays(1),
                    signingCredentials: signingCredentials
                );

                string tokenValue = new JwtSecurityTokenHandler().WriteToken(token);
                return tokenValue;
            }
            catch (InvalidOperationException)
            {
                throw new Exception(Constants.Login.UserNotFound);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<ApiResponse<List<UserWithRolesAndPermissionsDto>>> GetAllUsers()
        {
            var result = _users.Select(user => new UserWithRolesAndPermissionsDto
            {
                User = user,
                Roles = _roles.Where(r => _userRoles.Any(ur => ur.UserId == user.Id && ur.RoleId == r.Id)).ToList(),
                Permissions = _permissions.Where(p => _rolePermissions.Any(rp => _userRoles.Any(ur => ur.UserId == user.Id && ur.RoleId == rp.RoleId) && p.Id == rp.PermissionId)).ToList()
            }).ToList();
            return new ApiResponse<List<UserWithRolesAndPermissionsDto>>
            {
                Success = true,
                Data = result
            };
        }

        public async Task<ApiResponse<UserWithRolesAndPermissionsDto>> GetUserById(int id)
        {
            var user = _users.Where(user => user.Id == id).Select(u => new UserWithRolesAndPermissionsDto
            {
                User = u,
                Roles = _roles.Where(r => _userRoles.Any(ur => ur.UserId == id && ur.RoleId == r.Id)).ToList(),
                Permissions = _permissions.Where(p => _rolePermissions.Any(rp => _userRoles.Any(ur => ur.UserId == id && ur.RoleId == rp.RoleId) && p.Id == rp.PermissionId)).ToList()
            }).FirstOrDefault();
            return new ApiResponse<UserWithRolesAndPermissionsDto> { Success = user != null, Data = user, ErrorMessage = user == null ? "User not found" : null };
        }

        public async Task<ApiResponse<bool>> CreateUser(User user, List<int> roleIds)
        {
            user.Id = _users.Count + 1;
            _users.Add(user);
            foreach (var roleId in roleIds)
            {
                _userRoles.Add(new UserRoles { Id = _userRoles.Count + 1, UserId = user.Id, RoleId = roleId });
            }
            return new ApiResponse<bool> { Success = true, Data = true };
        }

        public async Task<ApiResponse<bool>> UpdateUser(UserWithRolesAndPermissionsDto dto)
        {
            var existingUser = _users.FirstOrDefault(u => u.Id == dto.User.Id);
            if (existingUser == null)
                return new ApiResponse<bool> { Success = false, ErrorMessage = "User not found" };

            existingUser.Username = dto.User.Username;
            existingUser.PasswordHash = dto.User.PasswordHash;

            _userRoles.RemoveAll(ur => ur.UserId == dto.User.Id);
            foreach (var roleId in dto.Roles.Select(r=>r.Id).ToList())
            {
                _userRoles.Add(new UserRoles { Id = _userRoles.Count + 1, UserId = dto.User.Id, RoleId = roleId });
            }
            return new ApiResponse<bool> { Success = true, Data = true };
        }

        public async Task<ApiResponse<bool>> DeleteUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return new ApiResponse<bool> { Success = false, ErrorMessage = "User not found" };

            _users.Remove(user);
            _userRoles.RemoveAll(ur => ur.UserId == id);
            return new ApiResponse<bool> { Success = true, Data = true };
        }

        public async Task<ApiResponse<List<Role>>> GetAllRoles()
        {
            return new ApiResponse<List<Role>> { Success = true, Data = _roles };
        }

        public async Task<ApiResponse<bool>> CreateRole(AddRoleDto role)
        {
            Role r = new Role
            {
                Id = _roles.Count + 1,
                Name = role.Name,
                Description = role.Description
            };
            _roles.Add(r);
            return new ApiResponse<bool> { Success = true, Data = true };
        }

        public async Task<ApiResponse<List<Permission>>> GetAllPermissions()
        {
            return new ApiResponse<List<Permission>> { Success = true, Data = _permissions };
        }

        public async Task<ApiResponse<bool>> AssignPermissionToRole(int roleId, int permissionId)
        {
            _rolePermissions.Add(new RolePermission { Id = _rolePermissions.Count + 1, RoleId = roleId, PermissionId = permissionId });
            return new ApiResponse<bool> { Success = true, Data = true };
        }
    }
}
