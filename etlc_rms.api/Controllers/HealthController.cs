using etlc_rms.contracts.Common;
using etlc_rms.infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    private readonly RmsDbContext _db;
    private readonly IConfiguration _configuration;

    public HealthController(RmsDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> Get(CancellationToken cancellationToken)
    {
        var canConnect = await _db.Database.CanConnectAsync(cancellationToken);
        var mode = _configuration["App:Mode"] ?? "Store";

        var payload = new
        {
            Status = canConnect ? "Healthy" : "Degraded",
            Mode = mode,
            DatabaseConnected = canConnect,
            UtcTime = DateTime.UtcNow
        };

        return Ok(ApiResponse<object>.Ok(payload, "ETLC RMS API is running."));
    }
}
