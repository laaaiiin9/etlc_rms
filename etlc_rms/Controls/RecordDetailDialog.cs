using System;
using System.Collections.Generic;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    public partial class RecordDetailDialog : Form
    {
        public RecordDetailDialog()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvFields);
        }

        public void Initialize(string title, string subtitle, IEnumerable<KeyValuePair<string, string>> fields, string extraDetails = null)
        {
            Text = title;
            lblTitle.Text = title;
            lblSubtitle.Text = subtitle ?? string.Empty;

            dgvFields.Rows.Clear();
            if (fields != null)
            {
                foreach (var kv in fields)
                {
                    dgvFields.Rows.Add(kv.Key, kv.Value ?? string.Empty);
                }
            }

            if (!string.IsNullOrWhiteSpace(extraDetails))
            {
                txtExtra.Text = extraDetails;
                txtExtra.Visible = true;
            }
            else
            {
                txtExtra.Visible = false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
