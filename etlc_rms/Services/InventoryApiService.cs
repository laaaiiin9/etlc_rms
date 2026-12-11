using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Inventory;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class InventoryApiService
    {
        private readonly ApiClient _client;

        public InventoryApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync(string search = null, bool activeOnly = false, bool includeArchived = false)
        {
            string url = string.Format(
                "api/inventory/categories?search={0}&activeOnly={1}&includeArchived={2}",
                Uri.EscapeDataString(search ?? string.Empty),
                activeOnly ? "true" : "false",
                includeArchived ? "true" : "false");
            var resp = await _client.GetAsync<List<CategoryDto>>(url);
            return resp.Data ?? new List<CategoryDto>();
        }

        public async Task<CategoryDto> CreateCategoryAsync(SaveCategoryRequest request)
        {
            var resp = await _client.PostAsync<CategoryDto>("api/inventory/categories", request);
            return resp.Data;
        }

        public async Task<CategoryDto> UpdateCategoryAsync(int id, SaveCategoryRequest request)
        {
            var resp = await _client.PutAsync<CategoryDto>("api/inventory/categories/" + id, request);
            return resp.Data;
        }

        public Task ArchiveCategoryAsync(int id)
        {
            return _client.DeleteAsync<object>("api/inventory/categories/" + id);
        }

        public Task RestoreCategoryAsync(int id)
        {
            return _client.PostAsync<object>("api/inventory/categories/" + id + "/restore", new { });
        }

        public async Task<PagedResult<ProductDto>> GetProductsAsync(
            int page,
            int pageSize,
            string search = null,
            int? categoryId = null,
            string stockFilter = null,
            bool activeOnly = false,
            bool includeArchived = false)
        {
            string url = string.Format(
                "api/inventory/products?page={0}&pageSize={1}&search={2}&stockFilter={3}&activeOnly={4}&includeArchived={5}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty),
                Uri.EscapeDataString(stockFilter ?? string.Empty),
                activeOnly ? "true" : "false",
                includeArchived ? "true" : "false");

            if (categoryId.HasValue && categoryId.Value != 0)
            {
                url += "&categoryId=" + categoryId.Value;
            }

            var resp = await _client.GetAsync<PagedResult<ProductDto>>(url);
            return resp.Data ?? new PagedResult<ProductDto>();
        }

        public async Task<ProductDto> CreateProductAsync(SaveProductRequest request)
        {
            var resp = await _client.PostAsync<ProductDto>("api/inventory/products", request);
            return resp.Data;
        }

        public async Task<ProductDto> UpdateProductAsync(int id, SaveProductRequest request)
        {
            var resp = await _client.PutAsync<ProductDto>("api/inventory/products/" + id, request);
            return resp.Data;
        }

        public Task ArchiveProductAsync(int id)
        {
            return _client.DeleteAsync<object>("api/inventory/products/" + id);
        }

        public Task RestoreProductAsync(int id)
        {
            return _client.PostAsync<object>("api/inventory/products/" + id + "/restore", new { });
        }

        public async Task<PagedResult<StockMovementDto>> GetMovementsAsync(int page, int pageSize, string search = null, int? productId = null)
        {
            string url = string.Format(
                "api/inventory/movements?page={0}&pageSize={1}&search={2}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty));
            if (productId.HasValue && productId.Value != 0)
            {
                url += "&productId=" + productId.Value;
            }
            var resp = await _client.GetAsync<PagedResult<StockMovementDto>>(url);
            return resp.Data ?? new PagedResult<StockMovementDto>();
        }

        public async Task<PagedResult<StockAdjustmentDto>> GetAdjustmentsAsync(int page, int pageSize, string status = null)
        {
            string url = string.Format(
                "api/inventory/adjustments?page={0}&pageSize={1}&status={2}",
                page,
                pageSize,
                Uri.EscapeDataString(status ?? string.Empty));
            var resp = await _client.GetAsync<PagedResult<StockAdjustmentDto>>(url);
            return resp.Data ?? new PagedResult<StockAdjustmentDto>();
        }

        public async Task<StockAdjustmentDto> CreateAdjustmentAsync(CreateStockAdjustmentRequest request)
        {
            var resp = await _client.PostAsync<StockAdjustmentDto>("api/inventory/adjustments", request);
            return resp.Data;
        }

        public async Task<StockAdjustmentDto> ApproveAdjustmentAsync(int id)
        {
            var resp = await _client.PostAsync<StockAdjustmentDto>("api/inventory/adjustments/" + id + "/approve", new { });
            return resp.Data;
        }

        public async Task<StockAdjustmentDto> RejectAdjustmentAsync(int id, string reason)
        {
            var resp = await _client.PostAsync<StockAdjustmentDto>(
                "api/inventory/adjustments/" + id + "/reject",
                new RejectAdjustmentRequest { Reason = reason });
            return resp.Data;
        }
    }
}
