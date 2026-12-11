using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    public class RmsTabControl : TabControl
    {
        private int _hoveredTabIndex = -1;
        private int _pressedTabIndex = -1;

        public RmsTabControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            DrawMode = TabDrawMode.OwnerDrawFixed;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(154, 38);
            Padding = new Point(16, 6);
            Font = new Font(Theme.FontFamilyName, Theme.BodySize, FontStyle.Regular);
        }

        [Category("ETLC RMS")]
        [Description("Corner radius of tab buttons.")]
        [DefaultValue(6)]
        public int TabCornerRadius { get; set; } = 6;

        private int HitTestTab(Point pt)
        {
            for (int i = 0; i < TabCount; i++)
            {
                if (GetTabRect(i).Contains(pt))
                {
                    return i;
                }
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = HitTestTab(e.Location);
            if (idx != _hoveredTabIndex)
            {
                _hoveredTabIndex = idx;
                Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredTabIndex != -1 || _pressedTabIndex != -1)
            {
                _hoveredTabIndex = -1;
                _pressedTabIndex = -1;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                int idx = HitTestTab(e.Location);
                if (idx != _pressedTabIndex)
                {
                    _pressedTabIndex = idx;
                    Invalidate();
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_pressedTabIndex != -1)
            {
                _pressedTabIndex = -1;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = Parent != null ? Parent.BackColor : Theme.Background;
            using (var bgBrush = new SolidBrush(bg))
            {
                g.FillRectangle(bgBrush, ClientRectangle);
            }

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle tabRect = GetTabRect(i);
                Rectangle pillRect = new Rectangle(tabRect.X + 2, tabRect.Y + 2, tabRect.Width - 6, tabRect.Height - 4);
                if (pillRect.Width <= 0 || pillRect.Height <= 0)
                {
                    continue;
                }

                bool isSelected = (i == SelectedIndex);
                bool isHovered = (i == _hoveredTabIndex);
                bool isPressed = (i == _pressedTabIndex);

                Color fillColor;
                Color borderColor;
                Color textColor;

                if (isSelected)
                {
                    fillColor = isPressed ? Theme.PrimaryDark : (isHovered ? Theme.PrimaryHover : Theme.Primary);
                    borderColor = fillColor;
                    textColor = Color.White;
                }
                else if (isPressed)
                {
                    fillColor = Color.FromArgb(214, 186, 191);
                    borderColor = Theme.Primary;
                    textColor = Color.FromArgb(43, 33, 37);
                }
                else if (isHovered)
                {
                    fillColor = Color.FromArgb(228, 208, 212);
                    borderColor = Color.FromArgb(186, 148, 155);
                    textColor = Color.FromArgb(43, 33, 37);
                }
                else
                {
                    fillColor = Color.FromArgb(239, 230, 232);
                    borderColor = Theme.Border;
                    textColor = Color.FromArgb(55, 42, 47);
                }

                using (var path = Theme.CreateRoundedRectPath(pillRect, TabCornerRadius))
                using (var fillBrush = new SolidBrush(fillColor))
                using (var borderPen = new Pen(borderColor, 1F))
                {
                    g.FillPath(fillBrush, path);
                    g.DrawPath(borderPen, path);
                }

                using (var tabFont = new Font(Font.FontFamily, Font.Size, isSelected ? FontStyle.Bold : FontStyle.Regular))
                {
                    TextRenderer.DrawText(
                        g,
                        TabPages[i].Text,
                        tabFont,
                        pillRect,
                        textColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }
    }
}
