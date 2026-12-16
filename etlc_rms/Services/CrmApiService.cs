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

        public async Task<List<CustomerTicketDto>> GetTicketsAsync(string search = null, string status = null)
        {
            string url = string.Format("api/crm/tickets?search={0}&status={1}",
                Uri.EscapeDataString(search ?? string.Empty),
                Uri.EscapeDataString(status ?? string.Empty));
            var resp = await _client.GetAsync<List<CustomerTicketDto>>(url);
            return resp.Data ?? new List<CustomerTicketDto>();
        }

        public async Task<CustomerTicketDto> CreateTicketAsync(CreateCustomerTicketRequest request)
        {
            var resp = await _client.PostAsync<CustomerTicketDto>("api/crm/tickets", request);
            return resp.Data;
        }

        public async Task<CustomerTicketDto> UpdateTicketStatusAsync(int id, string status, string resolutionNotes)
        {
            var resp = await _client.PutAsync<CustomerTicketDto>(
                "api/crm/tickets/" + id + "/status",
                new UpdateCustomerTicketStatusRequest { Status = status, ResolutionNotes = resolutionNotes });
            return resp.Data;
        }

        public async Task<List<WarrantyRecordDto>> GetWarrantiesAsync(string search = null, string status = null)
        {
            string url = string.Format("api/crm/warranties?search={0}&status={1}",
                Uri.EscapeDataString(search ?? string.Empty),
                Uri.EscapeDataString(status ?? string.Empty));
            var resp = await _client.GetAsync<List<WarrantyRecordDto>>(url);
            return resp.Data ?? new List<WarrantyRecordDto>();
        }

        public async Task<WarrantyRecordDto> CreateWarrantyAsync(CreateWarrantyRecordRequest request)
        {
            var resp = await _client.PostAsync<WarrantyRecordDto>("api/crm/warranties", request);
            return resp.Data;
        }

        public async Task<WarrantyRecordDto> UpdateWarrantyStatusAsync(int id, string status, string claimNotes)
        {
            var resp = await _client.PutAsync<WarrantyRecordDto>(
                "api/crm/warranties/" + id + "/status",
                new UpdateWarrantyStatusRequest { Status = status, ClaimNotes = claimNotes });
            return resp.Data;
        }

        public async Task<List<InstallmentPlanDto>> GetInstallmentPlansAsync(string search = null, string status = null)
        {
            string url = string.Format("api/crm/installments?search={0}&status={1}",
                Uri.EscapeDataString(search ?? string.Empty),
                Uri.EscapeDataString(status ?? string.Empty));
            var resp = await _client.GetAsync<List<InstallmentPlanDto>>(url);
            return resp.Data ?? new List<InstallmentPlanDto>();
        }

        public async Task<InstallmentPlanDto> CreateInstallmentPlanAsync(CreateInstallmentPlanRequest request)
        {
            var resp = await _client.PostAsync<InstallmentPlanDto>("api/crm/installments", request);
            return resp.Data;
        }

        public async Task<InstallmentPlanDto> RecordInstallmentPaymentAsync(int planId, RecordInstallmentPaymentRequest request)
        {
            var resp = await _client.PostAsync<InstallmentPlanDto>("api/crm/installments/" + planId + "/payments", request);
            return resp.Data;
        }
    }
}
