using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Disbursement;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class DisbursementApiService
    {
        private readonly ApiClient _client;

        public DisbursementApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<PagedResult<SupplierInvoiceDto>> GetInvoicesAsync(int page, int pageSize, string search = null, string status = null, bool? discrepancyOnly = null)
        {
            string url = string.Format(
                "api/disbursement/invoices?page={0}&pageSize={1}&search={2}&status={3}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty),
                Uri.EscapeDataString(status ?? string.Empty));
            if (discrepancyOnly.HasValue)
            {
                url += "&discrepancyOnly=" + (discrepancyOnly.Value ? "true" : "false");
            }
            var resp = await _client.GetAsync<PagedResult<SupplierInvoiceDto>>(url);
            return resp.Data ?? new PagedResult<SupplierInvoiceDto>();
        }

        public async Task<SupplierInvoiceDto> CreateInvoiceAsync(CreateSupplierInvoiceRequest request)
        {
            var resp = await _client.PostAsync<SupplierInvoiceDto>("api/disbursement/invoices", request);
            return resp.Data;
        }

        public async Task<PagedResult<DisbursementDto>> GetPaymentsAsync(int page, int pageSize, string search = null, string status = null)
        {
            string url = string.Format(
                "api/disbursement/payments?page={0}&pageSize={1}&search={2}&status={3}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty),
                Uri.EscapeDataString(status ?? string.Empty));
            var resp = await _client.GetAsync<PagedResult<DisbursementDto>>(url);
            return resp.Data ?? new PagedResult<DisbursementDto>();
        }

        public async Task<DisbursementDto> CreatePaymentAsync(CreateDisbursementRequest request)
        {
            var resp = await _client.PostAsync<DisbursementDto>("api/disbursement/payments", request);
            return resp.Data;
        }

        public async Task<DisbursementDto> ReversePaymentAsync(int id, string reason)
        {
            var resp = await _client.PostAsync<DisbursementDto>(
                "api/disbursement/payments/" + id + "/reverse",
                new ReverseDisbursementRequest { Reason = reason });
            return resp.Data;
        }

        public async Task<List<ExpenseCategoryDto>> GetExpenseCategoriesAsync()
        {
            var resp = await _client.GetAsync<List<ExpenseCategoryDto>>("api/disbursement/expense-categories");
            return resp.Data ?? new List<ExpenseCategoryDto>();
        }

        public async Task<PagedResult<ExpenseDto>> GetExpensesAsync(int page, int pageSize, string search = null, int? categoryId = null, string status = null)
        {
            string url = string.Format(
                "api/disbursement/expenses?page={0}&pageSize={1}&search={2}&status={3}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty),
                Uri.EscapeDataString(status ?? string.Empty));
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                url += "&categoryId=" + categoryId.Value;
            }
            var resp = await _client.GetAsync<PagedResult<ExpenseDto>>(url);
            return resp.Data ?? new PagedResult<ExpenseDto>();
        }

        public async Task<ExpenseDto> CreateExpenseAsync(CreateExpenseRequest request)
        {
            var resp = await _client.PostAsync<ExpenseDto>("api/disbursement/expenses", request);
            return resp.Data;
        }

        public async Task<ExpenseDto> ReverseExpenseAsync(int id, string reason)
        {
            var resp = await _client.PostAsync<ExpenseDto>(
                "api/disbursement/expenses/" + id + "/reverse",
                new ReverseDisbursementRequest { Reason = reason });
            return resp.Data;
        }

        public async Task<AttachmentDto> UploadAttachmentAsync(string filePath, string entityType = "Expense", int entityId = 0)
        {
            string url = string.Format(
                "api/disbursement/attachments?entityType={0}&entityId={1}",
                Uri.EscapeDataString(entityType),
                entityId);
            var resp = await _client.PostFileAsync<AttachmentDto>(url, filePath);
            return resp.Data;
        }

        public Task<byte[]> DownloadAttachmentAsync(int id)
        {
            return _client.GetBytesAsync("api/disbursement/attachments/" + id);
        }
    }
}
