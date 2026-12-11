using System;
using System.Threading.Tasks;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Purchasing;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class SuppliersApiService
    {
        private readonly ApiClient _client;

        public SuppliersApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<PagedResult<SupplierDto>> GetSuppliersAsync(int page, int pageSize, string search = null, bool activeOnly = false, bool includeArchived = false)
        {
            string url = string.Format(
                "api/purchasing/suppliers?page={0}&pageSize={1}&search={2}&activeOnly={3}&includeArchived={4}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty),
                activeOnly ? "true" : "false",
                includeArchived ? "true" : "false");
            var resp = await _client.GetAsync<PagedResult<SupplierDto>>(url);
            return resp.Data ?? new PagedResult<SupplierDto>();
        }

        public async Task<SupplierDto> CreateSupplierAsync(SaveSupplierRequest request)
        {
            var resp = await _client.PostAsync<SupplierDto>("api/purchasing/suppliers", request);
            return resp.Data;
        }

        public async Task<SupplierDto> UpdateSupplierAsync(int id, SaveSupplierRequest request)
        {
            var resp = await _client.PutAsync<SupplierDto>("api/purchasing/suppliers/" + id, request);
            return resp.Data;
        }

        public Task ArchiveSupplierAsync(int id)
        {
            return _client.DeleteAsync<object>("api/purchasing/suppliers/" + id);
        }

        public Task RestoreSupplierAsync(int id)
        {
            return _client.PostAsync<object>("api/purchasing/suppliers/" + id + "/restore", new { });
        }
    }
}
