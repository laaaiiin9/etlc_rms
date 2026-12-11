using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Users;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Users;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Users;

[ApiController]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [HasPermission(Permissions.Users.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<UserDto>>>> GetUsers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] bool includeArchived = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _userService.GetUsersAsync(new PagedRequest
        {
            Page = page,
            PageSize = pageSize,
            Search = search
        }, includeArchived, cancellationToken);

        return Ok(ApiResponse<PagedResult<UserDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    [HasPermission(Permissions.Users.View)]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _userService.GetUserByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<UserDto>.Ok(result));
    }

    [HttpPost]
    [HasPermission(Permissions.Users.Manage)]
    public async Task<ActionResult<ApiResponse<UserDto>>> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _userService.CreateUserAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<UserDto>.Ok(result, "Employee created."));
    }

    [HttpPut("{id:int}")]
    [HasPermission(Permissions.Users.Manage)]
    public async Task<ActionResult<ApiResponse<UserDto>>> Update(
        int id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _userService.UpdateUserAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<UserDto>.Ok(result, "Employee updated."));
    }

    [HttpPost("{id:int}/deactivate")]
    [HasPermission(Permissions.Users.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Deactivate(int id, CancellationToken cancellationToken)
    {
        await _userService.DeactivateUserAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Employee deactivated."));
    }

    [HttpPost("{id:int}/activate")]
    [HasPermission(Permissions.Users.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Activate(int id, CancellationToken cancellationToken)
    {
        await _userService.ActivateUserAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Employee activated."));
    }

    [HttpDelete("{id:int}")]
    [HasPermission(Permissions.Users.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Archive(int id, CancellationToken cancellationToken)
    {
        await _userService.ArchiveUserAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Employee archived."));
    }

    [HttpPost("{id:int}/restore")]
    [HasPermission(Permissions.Users.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Restore(int id, CancellationToken cancellationToken)
    {
        await _userService.RestoreUserAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Employee restored."));
    }

    [HttpPost("{id:int}/reset-password")]
    [HasPermission(Permissions.Users.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> ResetPassword(
        int id,
        [FromBody] ResetPasswordRequest request,
        CancellationToken cancellationToken)
    {
        await _userService.ResetPasswordAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Password reset successfully."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
