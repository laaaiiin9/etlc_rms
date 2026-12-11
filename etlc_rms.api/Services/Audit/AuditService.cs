using System.Text.Json;
using etlc_rms.api.Middleware;
using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Audit;
using etlc_rms.infrastructure.Data;

namespace etlc_rms.api.Services.Audit;

public interface IAuditService
{
    void AddLog(
        int? userId,
        string? username,
        string action,
        string entityName,
        int? entityId = null,
        object? oldValues = null,
        object? newValues = null,
        string? notes = null);
}

public sealed class AuditService : IAuditService
{
    private readonly RmsDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditService(RmsDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    public void AddLog(
        int? userId,
        string? username,
        string action,
        string entityName,
        int? entityId = null,
        object? oldValues = null,
        object? newValues = null,
        string? notes = null)
    {
        var correlationId = _httpContextAccessor.HttpContext?.Items[CorrelationIdMiddleware.ItemKey]?.ToString();

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            Username = username,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            OldValuesJson = oldValues is null ? null : JsonSerializer.Serialize(oldValues),
            NewValuesJson = newValues is null ? null : JsonSerializer.Serialize(newValues),
            CorrelationId = correlationId,
            Notes = notes,
            OccurredAtUtc = DateTime.UtcNow
        });
    }
}
