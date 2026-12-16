using System.Threading.Tasks;
using etlc_rms.contracts.Sync;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class SyncApiService
    {
        private readonly ApiClient _client;

        public SyncApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<SyncStatusDto> GetStatusAsync()
        {
            var resp = await _client.GetAsync<SyncStatusDto>("api/sync/status");
            return resp.Data;
        }

        public async Task<SyncStatusDto> TriggerSyncAsync()
        {
            var resp = await _client.PostAsync<SyncStatusDto>("api/sync/trigger", new { });
            return resp.Data;
        }
    }
}
