using System;
using System.Threading.Tasks;
using etlc_rms.contracts.Audit;
using etlc_rms.contracts.Common;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class AuditApiService
    {
        private readonly ApiClient _client;

        public AuditApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<PagedResult<AuditLogDto>> GetLogsAsync(
            int page,
            int pageSize,
            string search = null,
            string entityName = null,
            DateTime? fromUtc = null,
            DateTime? toUtc = null)
        {
            string url = string.Format(
                "api/audit-logs?page={0}&pageSize={1}&search={2}&entityName={3}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty),
                Uri.EscapeDataString(entityName ?? string.Empty));

            if (fromUtc.HasValue)
            {
                url += "&fromUtc=" + Uri.EscapeDataString(fromUtc.Value.ToString("O"));
            }
            if (toUtc.HasValue)
            {
                url += "&toUtc=" + Uri.EscapeDataString(toUtc.Value.ToString("O"));
            }

            var resp = await _client.GetAsync<PagedResult<AuditLogDto>>(url);
            return resp.Data ?? new PagedResult<AuditLogDto>();
        }
    }
}
