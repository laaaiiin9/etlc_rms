using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Disbursement;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Disbursement;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Disbursement;

[ApiController]
[Route("api/disbursement")]
public sealed class DisbursementController : ControllerBase
{
    private readonly IDisbursementService _service;

    public DisbursementController(IDisbursementService service)
    {
        _service = service;
    }

    // --- Supplier Invoices ---

    [HttpGet("invoices")]
    [HasPermission(Permissions.Invoices.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<SupplierInvoiceDto>>>> GetInvoices(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] bool? discrepancyOnly = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.GetInvoicesAsync(
            new PagedRequest { Page = page, PageSize = pageSize, Search = search },
            status,
            discrepancyOnly,
            cancellationToken);
        return Ok(ApiResponse<PagedResult<SupplierInvoiceDto>>.Ok(result));
    }

    [HttpPost("invoices")]
    [HasPermission(Permissions.Invoices.Manage)]
    public async Task<ActionResult<ApiResponse<SupplierInvoiceDto>>> CreateInvoice(
        [FromBody] CreateSupplierInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateInvoiceAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<SupplierInvoiceDto>.Ok(result, "Supplier invoice recorded."));
    }

    // --- Disbursements (Payments) ---

    [HttpGet("payments")]
    [HasPermission(Permissions.Disbursements.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<DisbursementDto>>>> GetPayments(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.GetDisbursementsAsync(
            new PagedRequest { Page = page, PageSize = pageSize, Search = search },
            status,
            cancellationToken);
        return Ok(ApiResponse<PagedResult<DisbursementDto>>.Ok(result));
    }

    [HttpPost("payments")]
    [HasPermission(Permissions.Disbursements.Manage)]
    public async Task<ActionResult<ApiResponse<DisbursementDto>>> CreatePayment(
        [FromBody] CreateDisbursementRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateDisbursementAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<DisbursementDto>.Ok(result, "Payment posted."));
    }

    [HttpPost("payments/{id:int}/reverse")]
    [HasPermission(Permissions.Disbursements.Manage)]
    public async Task<ActionResult<ApiResponse<DisbursementDto>>> ReversePayment(
        int id,
        [FromBody] ReverseDisbursementRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.ReverseDisbursementAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<DisbursementDto>.Ok(result, "Payment reversed."));
    }

    // --- Expenses ---

    [HttpGet("expense-categories")]
    [HasPermission(Permissions.Expenses.View)]
    public async Task<ActionResult<ApiResponse<List<ExpenseCategoryDto>>>> GetExpenseCategories(CancellationToken cancellationToken)
    {
        var result = await _service.GetExpenseCategoriesAsync(cancellationToken);
        return Ok(ApiResponse<List<ExpenseCategoryDto>>.Ok(result));
    }

    [HttpGet("expenses")]
    [HasPermission(Permissions.Expenses.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<ExpenseDto>>>> GetExpenses(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.GetExpensesAsync(
            new PagedRequest { Page = page, PageSize = pageSize, Search = search },
            categoryId,
            status,
            cancellationToken);
        return Ok(ApiResponse<PagedResult<ExpenseDto>>.Ok(result));
    }

    [HttpPost("expenses")]
    [HasPermission(Permissions.Expenses.Manage)]
    public async Task<ActionResult<ApiResponse<ExpenseDto>>> CreateExpense(
        [FromBody] CreateExpenseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateExpenseAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<ExpenseDto>.Ok(result, "Expense recorded."));
    }

    [HttpPost("expenses/{id:int}/reverse")]
    [HasPermission(Permissions.Expenses.Manage)]
    public async Task<ActionResult<ApiResponse<ExpenseDto>>> ReverseExpense(
        int id,
        [FromBody] ReverseDisbursementRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.ReverseExpenseAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<ExpenseDto>.Ok(result, "Expense reversed."));
    }

    // --- Attachments ---

    [HttpPost("attachments")]
    [HasPermission(Permissions.Expenses.Manage)]
    [RequestSizeLimit(15_728_640)]
    public async Task<ActionResult<ApiResponse<AttachmentDto>>> UploadAttachment(
        IFormFile file,
        [FromQuery] string entityType = "Expense",
        [FromQuery] int entityId = 0,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(ApiResponse<AttachmentDto>.Fail("File is required."));
        }

        await using var stream = file.OpenReadStream();
        var dto = await _service.UploadAttachmentAsync(
            entityType,
            entityId,
            file.FileName,
            file.ContentType ?? "application/octet-stream",
            stream,
            GetActorId(),
            GetActorName(),
            cancellationToken);

        return Ok(ApiResponse<AttachmentDto>.Ok(dto, "Attachment uploaded."));
    }

    [HttpGet("attachments/{id:int}")]
    [HasPermission(Permissions.Expenses.View)]
    public async Task<IActionResult> DownloadAttachment(int id, CancellationToken cancellationToken)
    {
        var (bytes, fileName, contentType) = await _service.DownloadAttachmentAsync(id, cancellationToken);
        return File(bytes, contentType, fileName);
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
