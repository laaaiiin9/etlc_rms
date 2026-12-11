using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Pos;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Pos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Pos;

[ApiController]
[Route("api/pos/shifts")]
[Authorize]
public sealed class ShiftsController : ControllerBase
{
    private readonly IPosService _pos;

    public ShiftsController(IPosService pos)
    {
        _pos = pos;
    }

    [HttpGet("current")]
    public async Task<ActionResult<ApiResponse<CashierShiftDto?>>> GetCurrent(CancellationToken cancellationToken)
    {
        var result = await _pos.GetCurrentOpenShiftAsync(GetActorId(), cancellationToken);
        return Ok(ApiResponse<CashierShiftDto?>.Ok(result));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<CashierShiftDto>>>> GetShifts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var canViewAll = User.Claims.Any(c => c.Type == "perm" && c.Value == Permissions.Shifts.ViewAll);
        int? filterCashier = canViewAll ? null : GetActorId();
        var result = await _pos.GetShiftsAsync(new PagedRequest { Page = page, PageSize = pageSize }, filterCashier, cancellationToken);
        return Ok(ApiResponse<PagedResult<CashierShiftDto>>.Ok(result));
    }

    [HttpPost("open")]
    [HasPermission(Permissions.Shifts.ManageOwn)]
    public async Task<ActionResult<ApiResponse<CashierShiftDto>>> OpenShift(
        [FromBody] OpenShiftRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _pos.OpenShiftAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<CashierShiftDto>.Ok(result, "Shift opened."));
    }

    [HttpPost("{id:int}/close")]
    public async Task<ActionResult<ApiResponse<CashierShiftDto>>> CloseShift(
        int id,
        [FromBody] CloseShiftRequest request,
        CancellationToken cancellationToken)
    {
        var canManageAll = User.Claims.Any(c => c.Type == "perm" && c.Value == Permissions.Shifts.ManageAll);
        var result = await _pos.CloseShiftAsync(id, request, GetActorId(), GetActorName(), canManageAll, cancellationToken);
        return Ok(ApiResponse<CashierShiftDto>.Ok(result, "Shift closed."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
