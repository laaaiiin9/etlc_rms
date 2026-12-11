using etlc_rms.api.Authorization;
using etlc_rms.contracts.Audit;
using etlc_rms.contracts.Common;
using etlc_rms.infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Controllers.Audit;

[ApiController]
[Route("api/audit-logs")]
public sealed class AuditLogsController : ControllerBase
{
    private readonly RmsDbContext _db;

    public AuditLogsController(RmsDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [HasPermission(Permissions.Audit.View)]
    public async Task<ActionResult<ApiResponse<PagedResult<AuditLogDto>>>> GetLogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] string? entityName = null,
        [FromQuery] DateTime? fromUtc = null,
        [FromQuery] DateTime? toUtc = null,
        CancellationToken cancellationToken = default)
    {
        if (!User.IsInRole("Manager"))
        {
            return Forbid();
        }
        if (page < 1) page = 1;
        if (pageSize is < 1 or > 200) pageSize = 50;

        var query = _db.AuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(entityName) && !string.Equals(entityName, "All", StringComparison.OrdinalIgnoreCase))
        {
            var ent = entityName.Trim();
            query = query.Where(a => a.EntityName == ent);
        }

        if (fromUtc.HasValue)
        {
            query = query.Where(a => a.OccurredAtUtc >= fromUtc.Value);
        }

        if (toUtc.HasValue)
        {
            query = query.Where(a => a.OccurredAtUtc <= toUtc.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(a =>
                (a.Username != null && a.Username.Contains(term)) ||
                a.Action.Contains(term) ||
                a.EntityName.Contains(term) ||
                (a.Notes != null && a.Notes.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(a => a.OccurredAtUtc)
            .ThenByDescending(a => a.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AuditLogDto
            {
                Id = a.Id,
                UserId = a.UserId,
                Username = a.Username,
                Action = a.Action,
                EntityName = a.EntityName,
                EntityId = a.EntityId,
                OldValuesJson = a.OldValuesJson,
                NewValuesJson = a.NewValuesJson,
                Notes = a.Notes,
                OccurredAtUtc = a.OccurredAtUtc
            })
            .ToListAsync(cancellationToken);

        return Ok(ApiResponse<PagedResult<AuditLogDto>>.Ok(new PagedResult<AuditLogDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        }));
    }
}
