using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Crm;
using etlc_rms.contracts.Inventory;
using etlc_rms.contracts.Pos;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;
using Newtonsoft.Json;

namespace etlc_rms.Views.Pos
{
    public partial class PosView : UserControl, IModuleView
    {
        private PosApiService _posService;
        private InventoryApiService _inventoryService;
        private CrmApiService _crmService;
        private Session _session;
        private Action<string, ToastTone> _showToast;

        private CashierShiftDto _currentShift;
        private List<ProductDto> _catalog = new List<ProductDto>();
        private List<CustomerDto> _customers = new List<CustomerDto>();
        private readonly List<CartItem> _cart = new List<CartItem>();
        private int? _resumedHeldSaleId;
        private string _pendingIdempotencyKey;

        public PosView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvProducts);
            UiHelpers.ConfigureGridDefaults(dgvCart);
        }

        public string PageTitle
        {
            get { return "Point of Sale"; }
        }

        public void Initialize(
            PosApiService posService,
            InventoryApiService inventoryService,
            CrmApiService crmService,
            Session session,
            Action<string, ToastTone> showToast)
        {
            _posService = posService;
            _inventoryService = inventoryService;
            _crmService = crmService;
            _session = session;
            _showToast = showToast;
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _posService == null) return;

            loadingOverlay.ShowLoading("Loading POS...");
            try
            {
                await RefreshShiftAsync();
                await LoadProductsAsync(string.Empty);
                await LoadCustomersAsync();
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2)
            {
                searchProducts.FocusSearch();
                return true;
            }
            if (keyData == Keys.F4)
            {
                cmbCustomer.Focus();
                return true;
            }
            if (keyData == Keys.F8)
            {
                btnHold.PerformClick();
                return true;
            }
            if (keyData == Keys.F9)
            {
                btnPay.PerformClick();
                return true;
            }
            if (keyData == Keys.Delete && dgvCart.Focused)
            {
                RemoveSelectedCartLine();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async Task RefreshShiftAsync()
        {
            _currentShift = await _posService.GetCurrentOpenShiftAsync();
            bool hasOpenShift = _currentShift != null;

            if (hasOpenShift)
            {
                badgeShift.SetStatus("Shift " + _currentShift.ShiftNumber, StatusBadgeTone.Success);
                lblExpectedCash.Text = "Expected Cash: ₱" + _currentShift.ExpectedCash.ToString("N2");
                btnShiftAction.Text = "Close Shift";
                btnShiftAction.Variant = RmsButtonVariant.Secondary;
            }
            else
            {
                badgeShift.SetStatus("No Open Shift", StatusBadgeTone.Warning);
                lblExpectedCash.Text = "Open a shift before selling.";
                btnShiftAction.Text = "Open Shift";
                btnShiftAction.Variant = RmsButtonVariant.Primary;
            }

            btnPay.Enabled = hasOpenShift && _cart.Count > 0;
            btnHold.Enabled = hasOpenShift && _cart.Count > 0;
        }

        private async Task LoadProductsAsync(string search)
        {
            var result = await _inventoryService.GetProductsAsync(1, 100, search, null, null, true);
            _catalog = result.Items ?? new List<ProductDto>();

            dgvProducts.Rows.Clear();
            foreach (var p in _catalog)
            {
                int idx = dgvProducts.Rows.Add(
                    p.ProductCode,
                    p.Name,
                    p.SellingPrice.ToString("N2"),
                    p.QuantityOnHand.ToString("N0"));
                dgvProducts.Rows[idx].Tag = p;
            }
        }

        private async Task LoadCustomersAsync()
        {
            var result = await _crmService.GetCustomersAsync(1, 100, null, true);
            _customers = new List<CustomerDto>
            {
                new CustomerDto { Id = 0, FirstName = "Walk-in", LastName = "Customer" }
            };
            _customers.AddRange(result.Items);

            cmbCustomer.DataSource = null;
            cmbCustomer.DataSource = _customers;
            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "Id";
            cmbCustomer.SelectedIndex = 0;
        }

        private void AddProductToCart(ProductDto product)
        {
            if (product == null) return;
            if (product.QuantityOnHand <= 0)
            {
                Notify(product.Name + " is out of stock.", ToastTone.Warning);
                return;
            }

            var existing = _cart.FirstOrDefault(c => c.ProductId == product.Id);
            if (existing != null)
            {
                if (existing.Quantity + 1 > product.QuantityOnHand)
                {
                    Notify("Not enough stock for " + product.Name + ".", ToastTone.Warning);
                    return;
                }
                existing.Quantity += 1;
            }
            else
            {
                _cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.SellingPrice,
                    Quantity = 1,
                    MaxStock = product.QuantityOnHand
                });
            }

            _pendingIdempotencyKey = null;
            RefreshCartGrid();
        }

        private void RefreshCartGrid()
        {
            dgvCart.Rows.Clear();
            decimal subtotal = 0m;

            foreach (var item in _cart)
            {
                decimal lineTotal = decimal.Round(item.UnitPrice * item.Quantity, 2);
                subtotal += lineTotal;
                int idx = dgvCart.Rows.Add(
                    item.ProductName,
                    item.Quantity.ToString("N0"),
                    item.UnitPrice.ToString("N2"),
                    lineTotal.ToString("N2"),
                    "-",
                    "+",
                    "Remove");
                dgvCart.Rows[idx].Tag = item;
            }

            lblSubtotalValue.Text = "₱" + subtotal.ToString("N2");
            lblTotalValue.Text = "₱" + subtotal.ToString("N2");

            bool hasShift = _currentShift != null;
            btnPay.Enabled = hasShift && _cart.Count > 0;
            btnHold.Enabled = hasShift && _cart.Count > 0;
        }

        private void RemoveSelectedCartLine()
        {
            if (dgvCart.SelectedRows.Count == 0) return;
            var item = dgvCart.SelectedRows[0].Tag as CartItem;
            if (item != null)
            {
                _cart.Remove(item);
                _pendingIdempotencyKey = null;
                RefreshCartGrid();
            }
        }

        private async void searchProducts_SearchChanged(object sender, string text)
        {
            if (_inventoryService == null) return;
            try { await LoadProductsAsync(text); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            AddProductToCart(dgvProducts.Rows[e.RowIndex].Tag as ProductDto);
        }

        private void btnAddSelected_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;
            AddProductToCart(dgvProducts.SelectedRows[0].Tag as ProductDto);
        }

        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var item = dgvCart.Rows[e.RowIndex].Tag as CartItem;
            if (item == null) return;

            var colName = dgvCart.Columns[e.ColumnIndex].Name;
            if (colName == "colCartPlus")
            {
                if (item.Quantity + 1 > item.MaxStock)
                {
                    Notify("Not enough stock for " + item.ProductName + ".", ToastTone.Warning);
                    return;
                }
                item.Quantity += 1;
                _pendingIdempotencyKey = null;
                RefreshCartGrid();
            }
            else if (colName == "colCartMinus")
            {
                if (item.Quantity > 1) item.Quantity -= 1;
                else _cart.Remove(item);
                _pendingIdempotencyKey = null;
                RefreshCartGrid();
            }
            else if (colName == "colCartRemove")
            {
                _cart.Remove(item);
                _pendingIdempotencyKey = null;
                RefreshCartGrid();
            }
        }

        private async void btnShiftAction_Click(object sender, EventArgs e)
        {
            if (_currentShift == null)
            {
                decimal? opening = PromptCashAmount("Open Shift", "Enter starting cash drawer amount:");
                if (!opening.HasValue) return;

                try
                {
                    await _posService.OpenShiftAsync(opening.Value);
                    Notify("Cashier shift opened.", ToastTone.Success);
                    await RefreshShiftAsync();
                }
                catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
            }
            else
            {
                decimal? counted = PromptCashAmount(
                    "Close Shift",
                    string.Format("Expected cash: ₱{0:N2}\nEnter counted cash in drawer:", _currentShift.ExpectedCash));
                if (!counted.HasValue) return;

                try
                {
                    var closed = await _posService.CloseShiftAsync(_currentShift.Id, counted.Value);
                    string varianceText = closed.CashVariance.HasValue ? closed.CashVariance.Value.ToString("N2") : "0.00";
                    Notify("Shift closed. Cash variance: ₱" + varianceText, ToastTone.Info);
                    await RefreshShiftAsync();
                }
                catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
            }
        }

        private async void btnHold_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0 || _currentShift == null) return;
            try
            {
                var customer = cmbCustomer.SelectedItem as CustomerDto;
                int? customerId = customer != null && customer.Id != 0 ? (int?)customer.Id : null;
                var held = await _posService.HoldSaleAsync(new HoldSaleRequest
                {
                    CustomerId = customerId,
                    CartJson = JsonConvert.SerializeObject(_cart),
                    Notes = "Held from POS"
                });
                _cart.Clear();
                _resumedHeldSaleId = null;
                RefreshCartGrid();
                Notify("Sale held as " + held.ReferenceCode + ".", ToastTone.Info);
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnPay_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0 || _currentShift == null) return;

            decimal estimatedTotal = _cart.Sum(c => decimal.Round(c.UnitPrice * c.Quantity, 2));
            using (var payDlg = new PaymentDialog())
            {
                payDlg.Initialize(estimatedTotal);
                if (payDlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                if (string.IsNullOrEmpty(_pendingIdempotencyKey))
                {
                    _pendingIdempotencyKey = Guid.NewGuid().ToString("N");
                }

                var customer = cmbCustomer.SelectedItem as CustomerDto;
                int? customerId = customer != null && customer.Id != 0 ? (int?)customer.Id : null;

                if (payDlg.IsInstallment)
                {
                    if (!customerId.HasValue)
                    {
                        Notify("Please select a registered customer for a Monthly Installment order.", ToastTone.Warning);
                        cmbCustomer.Focus();
                        return;
                    }

                    btnPay.Enabled = false;
                    loadingOverlay.ShowLoading("Creating installment plan and warranty...");
                    try
                    {
                        string itemsDesc = string.Join(", ", _cart.Select(i => i.Quantity > 1 ? (i.Quantity.ToString("0") + "x " + i.ProductName) : i.ProductName));
                        var plan = await _crmService.CreateInstallmentPlanAsync(new CreateInstallmentPlanRequest
                        {
                            CustomerId = customerId.Value,
                            ProductDescription = itemsDesc,
                            TotalAmount = estimatedTotal,
                            DownPayment = payDlg.DownPayment,
                            InterestRatePercent = payDlg.InterestRatePercent,
                            TermMonths = payDlg.TermMonths,
                            StartDateUtc = DateTime.UtcNow,
                            Notes = "Created from POS Monthly Installment checkout"
                        });

                        int idx = 1;
                        foreach (var item in _cart)
                        {
                            string sn = _cart.Count > 1 ? (payDlg.SerialNumber + "-" + idx) : payDlg.SerialNumber;
                            await _crmService.CreateWarrantyAsync(new CreateWarrantyRecordRequest
                            {
                                CustomerId = customerId.Value,
                                ProductId = item.ProductId,
                                SerialNumber = sn,
                                PurchaseDateUtc = DateTime.UtcNow,
                                WarrantyMonths = payDlg.WarrantyMonths
                            });
                            idx++;
                        }

                        _cart.Clear();
                        _resumedHeldSaleId = null;
                        _pendingIdempotencyKey = null;
                        RefreshCartGrid();

                        Notify(string.Format("Installment {0} & Warranty created! Monthly: ₱{1:N2} ({2} mos). View in Warranties & Installments.",
                            plan.PlanNumber, plan.MonthlyAmortization, plan.TermMonths), ToastTone.Success);
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                    finally
                    {
                        loadingOverlay.HideLoading();
                        btnPay.Enabled = _currentShift != null && _cart.Count > 0;
                    }
                    return;
                }

                var request = new CheckoutRequest
                {
                    IdempotencyKey = _pendingIdempotencyKey,
                    CustomerId = customerId,
                    HeldSaleId = _resumedHeldSaleId,
                    Lines = _cart.Select(c => new CheckoutLineRequest { ProductId = c.ProductId, Quantity = c.Quantity }).ToList(),
                    Payments = payDlg.Payments
                };

                btnPay.Enabled = false;
                loadingOverlay.ShowLoading("Completing sale...");
                try
                {
                    var sale = await _posService.CheckoutAsync(request);
                    _cart.Clear();
                    _resumedHeldSaleId = null;
                    _pendingIdempotencyKey = null;
                    RefreshCartGrid();
                    await RefreshShiftAsync();
                    await LoadProductsAsync(searchProducts.SearchText);

                    Notify("Sale " + sale.ReceiptNumber + " completed.", ToastTone.Success);
                    using (var receiptDlg = new ReceiptPreviewDialog())
                    {
                        receiptDlg.Initialize(sale);
                        receiptDlg.ShowDialog(this);
                    }
                }
                catch (ApiException ex)
                {
                    Notify(ex.Message, ToastTone.Error);
                }
                finally
                {
                    loadingOverlay.HideLoading();
                    btnPay.Enabled = _currentShift != null && _cart.Count > 0;
                }
            }
        }

        private decimal? PromptCashAmount(string title, string message)
        {
            using (var prompt = new InputPromptDialog())
            {
                prompt.ConfigureNumberPrompt(title, message, 0m, 99999999m, false, string.Empty, "Confirm");
                return prompt.ShowDialog(this) == DialogResult.OK ? (decimal?)prompt.NumericValue : null;
            }
        }

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null) _showToast(message, tone);
        }

        private sealed class CartItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Quantity { get; set; }
            public decimal MaxStock { get; set; }
        }
    }
}
