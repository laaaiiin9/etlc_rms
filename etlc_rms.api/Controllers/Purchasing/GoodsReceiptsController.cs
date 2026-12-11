using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Purchasing;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Purchasing;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Purchasing;

[ApiController]
[Route("api/purchasing/receipts")]
public sealed class GoodsReceiptsController : ControllerBase
{
    private readonly IPurchasingService _purchasing;

    public GoodsReceiptsController(IPurchasingService purchasing)
    {
        _purchasing = purchasing;
    }

    [HttpGet]
    [HasPermission(Permissions.GoodsReceipts.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<GoodsReceiptDto>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] int? purchaseOrderId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _purchasing.GetReceiptsAsync(
            new PagedRequest { Page = page, PageSize = pageSize },
            purchaseOrderId,
            cancellationToken);
        return Ok(ApiResponse<PagedResult<GoodsReceiptDto>>.Ok(result));
    }

    [HttpPost]
    [HasPermission(Permissions.GoodsReceipts.Receive)]
    public async Task<ActionResult<ApiResponse<GoodsReceiptDto>>> Create(
        [FromBody] CreateGoodsReceiptRequest request,
        CancellationToken cancellationToken)
    {
        var canOverReceive = User.Claims.Any(c => c.Type == "perm" && c.Value == Permissions.GoodsReceipts.ApproveOverReceive);
        var result = await _purchasing.CreateReceiptAsync(request, GetActorId(), GetActorName(), canOverReceive, cancellationToken);
        return Ok(ApiResponse<GoodsReceiptDto>.Ok(result, "Goods received and accepted stock updated."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
