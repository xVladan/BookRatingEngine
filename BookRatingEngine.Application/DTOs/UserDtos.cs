using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRatingEngine.Application.DTOs
{
    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string DisplayName { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateUserDto
    {
        public string? Email { get; set; }
        public string? DisplayName { get; set; }
    }

    public class AdminUpdateUserDto
    {
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public List<string>? Roles { get; set; }
    }
}
