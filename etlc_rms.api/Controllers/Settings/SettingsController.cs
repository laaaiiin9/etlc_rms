using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Settings;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Settings;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Settings;

[ApiController]
[Route("api/settings/store")]
public sealed class SettingsController : ControllerBase
{
    private readonly ISettingsService _settings;

    public SettingsController(ISettingsService settings)
    {
        _settings = settings;
    }

    [HttpGet]
    [HasPermission(Permissions.Settings.View)]
    public async Task<ActionResult<ApiResponse<StoreSettingDto>>> Get(CancellationToken cancellationToken)
    {
        var result = await _settings.GetStoreSettingAsync(cancellationToken);
        return Ok(ApiResponse<StoreSettingDto>.Ok(result));
    }

    [HttpPut]
    [HasPermission(Permissions.Settings.Manage)]
    public async Task<ActionResult<ApiResponse<StoreSettingDto>>> Update(
        [FromBody] UpdateStoreSettingRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _settings.UpdateStoreSettingAsync(request, GetActorId(), GetActorName(), cancellationToken);
        return Ok(ApiResponse<StoreSettingDto>.Ok(result, "Store settings updated."));
    }

    private int GetActorId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetActorName() => User.Identity?.Name ?? string.Empty;
}
