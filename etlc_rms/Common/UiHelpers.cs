using System.Reflection;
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

            if (DoubleBufferedProp != null)
            {
                DoubleBufferedProp.SetValue(grid, true, null);
            }
        }
    }
}
