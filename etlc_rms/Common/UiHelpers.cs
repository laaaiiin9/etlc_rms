using System;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace etlc_rms.Common
{
    public static class UiHelpers
    {
        private static readonly PropertyInfo DoubleBufferedProp =
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        public static bool ConfirmDestructiveAction(IWin32Window owner, string actionName, string recordName)
        {
            string message = string.Format(
                "Are you sure you want to {0} \"{1}\"?\n\nThis action may not be undone.",
                actionName,
                recordName);

            return MessageBox.Show(
                owner,
                message,
                "Confirm " + actionName,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        public static void ShowFriendlyError(IWin32Window owner, string message, string title = "Error")
        {
            MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ConfigureGridDefaults(DataGridView grid)
        {
            if (grid == null)
            {
                return;
            }

            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.EnableHeadersVisualStyles = false;
            grid.RowTemplate.Height = 40;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.BackgroundColor = Theme.Surface;
            grid.GridColor = Theme.Border;

            grid.DefaultCellStyle.BackColor = Theme.Surface;
            grid.DefaultCellStyle.ForeColor = Theme.Text;
            grid.DefaultCellStyle.SelectionBackColor = Theme.PrimaryTint;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
            grid.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 250, 250);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Theme.Text;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.PrimaryTint;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Theme.Text;

            grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 245, 246);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(248, 245, 246);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            if (DoubleBufferedProp != null)
            {
                DoubleBufferedProp.SetValue(grid, true, null);
            }
        }

        public static void AttachInlineStatusToggle<T>(
            DataGridView grid,
            string columnName,
            Func<T, bool> isActiveSelector,
            Func<T, string> nameSelector,
            Func<T, Task> onDeactivate,
            Func<T, Task> onActivate) where T : class
        {
            if (grid == null || grid.Columns.Contains(columnName)) return;

            var col = new DataGridViewButtonColumn
            {
                Name = columnName,
                HeaderText = "Action",
                FlatStyle = FlatStyle.Flat,
                Width = 105,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            grid.Columns.Add(col);

            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != columnName) return;
                var item = grid.Rows[e.RowIndex].Tag as T;
                if (item == null) return;
                bool active = isActiveSelector(item);
                e.Value = active ? "Deactivate" : "Activate";
                e.CellStyle.BackColor = active ? Theme.Danger : Theme.Success;
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.SelectionBackColor = active ? Theme.Danger : Theme.Success;
                e.CellStyle.SelectionForeColor = Color.White;
                e.FormattingApplied = true;
            };

            grid.CellClick += async (s, e) =>
            {
                if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != columnName) return;
                var item = grid.Rows[e.RowIndex].Tag as T;
                if (item == null) return;
                bool active = isActiveSelector(item);
                if (active)
                {
                    if (!ConfirmDestructiveAction(grid.FindForm(), "deactivate", nameSelector(item))) return;
                    await onDeactivate(item);
                }
                else
                {
                    await onActivate(item);
                }
            };
        }
    }
}
