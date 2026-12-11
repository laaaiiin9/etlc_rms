using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Purchasing;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Purchasing;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Purchasing;

[ApiController]
[Route("api/purchasing/suppliers")]
public sealed class SuppliersController : ControllerBase
{
    private readonly ISupplierService _suppliers;

    public SuppliersController(ISupplierService suppliers)
    {
        _suppliers = suppliers;
    }

    [HttpGet]
    [HasPermission(Permissions.Suppliers.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<SupplierDto>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] bool activeOnly = false,
        [FromQuery] bool includeArchived = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _suppliers.GetSuppliersAsync(
            new PagedRequest { Page = page, PageSize = pageSize, Search = search },
            activeOnly,
            includeArchived,
            cancellationToken);

        return Ok(ApiResponse<PagedResult<SupplierDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    [HasPermission(Permissions.Suppliers.View)]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _suppliers.GetSupplierByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<SupplierDto>.Ok(result));
    }

    [HttpPost]
    [HasPermission(Permissions.Suppliers.Manage)]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> Create(
        [FromBody] SaveSupplierRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _suppliers.CreateSupplierAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<SupplierDto>.Ok(result, "Supplier created."));
    }

    [HttpPut("{id:int}")]
    [HasPermission(Permissions.Suppliers.Manage)]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> Update(
        int id,
        [FromBody] SaveSupplierRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _suppliers.UpdateSupplierAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<SupplierDto>.Ok(result, "Supplier updated."));
    }

    [HttpDelete("{id:int}")]
    [HasPermission(Permissions.Suppliers.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Archive(int id, CancellationToken cancellationToken)
    {
        await _suppliers.ArchiveSupplierAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Supplier archived."));
    }

    [HttpPost("{id:int}/restore")]
    [HasPermission(Permissions.Suppliers.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Restore(int id, CancellationToken cancellationToken)
    {
        await _suppliers.RestoreSupplierAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Supplier restored."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
