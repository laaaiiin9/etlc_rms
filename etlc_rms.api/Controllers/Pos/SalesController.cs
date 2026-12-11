using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Pos;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Pos;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Pos;

[ApiController]
[Route("api/pos")]
public sealed class SalesController : ControllerBase
{
    private readonly IPosService _pos;

    public SalesController(IPosService pos)
    {
        _pos = pos;
    }

    [HttpGet("sales")]
    [HasPermission(Permissions.Pos.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<SaleDto>>>> GetSales(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] DateTime? fromUtc = null,
        [FromQuery] DateTime? toUtc = null,
        CancellationToken cancellationToken = default)
    {
        var canViewAll = User.Claims.Any(c => c.Type == "perm" && (c.Value == Permissions.Reports.Sales || c.Value == Permissions.Shifts.ViewAll));
        int? onlyCashier = canViewAll ? null : GetActorId();

        var result = await _pos.GetSalesAsync(
            new PagedRequest { Page = page, PageSize = pageSize, Search = search },
            onlyCashier,
            fromUtc,
            toUtc,
            cancellationToken);

        return Ok(ApiResponse<PagedResult<SaleDto>>.Ok(result));
    }

    [HttpGet("sales/{id:int}")]
    [HasPermission(Permissions.Pos.View)]
    public async Task<ActionResult<ApiResponse<SaleDto>>> GetSaleById(int id, CancellationToken cancellationToken)
    {
        var result = await _pos.GetSaleByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<SaleDto>.Ok(result));
    }

    [HttpPost("sales")]
    [HasPermission(Permissions.Pos.Sell)]
    public async Task<ActionResult<ApiResponse<SaleDto>>> Checkout(
        [FromBody] CheckoutRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _pos.CheckoutAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<SaleDto>.Ok(result, "Sale completed."));
    }

    [HttpPost("sales/{id:int}/void")]
    [HasPermission(Permissions.Pos.View)]
    public async Task<ActionResult<ApiResponse<SaleDto>>> VoidSale(
        int id,
        [FromBody] VoidSaleRequest request,
        CancellationToken cancellationToken)
    {
        var callerCanApprove = User.Claims.Any(c => c.Type == "perm" && c.Value == Permissions.Pos.ApproveVoidReturn);
        var result = await _pos.VoidSaleAsync(id, request, GetActorId(), GetActorName(), callerCanApprove, cancellationToken);
        return Ok(ApiResponse<SaleDto>.Ok(result, "Sale voided."));
    }

    [HttpPost("sales/{id:int}/returns")]
    [HasPermission(Permissions.Pos.View)]
    public async Task<ActionResult<ApiResponse<SaleReturnDto>>> ReturnSale(
        int id,
        [FromBody] CreateSaleReturnRequest request,
        CancellationToken cancellationToken)
    {
        var callerCanApprove = User.Claims.Any(c => c.Type == "perm" && c.Value == Permissions.Pos.ApproveVoidReturn);
        var result = await _pos.ReturnSaleAsync(id, request, GetActorId(), GetActorName(), callerCanApprove, cancellationToken);
        return Ok(ApiResponse<SaleReturnDto>.Ok(result, "Sale return processed."));
    }

    [HttpGet("held-sales")]
    [HasPermission(Permissions.Pos.Sell)]
    public async Task<ActionResult<ApiResponse<List<HeldSaleDto>>>> GetHeldSales(CancellationToken cancellationToken)
    {
        var result = await _pos.GetHeldSalesAsync(GetActorId(), cancellationToken);
        return Ok(ApiResponse<List<HeldSaleDto>>.Ok(result));
    }

    [HttpPost("held-sales")]
    [HasPermission(Permissions.Pos.Sell)]
    public async Task<ActionResult<ApiResponse<HeldSaleDto>>> HoldSale(
        [FromBody] HoldSaleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _pos.HoldSaleAsync(request, GetActorId(), cancellationToken);
        return Ok(ApiResponse<HeldSaleDto>.Ok(result, "Sale placed on hold."));
    }

    [HttpDelete("held-sales/{id:int}")]
    [HasPermission(Permissions.Pos.Sell)]
    public async Task<ActionResult<ApiResponse<object>>> DiscardHeldSale(int id, CancellationToken cancellationToken)
    {
        await _pos.DiscardHeldSaleAsync(id, GetActorId(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Held sale discarded."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
