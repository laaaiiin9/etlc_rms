using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Inventory;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Inventory;

[ApiController]
[Route("api/inventory/categories")]
public sealed class CategoriesController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public CategoriesController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpGet]
    [HasPermission(Permissions.Categories.View)]
    public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] bool activeOnly = false,
        [FromQuery] bool includeArchived = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _inventory.GetCategoriesAsync(search, activeOnly, includeArchived, cancellationToken);
        return Ok(ApiResponse<List<CategoryDto>>.Ok(result));
    }

    [HttpPost]
    [HasPermission(Permissions.Categories.Manage)]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Create(
        [FromBody] SaveCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _inventory.CreateCategoryAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<CategoryDto>.Ok(result, "Category created."));
    }

    [HttpPut("{id:int}")]
    [HasPermission(Permissions.Categories.Manage)]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Update(
        int id,
        [FromBody] SaveCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _inventory.UpdateCategoryAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<CategoryDto>.Ok(result, "Category updated."));
    }

    [HttpDelete("{id:int}")]
    [HasPermission(Permissions.Categories.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Archive(int id, CancellationToken cancellationToken)
    {
        await _inventory.ArchiveCategoryAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Category archived."));
    }

    [HttpPost("{id:int}/restore")]
    [HasPermission(Permissions.Categories.Manage)]
    public async Task<ActionResult<ApiResponse<object>>> Restore(int id, CancellationToken cancellationToken)
    {
        await _inventory.RestoreCategoryAsync(id, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Category and connected products restored."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
