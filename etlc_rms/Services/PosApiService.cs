using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Pos;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class PosApiService
    {
        private readonly ApiClient _client;

        public PosApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<CashierShiftDto> GetCurrentOpenShiftAsync()
        {
            var resp = await _client.GetAsync<CashierShiftDto>("api/pos/shifts/current");
            return resp.Data;
        }

        public async Task<CashierShiftDto> OpenShiftAsync(decimal openingCash, string notes = null)
        {
            var resp = await _client.PostAsync<CashierShiftDto>(
                "api/pos/shifts/open",
                new OpenShiftRequest { OpeningCash = openingCash, Notes = notes });
            return resp.Data;
        }

        public async Task<CashierShiftDto> CloseShiftAsync(int shiftId, decimal countedCash, string notes = null)
        {
            var resp = await _client.PostAsync<CashierShiftDto>(
                "api/pos/shifts/" + shiftId + "/close",
                new CloseShiftRequest { CountedCash = countedCash, Notes = notes });
            return resp.Data;
        }

        public async Task<PagedResult<SaleDto>> GetSalesAsync(int page, int pageSize, string search = null)
        {
            string url = string.Format(
                "api/pos/sales?page={0}&pageSize={1}&search={2}",
                page,
                pageSize,
                Uri.EscapeDataString(search ?? string.Empty));
            var resp = await _client.GetAsync<PagedResult<SaleDto>>(url);
            return resp.Data ?? new PagedResult<SaleDto>();
        }

        public async Task<SaleDto> CheckoutAsync(CheckoutRequest request)
        {
            var resp = await _client.PostAsync<SaleDto>("api/pos/sales", request);
            return resp.Data;
        }

        public async Task<SaleDto> VoidSaleAsync(int saleId, VoidSaleRequest request)
        {
            var resp = await _client.PostAsync<SaleDto>("api/pos/sales/" + saleId + "/void", request);
            return resp.Data;
        }

        public async Task<List<HeldSaleDto>> GetHeldSalesAsync()
        {
            var resp = await _client.GetAsync<List<HeldSaleDto>>("api/pos/held-sales");
            return resp.Data ?? new List<HeldSaleDto>();
        }

        public async Task<HeldSaleDto> HoldSaleAsync(HoldSaleRequest request)
        {
            var resp = await _client.PostAsync<HeldSaleDto>("api/pos/held-sales", request);
            return resp.Data;
        }

        public Task DiscardHeldSaleAsync(int id)
        {
            return _client.DeleteAsync<object>("api/pos/held-sales/" + id);
        }
    }
}
