using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Users;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class UsersApiService
    {
        private readonly ApiClient _client;

        public UsersApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<PagedResult<UserDto>> GetUsersAsync(int page, int pageSize, string search, bool includeArchived = false)
        {
            string url = string.Format(
                "api/users?page={0}&pageSize={1}&search={2}&includeArchived={3}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty),
                includeArchived ? "true" : "false");
            var response = await _client.GetAsync<PagedResult<UserDto>>(url);
            return response.Data ?? new PagedResult<UserDto>();
        }

        public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
        {
            var response = await _client.PostAsync<UserDto>("api/users", request);
            return response.Data;
        }

        public async Task<UserDto> UpdateUserAsync(int id, UpdateUserRequest request)
        {
            var response = await _client.PutAsync<UserDto>("api/users/" + id, request);
            return response.Data;
        }

        public Task DeactivateUserAsync(int id)
        {
            return _client.PostAsync<object>("api/users/" + id + "/deactivate", new { });
        }

        public Task ActivateUserAsync(int id)
        {
            return _client.PostAsync<object>("api/users/" + id + "/activate", new { });
        }

        public Task ArchiveUserAsync(int id)
        {
            return _client.DeleteAsync<object>("api/users/" + id);
        }

        public Task RestoreUserAsync(int id)
        {
            return _client.PostAsync<object>("api/users/" + id + "/restore", new { });
        }

        public Task ResetPasswordAsync(int id, string newPassword)
        {
            return _client.PostAsync<object>(
                "api/users/" + id + "/reset-password",
                new ResetPasswordRequest { NewPassword = newPassword });
        }

        public async Task<List<RoleDto>> GetRolesAsync()
        {
            var response = await _client.GetAsync<List<RoleDto>>("api/roles");
            return response.Data ?? new List<RoleDto>();
        }

        public async Task<List<PermissionDto>> GetPermissionsAsync()
        {
            var response = await _client.GetAsync<List<PermissionDto>>("api/roles/permissions");
            return response.Data ?? new List<PermissionDto>();
        }

        public async Task<RoleDto> UpdateRolePermissionsAsync(int roleId, List<string> permissionCodes)
        {
            var response = await _client.PutAsync<RoleDto>(
                "api/roles/" + roleId + "/permissions",
                new UpdateRolePermissionsRequest { PermissionCodes = permissionCodes });
            return response.Data;
        }
    }
}
