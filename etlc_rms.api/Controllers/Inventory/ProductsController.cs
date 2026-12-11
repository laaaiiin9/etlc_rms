using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Inventory;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Inventory;

[ApiController]
[Route("api/inventory/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public ProductsController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpGet]
    [HasPermission(Permissions.Products.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? stockFilter = null,
        [FromQuery] bool activeOnly = false,
        [FromQuery] bool includeArchived = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _inventory.GetProductsAsync(
            new PagedRequest { Page = page, PageSize = pageSize, Search = search },
            categoryId,
            stockFilter,
            activeOnly,
            includeArchived,
            cancellationToken);

        return Ok(ApiResponse<PagedResult<ProductDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    [HasPermission(Permissions.Products.View)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _inventory.GetProductByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<ProductDto>.Ok(result));
    }

    [HttpPost]
    [HasPermission(Permissions.Products.Manage)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Create(
        [FromBody] SaveProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _inventory.CreateProductAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<ProductDto>.Ok(result, "Product created."));
    }

    [HttpPut("{id:int}")]
    [HasPermission(Permissions.Products.Manage)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Update(
        int id,
        [FromBody] SaveProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _inventory.UpdateProductAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<ProductDto>.Ok(result, "Product updated."));
    }

    [HttpDelete("{id:int}")]
    [HasPermission(Permissions.Products.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Archive(int id, CancellationToken cancellationToken)
    {
        await _inventory.ArchiveProductAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Product archived."));
    }

    [HttpPost("{id:int}/restore")]
    [HasPermission(Permissions.Products.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Restore(int id, CancellationToken cancellationToken)
    {
        await _inventory.RestoreProductAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Product restored."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
