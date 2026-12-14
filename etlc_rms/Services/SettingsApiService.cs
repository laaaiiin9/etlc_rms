using System.Threading.Tasks;
using etlc_rms.contracts.Settings;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class SettingsApiService
    {
        private readonly ApiClient _client;

        public SettingsApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<StoreSettingDto> GetStoreSettingAsync()
        {
            var resp = await _client.GetAsync<StoreSettingDto>("api/settings/store");
            return resp.Data ?? new StoreSettingDto();
        }

        public async Task<StoreSettingDto> UpdateStoreSettingAsync(UpdateStoreSettingRequest request)
        {
            var resp = await _client.PutAsync<StoreSettingDto>("api/settings/store", request);
            return resp.Data;
        }
    }
}
