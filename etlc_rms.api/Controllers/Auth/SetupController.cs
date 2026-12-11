using etlc_rms.api.Services.Auth;
using etlc_rms.contracts.Auth;
using etlc_rms.contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Auth;

[ApiController]
[Route("api/setup")]
[AllowAnonymous]
public sealed class SetupController : ControllerBase
{
    private readonly IAuthService _authService;

    public SetupController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet("status")]
    public async Task<ActionResult<ApiResponse<SetupStatusResponse>>> GetStatus(CancellationToken cancellationToken)
    {
        var result = await _authService.GetSetupStatusAsync(cancellationToken);
        return Ok(ApiResponse<SetupStatusResponse>.Ok(result));
    }

    [HttpPost("manager")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> CreateFirstManager(
        [FromBody] SetupManagerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.SetupFirstManagerAsync(request, cancellationToken);
        return Ok(ApiResponse<LoginResponse>.Ok(result, "Initial Manager account created."));
    }
}
