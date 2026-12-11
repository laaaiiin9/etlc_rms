using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Auth
{
    public class SetupStatusResponse
    {
        public bool RequiresSetup { get; set; }
        public string StoreName { get; set; }
    }

    public class SetupManagerRequest
    {
        public string StoreName { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class CurrentUserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public bool MustChangePassword { get; set; }
        public List<string> Permissions { get; set; }

        public CurrentUserDto()
        {
            Permissions = new List<string>();
        }
    }

    public class LoginResponse
    {
        public string AccessToken { get; set; }
        public DateTime AccessTokenExpiresAtUtc { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiresAtUtc { get; set; }
        public CurrentUserDto User { get; set; }
    }

    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; }
    }

    public class LogoutRequest
    {
        public string RefreshToken { get; set; }
    }

    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
