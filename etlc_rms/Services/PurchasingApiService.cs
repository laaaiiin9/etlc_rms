using System;
using System.Threading.Tasks;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Purchasing;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class PurchasingApiService
    {
        private readonly ApiClient _client;

        public PurchasingApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<PagedResult<PurchaseOrderDto>> GetOrdersAsync(int page, int pageSize, string search = null, string status = null)
        {
            string url = string.Format(
                "api/purchasing/orders?page={0}&pageSize={1}&search={2}&status={3}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty),
                Uri.EscapeDataString(status ?? string.Empty));
            var resp = await _client.GetAsync<PagedResult<PurchaseOrderDto>>(url);
            return resp.Data ?? new PagedResult<PurchaseOrderDto>();
        }

        public async Task<PurchaseOrderDto> CreateOrderAsync(SavePurchaseOrderRequest request)
        {
            var resp = await _client.PostAsync<PurchaseOrderDto>("api/purchasing/orders", request);
            return resp.Data;
        }

        public async Task<PurchaseOrderDto> SubmitOrderAsync(int id)
        {
            var resp = await _client.PostAsync<PurchaseOrderDto>("api/purchasing/orders/" + id + "/submit", new { });
            return resp.Data;
        }

        public async Task<PurchaseOrderDto> ApproveOrderAsync(int id)
        {
            var resp = await _client.PostAsync<PurchaseOrderDto>("api/purchasing/orders/" + id + "/approve", new { });
            return resp.Data;
        }

        public async Task<PurchaseOrderDto> RejectOrderAsync(int id, string reason)
        {
            var resp = await _client.PostAsync<PurchaseOrderDto>(
                "api/purchasing/orders/" + id + "/reject",
                new RejectPurchaseOrderRequest { Reason = reason });
            return resp.Data;
        }

        public async Task<PurchaseOrderDto> MarkSentAsync(int id)
        {
            var resp = await _client.PostAsync<PurchaseOrderDto>("api/purchasing/orders/" + id + "/mark-sent", new { });
            return resp.Data;
        }

        public async Task<PurchaseOrderDto> CancelOrderAsync(int id)
        {
            var resp = await _client.PostAsync<PurchaseOrderDto>("api/purchasing/orders/" + id + "/cancel", new { });
            return resp.Data;
        }

        public Task<byte[]> DownloadOrderPdfAsync(int id)
        {
            return _client.GetBytesAsync("api/purchasing/orders/" + id + "/pdf");
        }

        public async Task<PagedResult<GoodsReceiptDto>> GetReceiptsAsync(int page, int pageSize)
        {
            string url = string.Format("api/purchasing/receipts?page={0}&pageSize={1}", page, pageSize);
            var resp = await _client.GetAsync<PagedResult<GoodsReceiptDto>>(url);
            return resp.Data ?? new PagedResult<GoodsReceiptDto>();
        }

        public async Task<GoodsReceiptDto> CreateReceiptAsync(CreateGoodsReceiptRequest request)
        {
            var resp = await _client.PostAsync<GoodsReceiptDto>("api/purchasing/receipts", request);
            return resp.Data;
        }
    }
}
