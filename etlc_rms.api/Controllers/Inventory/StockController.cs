using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Inventory;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Inventory;

[ApiController]
[Route("api/inventory")]
public sealed class StockController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public StockController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpGet("movements")]
    [HasPermission(Permissions.Products.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<StockMovementDto>>>> GetMovements(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] int? productId = null,
        [FromQuery] DateTime? fromUtc = null,
        [FromQuery] DateTime? toUtc = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _inventory.GetMovementsAsync(
            new PagedRequest { Page = page, PageSize = pageSize, Search = search },
            productId,
            fromUtc,
            toUtc,
            cancellationToken);

        return Ok(ApiResponse<PagedResult<StockMovementDto>>.Ok(result));
    }

    [HttpGet("adjustments")]
    [HasPermission(Permissions.StockAdjustments.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<StockAdjustmentDto>>>> GetAdjustments(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _inventory.GetAdjustmentsAsync(
            new PagedRequest { Page = page, PageSize = pageSize },
            status,
            cancellationToken);

        return Ok(ApiResponse<PagedResult<StockAdjustmentDto>>.Ok(result));
    }

    [HttpPost("adjustments")]
    [HasPermission(Permissions.StockAdjustments.Create)]
    public async Task<ActionResult<ApiResponse<StockAdjustmentDto>>> CreateAdjustment(
        [FromBody] CreateStockAdjustmentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _inventory.CreateAdjustmentAsync(request, GetActorId(), GetActorName(), cancellationToken);
        var message = result.Status == "Approved"
            ? "Stock adjustment applied."
            : "Stock adjustment submitted for approval.";
        return Ok(ApiResponse<StockAdjustmentDto>.Ok(result, message));
    }

    [HttpPost("adjustments/{id:int}/approve")]
    [HasPermission(Permissions.StockAdjustments.Approve)]
    public async Task<ActionResult<ApiResponse<StockAdjustmentDto>>> ApproveAdjustment(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _inventory.ApproveAdjustmentAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<StockAdjustmentDto>.Ok(result, "Stock adjustment approved and applied."));
    }

    [HttpPost("adjustments/{id:int}/reject")]
    [HasPermission(Permissions.StockAdjustments.Approve)]
    public async Task<ActionResult<ApiResponse<StockAdjustmentDto>>> RejectAdjustment(
        int id,
        [FromBody] RejectAdjustmentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _inventory.RejectAdjustmentAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<StockAdjustmentDto>.Ok(result, "Stock adjustment rejected."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
