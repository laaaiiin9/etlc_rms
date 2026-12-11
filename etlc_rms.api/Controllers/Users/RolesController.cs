using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Users;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Users;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Users;

[ApiController]
[Route("api/roles")]
public sealed class RolesController : ControllerBase
{
    private readonly IUserService _userService;

    public RolesController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [HasPermission(Permissions.Roles.View)]
    public async Task<ActionResult<ApiResponse<List<RoleDto>>>> GetRoles(CancellationToken cancellationToken)
    {
        var result = await _userService.GetRolesAsync(cancellationToken);
        return Ok(ApiResponse<List<RoleDto>>.Ok(result));
    }

    [HttpGet("permissions")]
    [HasPermission(Permissions.Roles.View)]
    public async Task<ActionResult<ApiResponse<List<PermissionDto>>>> GetPermissions(CancellationToken cancellationToken)
    {
        var result = await _userService.GetAllPermissionsAsync(cancellationToken);
        return Ok(ApiResponse<List<PermissionDto>>.Ok(result));
    }

    [HttpPut("{id:int}/permissions")]
    [HasPermission(Permissions.Roles.Manage)]
    public async Task<ActionResult<ApiResponse<RoleDto>>> UpdateRolePermissions(
        int id,
        [FromBody] UpdateRolePermissionsRequest request,
        CancellationToken cancellationToken)
    {
        var actorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var actorName = User.Identity?.Name ?? string.Empty;
        var result = await _userService.UpdateRolePermissionsAsync(id, request, actorId, actorName, cancellationToken);
        return Ok(ApiResponse<RoleDto>.Ok(result, "Role permissions updated."));
    }
}
