using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Crm;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class CrmApiService
    {
        private readonly ApiClient _client;

        public CrmApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<PagedResult<CustomerDto>> GetCustomersAsync(int page, int pageSize, string search = null, bool activeOnly = false, bool includeArchived = false)
        {
            string url = string.Format(
                "api/crm/customers?page={0}&pageSize={1}&search={2}&activeOnly={3}&includeArchived={4}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty),
                activeOnly ? "true" : "false",
                includeArchived ? "true" : "false");
            var resp = await _client.GetAsync<PagedResult<CustomerDto>>(url);
            return resp.Data ?? new PagedResult<CustomerDto>();
        }

        public async Task<CustomerProfileDto> GetCustomerProfileAsync(int id)
        {
            var resp = await _client.GetAsync<CustomerProfileDto>("api/crm/customers/" + id + "/profile");
            return resp.Data;
        }

        public async Task<CustomerDto> CreateCustomerAsync(SaveCustomerRequest request)
        {
            var resp = await _client.PostAsync<CustomerDto>("api/crm/customers", request);
            return resp.Data;
        }

        public async Task<CustomerDto> UpdateCustomerAsync(int id, SaveCustomerRequest request)
        {
            var resp = await _client.PutAsync<CustomerDto>("api/crm/customers/" + id, request);
            return resp.Data;
        }

        public Task ArchiveCustomerAsync(int id)
        {
            return _client.DeleteAsync<object>("api/crm/customers/" + id);
        }

        public Task RestoreCustomerAsync(int id)
        {
            return _client.PostAsync<object>("api/crm/customers/" + id + "/restore", new { });
        }

        public async Task<LoyaltyTransactionDto> AdjustLoyaltyAsync(int customerId, decimal pointsDelta, string reason)
        {
            var resp = await _client.PostAsync<LoyaltyTransactionDto>(
                "api/crm/customers/" + customerId + "/loyalty-adjust",
                new AdjustLoyaltyRequest { PointsDelta = pointsDelta, Reason = reason });
            return resp.Data;
        }

        public async Task<List<PromotionDto>> GetPromotionsAsync(bool activeOnly = false)
        {
            var resp = await _client.GetAsync<List<PromotionDto>>("api/crm/promotions?activeOnly=" + (activeOnly ? "true" : "false"));
            return resp.Data ?? new List<PromotionDto>();
        }

        public async Task<PromotionDto> CreatePromotionAsync(SavePromotionRequest request)
        {
            var resp = await _client.PostAsync<PromotionDto>("api/crm/promotions", request);
            return resp.Data;
        }
    }
}
