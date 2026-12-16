using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Crm;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Crm;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Crm;

[ApiController]
[Route("api/crm")]
[Authorize]
public sealed class CrmExtendedController : ControllerBase
{
    private readonly ICrmExtendedService _service;

    public CrmExtendedController(ICrmExtendedService service)
    {
        _service = service;
    }

    [HttpGet("tickets")]
    [HasPermission(Permissions.Customers.View)]
    public async Task<ActionResult<ApiResponse<List<CustomerTicketDto>>>> GetTickets(
        [FromQuery] string? search,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetTicketsAsync(search, status, cancellationToken);
        return Ok(ApiResponse<List<CustomerTicketDto>>.Ok(result));
    }

    [HttpPost("tickets")]
    [HasPermission(Permissions.Customers.Create)]
    public async Task<ActionResult<ApiResponse<CustomerTicketDto>>> CreateTicket(
        [FromBody] CreateCustomerTicketRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateTicketAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<CustomerTicketDto>.Ok(result, "Customer ticket recorded."));
    }

    [HttpPut("tickets/{id:int}/status")]
    [HasPermission(Permissions.Customers.Manage)]
    public async Task<ActionResult<ApiResponse<CustomerTicketDto>>> UpdateTicketStatus(
        int id,
        [FromBody] UpdateCustomerTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.UpdateTicketStatusAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<CustomerTicketDto>.Ok(result, "Ticket status updated."));
    }

    [HttpGet("warranties")]
    [HasPermission(Permissions.Customers.View)]
    public async Task<ActionResult<ApiResponse<List<WarrantyRecordDto>>>> GetWarranties(
        [FromQuery] string? search,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetWarrantiesAsync(search, status, cancellationToken);
        return Ok(ApiResponse<List<WarrantyRecordDto>>.Ok(result));
    }

    [HttpPost("warranties")]
    [HasPermission(Permissions.Customers.Create)]
    public async Task<ActionResult<ApiResponse<WarrantyRecordDto>>> CreateWarranty(
        [FromBody] CreateWarrantyRecordRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateWarrantyAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<WarrantyRecordDto>.Ok(result, "Warranty record registered."));
    }

    [HttpPut("warranties/{id:int}/status")]
    [HasPermission(Permissions.Customers.Manage)]
    public async Task<ActionResult<ApiResponse<WarrantyRecordDto>>> UpdateWarrantyStatus(
        int id,
        [FromBody] UpdateWarrantyStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.UpdateWarrantyStatusAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<WarrantyRecordDto>.Ok(result, "Warranty status updated."));
    }

    [HttpGet("installments")]
    [HasPermission(Permissions.Customers.View)]
    public async Task<ActionResult<ApiResponse<List<InstallmentPlanDto>>>> GetInstallmentPlans(
        [FromQuery] string? search,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetInstallmentPlansAsync(search, status, cancellationToken);
        return Ok(ApiResponse<List<InstallmentPlanDto>>.Ok(result));
    }

    [HttpPost("installments")]
    [HasPermission(Permissions.Customers.Create)]
    public async Task<ActionResult<ApiResponse<InstallmentPlanDto>>> CreateInstallmentPlan(
        [FromBody] CreateInstallmentPlanRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateInstallmentPlanAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<InstallmentPlanDto>.Ok(result, "Installment plan created."));
    }

    [HttpPost("installments/{id:int}/payments")]
    [HasPermission(Permissions.Customers.Create)]
    public async Task<ActionResult<ApiResponse<InstallmentPlanDto>>> RecordInstallmentPayment(
        int id,
        [FromBody] RecordInstallmentPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.RecordInstallmentPaymentAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<InstallmentPlanDto>.Ok(result, "Installment payment recorded."));
    }

    private int GetActorId() => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    private string GetActorName() => User.Identity?.Name ?? "system";
}
