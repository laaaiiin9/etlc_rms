using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    [DefaultEvent("Click")]
    public class SidebarButton : Control
    {
        private string _iconGlyph = "\uE80F";
        private bool _isActive;
        private bool _isCollapsed;
        private bool _isHovered;
        private readonly ToolTip _toolTip;

        public SidebarButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable |
                ControlStyles.UserPaint,
                true);

            Size = new Size(Theme.SidebarExpandedWidth, 44);
            BackColor = Theme.Sidebar;
            ForeColor = Color.White;
            Font = new Font(Theme.FontFamilyName, Theme.BodySize, FontStyle.Regular);
            Cursor = Cursors.Hand;
            TabStop = true;

            _toolTip = new ToolTip();
        }

        [Category("ETLC RMS")]
        [Description("Segoe MDL2 Assets glyph shown on the left.")]
        [DefaultValue("\uE80F")]
        public string IconGlyph
        {
            get { return _iconGlyph; }
            set
            {
                _iconGlyph = value ?? string.Empty;
                Invalidate();
            }
        }

        [Category("ETLC RMS")]
        [Description("Indicates whether this sidebar item is the active module.")]
        [DefaultValue(false)]
        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                if (_isActive != value)
                {
                    _isActive = value;
                    Invalidate();
                }
            }
        }

        [Category("ETLC RMS")]
        [Description("When true, hides label text and shows only the icon with a tooltip.")]
        [DefaultValue(false)]
        public bool IsCollapsed
        {
            get { return _isCollapsed; }
            set
            {
                if (_isCollapsed != value)
                {
                    _isCollapsed = value;
                    UpdateTooltip();
                    Invalidate();
                }
            }
        }

        public override string Text
        {
            get { return base.Text; }
            set
            {
                base.Text = value;
                AccessibleName = value;
                UpdateTooltip();
                Invalidate();
            }
        }

        private void UpdateTooltip()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            _toolTip.SetToolTip(this, _isCollapsed ? Text : string.Empty);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = _isActive
                ? Theme.Primary
                : (_isHovered ? Theme.SidebarHover : Theme.Sidebar);

            using (var bgBrush = new SolidBrush(bg))
            {
                g.FillRectangle(bgBrush, ClientRectangle);
            }

            if (_isActive)
            {
                var accentRect = new Rectangle(0, 6, 4, Height - 12);
                using (var accentBrush = new SolidBrush(Theme.PrimaryTint))
                {
                    g.FillRectangle(accentBrush, accentRect);
                }
            }

            Color fg = _isActive ? Color.White : Color.FromArgb(240, 230, 232);

            using (var iconFont = new Font(Theme.IconFontFamilyName, 14F, FontStyle.Regular))
            {
                var iconRect = _isCollapsed
                    ? new Rectangle(0, 0, Width, Height)
                    : new Rectangle(16, 0, 28, Height);

                TextRenderer.DrawText(
                    g,
                    _iconGlyph,
                    iconFont,
                    iconRect,
                    fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            if (!_isCollapsed)
            {
                var textRect = new Rectangle(52, 0, Width - 60, Height);
                using (var labelFont = new Font(Font.FontFamily, Font.Size, _isActive ? FontStyle.Bold : FontStyle.Regular))
                {
                    TextRenderer.DrawText(
                        g,
                        Text,
                        labelFont,
                        textRect,
                        fg,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }

            if (Focused && ShowFocusCues)
            {
                var focusRect = new Rectangle(2, 2, Width - 5, Height - 5);
                using (var focusPen = new Pen(Theme.PrimaryTint, 1F))
                {
                    focusPen.DashStyle = DashStyle.Dot;
                    g.DrawRectangle(focusPen, focusRect);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _toolTip.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
