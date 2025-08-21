using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JobCost.Concerns.Models;

namespace JobCost.Concerns.DTOs
{
    public class UserWithRolesAndPermissionsDto
    {
        public User User { get; set; }
        public List<Role> Roles { get; set; }
        public List<Permission> Permissions { get; set; }
    }
}
