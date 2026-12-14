using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Dashboard
{
    public partial class DashboardView : UserControl, IModuleView
    {
        private ReportsApiService _reportsService;
        private Action<string, ToastTone> _showToast;

        public DashboardView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvLowStock);
            UiHelpers.ConfigureGridDefaults(dgvRecentSales);
        }

        public string PageTitle
        {
            get { return "Dashboard"; }
        }

        public void Initialize(ReportsApiService reportsService, Action<string, ToastTone> showToast)
        {
            _reportsService = reportsService;
            _showToast = showToast;
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _reportsService == null) return;

            loadingOverlay.ShowLoading("Loading dashboard...");
            try
            {
                var data = await _reportsService.GetDashboardAsync();

                kpiTodaySales.ValueText = "₱" + data.TodaySales.ToString("N2");
                kpiTodaySales.ChangeText = data.TodayTransactions + " transactions today";

                kpiMonthSales.ValueText = "₱" + data.MonthSales.ToString("N2");
                kpiMonthSales.ChangeText = "Expenses: ₱" + data.MonthExpensesTotal.ToString("N2");

                kpiLowStock.ValueText = (data.LowStockCount + data.OutOfStockCount).ToString("N0");
                kpiLowStock.ChangeText = data.OutOfStockCount + " out of stock, " + data.LowStockCount + " low";

                kpiPayables.ValueText = "₱" + data.UnpaidPayablesTotal.ToString("N2");
                kpiPayables.ChangeText = data.PendingApprovalsCount + " pending approvals";

                var series = chartSales.Series["Revenue"];
                series.Points.Clear();
                foreach (var pt in data.Last7DaysSales)
                {
                    series.Points.AddXY(pt.DateLabel, (double)pt.TotalSales);
                }

                dgvLowStock.Rows.Clear();
                foreach (var item in data.LowStockItems)
                {
                    int idx = dgvLowStock.Rows.Add(
                        item.ProductName,
                        item.SectionName,
                        item.QuantityOnHand.ToString("N0") + " / " + item.ReorderLevel.ToString("N0"),
                        item.StockStatus);
                    var cell = dgvLowStock.Rows[idx].Cells[3];
                    cell.Style.ForeColor = item.StockStatus == "Out of Stock" ? Theme.Danger : Theme.Warning;
                    cell.Style.Font = new Font(dgvLowStock.Font, FontStyle.Bold);
                }

                dgvRecentSales.Rows.Clear();
                foreach (var sale in data.RecentSales)
                {
                    dgvRecentSales.Rows.Add(
                        sale.ReceiptNumber,
                        sale.SaleDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                        sale.CustomerName,
                        "₱" + sale.TotalAmount.ToString("N2"),
                        sale.Status);
                }
            }
            catch (ApiException ex)
            {
                if (_showToast != null) _showToast(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }
    }
}
