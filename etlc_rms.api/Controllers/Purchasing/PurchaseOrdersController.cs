using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Purchasing;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Purchasing;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Purchasing;

[ApiController]
[Route("api/purchasing/orders")]
public sealed class PurchaseOrdersController : ControllerBase
{
    private readonly IPurchasingService _purchasing;

    public PurchaseOrdersController(IPurchasingService purchasing)
    {
        _purchasing = purchasing;
    }

    [HttpGet]
    [HasPermission(Permissions.PurchaseOrders.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<PurchaseOrderDto>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _purchasing.GetOrdersAsync(
            new PagedRequest { Page = page, PageSize = pageSize, Search = search },
            status,
            cancellationToken);
        return Ok(ApiResponse<PagedResult<PurchaseOrderDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    [HasPermission(Permissions.PurchaseOrders.View)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _purchasing.GetOrderByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result));
    }

    [HttpPost]
    [HasPermission(Permissions.PurchaseOrders.Create)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Create(
        [FromBody] SavePurchaseOrderRequest request,
        CancellationToken cancellationToken)
    {
        var isManager = User.IsInRole(Roles.Manager);
        var result = await _purchasing.CreateOrderAsync(request, GetActorId(), GetActorName(), isManager, cancellationToken);
        var message = isManager
            ? "Purchase order created and automatically approved."
            : "Purchase order created.";
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, message));
    }

    [HttpPut("{id:int}")]
    [HasPermission(Permissions.PurchaseOrders.Manage)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Update(
        int id,
        [FromBody] SavePurchaseOrderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _purchasing.UpdateOrderAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order updated."));
    }

    [HttpPost("{id:int}/submit")]
    [HasPermission(Permissions.PurchaseOrders.Create)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Submit(int id, CancellationToken cancellationToken)
    {
        var result = await _purchasing.SubmitOrderAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order submitted for approval."));
    }

    [HttpPost("{id:int}/approve")]
    [HasPermission(Permissions.PurchaseOrders.Approve)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Approve(int id, CancellationToken cancellationToken)
    {
        var isManager = User.IsInRole(Roles.Manager);
        var result = await _purchasing.ApproveOrderAsync(id, GetActorId(), GetActorName(), isManager, cancellationToken);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order approved."));
    }

    [HttpPost("{id:int}/reject")]
    [HasPermission(Permissions.PurchaseOrders.Approve)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Reject(
        int id,
        [FromBody] RejectPurchaseOrderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _purchasing.RejectOrderAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order rejected."));
    }

    [HttpPost("{id:int}/mark-sent")]
    [HasPermission(Permissions.PurchaseOrders.Manage)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> MarkSent(int id, CancellationToken cancellationToken)
    {
        var result = await _purchasing.MarkSentAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order marked as sent."));
    }

    [HttpPost("{id:int}/cancel")]
    [HasPermission(Permissions.PurchaseOrders.Manage)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await _purchasing.CancelOrderAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order cancelled."));
    }

    [HttpPost("{id:int}/close")]
    [HasPermission(Permissions.PurchaseOrders.Manage)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Close(int id, CancellationToken cancellationToken)
    {
        var result = await _purchasing.CloseOrderAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order closed."));
    }

    [HttpGet("{id:int}/pdf")]
    [HasPermission(Permissions.PurchaseOrders.View)]
    public async Task<IActionResult> DownloadPdf(int id, CancellationToken cancellationToken)
    {
        var (pdfBytes, fileName) = await _purchasing.GenerateOrderPdfAsync(id, cancellationToken);
        return File(pdfBytes, "application/pdf", fileName);
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
