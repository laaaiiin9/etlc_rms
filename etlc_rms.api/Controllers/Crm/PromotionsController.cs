using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Crm;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Crm;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Crm;

[ApiController]
[Route("api/crm/promotions")]
public sealed class PromotionsController : ControllerBase
{
    private readonly ICrmService _crm;

    public PromotionsController(ICrmService crm)
    {
        _crm = crm;
    }

    [HttpGet]
    [HasPermission(Permissions.Promotions.View)]
    public async Task<ActionResult<ApiResponse<List<PromotionDto>>>> GetAll(
        [FromQuery] bool activeOnly = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _crm.GetPromotionsAsync(activeOnly, cancellationToken);
        return Ok(ApiResponse<List<PromotionDto>>.Ok(result));
    }

    [HttpPost]
    [HasPermission(Permissions.Promotions.Manage)]
    public async Task<ActionResult<ApiResponse<PromotionDto>>> Create(
        [FromBody] SavePromotionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _crm.CreatePromotionAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<PromotionDto>.Ok(result, "Promotion created."));
    }

    [HttpPut("{id:int}")]
    [HasPermission(Permissions.Promotions.Manage)]
    public async Task<ActionResult<ApiResponse<PromotionDto>>> Update(
        int id,
        [FromBody] SavePromotionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _crm.UpdatePromotionAsync(id, request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<PromotionDto>.Ok(result, "Promotion updated."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
