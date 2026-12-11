using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Crm;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Crm;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Crm;

[ApiController]
[Route("api/crm/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICrmService _crm;

    public CustomersController(ICrmService crm)
    {
        _crm = crm;
    }

    [HttpGet]
    [HasPermission(Permissions.Customers.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<CustomerDto>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] bool activeOnly = false,
        [FromQuery] bool includeArchived = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _crm.GetCustomersAsync(
            new PagedRequest { Page = page, PageSize = pageSize, Search = search },
            activeOnly,
            includeArchived,
            cancellationToken);
        return Ok(ApiResponse<PagedResult<CustomerDto>>.Ok(result));
    }

    [HttpGet("{id:int}/profile")]
    [HasPermission(Permissions.Customers.View)]
    public async Task<ActionResult<ApiResponse<CustomerProfileDto>>> GetProfile(int id, CancellationToken cancellationToken)
    {
        var result = await _crm.GetCustomerProfileAsync(id, cancellationToken);
        return Ok(ApiResponse<CustomerProfileDto>.Ok(result));
    }

    [HttpPost]
    [HasPermission(Permissions.Customers.Create)]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Create(
        [FromBody] SaveCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _crm.CreateCustomerAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<CustomerDto>.Ok(result, "Customer registered."));
    }

    [HttpPut("{id:int}")]
    [HasPermission(Permissions.Customers.Manage)]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Update(
        int id,
        [FromBody] SaveCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _crm.UpdateCustomerAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<CustomerDto>.Ok(result, "Customer updated."));
    }

    [HttpDelete("{id:int}")]
    [HasPermission(Permissions.Customers.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Archive(int id, CancellationToken cancellationToken)
    {
        await _crm.ArchiveCustomerAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Customer archived."));
    }

    [HttpPost("{id:int}/restore")]
    [HasPermission(Permissions.Customers.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Restore(int id, CancellationToken cancellationToken)
    {
        await _crm.RestoreCustomerAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Customer restored."));
    }

    [HttpPost("{id:int}/loyalty-adjust")]
    [HasPermission(Permissions.Loyalty.Adjust)]
    public async Task<ActionResult<ApiResponse<LoyaltyTransactionDto>>> AdjustLoyalty(
        int id,
        [FromBody] AdjustLoyaltyRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _crm.AdjustLoyaltyAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<LoyaltyTransactionDto>.Ok(result, "Loyalty points adjusted."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
