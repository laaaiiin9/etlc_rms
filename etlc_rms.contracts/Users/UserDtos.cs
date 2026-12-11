using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Users
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public bool MustChangePassword { get; set; }
        public DateTime? LastLoginUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class CreateUserRequest
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int RoleId { get; set; }
        public string Password { get; set; }
    }

    public class UpdateUserRequest
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int RoleId { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string NewPassword { get; set; }
    }

    public class PermissionDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Module { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsSystemRole { get; set; }
        public List<string> PermissionCodes { get; set; }

        public RoleDto()
        {
            PermissionCodes = new List<string>();
        }
    }

    public class UpdateRolePermissionsRequest
    {
        public List<string> PermissionCodes { get; set; }

        public UpdateRolePermissionsRequest()
        {
            PermissionCodes = new List<string>();
        }
    }
}
