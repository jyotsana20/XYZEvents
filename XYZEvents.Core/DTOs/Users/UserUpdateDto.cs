using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XYZEvents.Core.DTOs.Users
{
    public class UserUpdateDto
    {
        public string FullName { get; set; }
        public string? Status { get; set; }
    }

    public class SuperAdminUpdateUserDto
    {
        public string FullName { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
    }
}
