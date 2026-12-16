using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Sync;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Sync;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Sync;

[ApiController]
[Route("api/sync")]
public sealed class SyncController : ControllerBase
{
    private readonly ISyncService _syncService;

    public SyncController(ISyncService syncService)
    {
        _syncService = syncService;
    }

    [HttpGet("status")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<SyncStatusDto>>> GetStatus(CancellationToken cancellationToken)
    {
        var result = await _syncService.GetStatusAsync(cancellationToken);
        return Ok(ApiResponse<SyncStatusDto>.Ok(result));
    }

    [HttpPost("trigger")]
    [Authorize]
    [HasPermission(Permissions.Sync.Manage)]
    public async Task<ActionResult<ApiResponse<SyncStatusDto>>> TriggerSync(CancellationToken cancellationToken)
    {
        var result = await _syncService.TriggerSyncAsync(cancellationToken);
        return Ok(ApiResponse<SyncStatusDto>.Ok(result, "Sync check completed."));
    }

    [HttpPost("receive")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<SyncBatchResultDto>>> ReceiveBatch(
        [FromBody] SyncBatchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _syncService.ReceiveBatchAsync(request, cancellationToken);
        return Ok(ApiResponse<SyncBatchResultDto>.Ok(result, "Batch received."));
    }
}
