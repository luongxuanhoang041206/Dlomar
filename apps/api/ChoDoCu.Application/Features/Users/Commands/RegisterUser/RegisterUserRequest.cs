using System;
using System.Collections.Generic;
using System.Text;

namespace ChoDoCu.Application.Features.Users.Commands.RegisterUser
{
    public class RegisterUserRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
