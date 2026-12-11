using System.Drawing;
using System.Drawing.Drawing2D;

namespace etlc_rms.Common
{
    public static class Theme
    {
        // Brand & Surface Colors
        public static readonly Color Primary = Color.FromArgb(123, 30, 43);        // #7B1E2B
        public static readonly Color PrimaryDark = Color.FromArgb(92, 18, 29);     // #5C121D
        public static readonly Color PrimaryHover = Color.FromArgb(150, 45, 58);   // #962D3A
        public static readonly Color Sidebar = Color.FromArgb(74, 15, 24);         // #4A0F18
        public static readonly Color SidebarHover = Color.FromArgb(100, 24, 36);   // #641824
        public static readonly Color PrimaryTint = Color.FromArgb(246, 228, 230);  // #F6E4E6
        public static readonly Color Background = Color.FromArgb(247, 245, 245);   // #F7F5F5
        public static readonly Color Surface = Color.FromArgb(255, 255, 255);      // #FFFFFF
        public static readonly Color Border = Color.FromArgb(229, 222, 223);       // #E5DEDF
        public static readonly Color Text = Color.FromArgb(43, 33, 37);            // #2B2125
        public static readonly Color TextMuted = Color.FromArgb(111, 99, 102);     // #6F6366

        // Semantic Colors
        public static readonly Color Success = Color.FromArgb(30, 123, 74);        // #1E7B4A
        public static readonly Color SuccessTint = Color.FromArgb(232, 246, 238);
        public static readonly Color Warning = Color.FromArgb(168, 98, 0);         // #A86200
        public static readonly Color WarningTint = Color.FromArgb(253, 243, 226);
        public static readonly Color Danger = Color.FromArgb(192, 57, 43);         // #C0392B
        public static readonly Color DangerHover = Color.FromArgb(169, 46, 34);
        public static readonly Color DangerDark = Color.FromArgb(146, 38, 28);
        public static readonly Color DangerTint = Color.FromArgb(252, 234, 232);
        public static readonly Color Info = Color.FromArgb(31, 95, 153);           // #1F5F99
        public static readonly Color InfoTint = Color.FromArgb(232, 242, 251);
        public static readonly Color NeutralTint = Color.FromArgb(240, 237, 238);

        // Typography
        public const string FontFamilyName = "Segoe UI";
        public const string IconFontFamilyName = "Segoe MDL2 Assets";
        public const float PageTitleSize = 18F;
        public const float SectionTitleSize = 12F;
        public const float BodySize = 10F;
        public const float CaptionSize = 9F;

        // Spacing & Geometry (8 px grid)
        public const int GridUnit = 8;
        public const int PagePadding = 24;
        public const int CardPadding = 16;
        public const int CornerRadius = 8;
        public const int SidebarExpandedWidth = 240;
        public const int SidebarCollapsedWidth = 64;

        public static GraphicsPath CreateRoundedRectPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return path;
            }

            int diameter = radius * 2;
            if (diameter > bounds.Width)
            {
                diameter = bounds.Width;
            }
            if (diameter > bounds.Height)
            {
                diameter = bounds.Height;
            }

            if (diameter <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
            path.AddArc(arc, 180, 90);

            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}
