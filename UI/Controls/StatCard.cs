using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Controls
{
    /// <summary>
    /// A KPI card for the dashboard showing a metric with icon accent strip.
    /// </summary>
    public class StatCard : UserControl
    {
        public string Title  { get; set; } = "Title";
        public string Value  { get; set; } = "0";
        public string SubText { get; set; } = "";
        public Color  AccentColor { get; set; } = AppTheme.Primary;
        public string IconText    { get; set; } = "★";

        public StatCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
            Size      = new Size(220, 120);
            BackColor = Color.Transparent;
            Cursor    = Cursors.Default;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var cardRect = new Rectangle(2, 2, Width - 4, Height - 4);

            // Card shadow
            using (var shadowPath = RoundedRect(new Rectangle(4, 6, Width - 6, Height - 4), 12))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(18, 0, 0, 0)))
                g.FillPath(shadowBrush, shadowPath);

            // Card body
            using (var path = RoundedRect(cardRect, 12))
            using (var brush = new SolidBrush(Color.White))
                g.FillPath(brush, path);

            // Left accent bar
            var accentRect = new Rectangle(cardRect.X, cardRect.Y, 5, cardRect.Height);
            using (var accentPath = RoundedLeft(accentRect, 12))
            using (var accentBrush = new SolidBrush(AccentColor))
                g.FillPath(accentBrush, accentPath);

            // Icon circle
            var iconSize = 44;
            var iconRect = new Rectangle(cardRect.Right - iconSize - 14, cardRect.Y + (cardRect.Height - iconSize) / 2, iconSize, iconSize);
            using (var iconBrush = new SolidBrush(Color.FromArgb(30, AccentColor.R, AccentColor.G, AccentColor.B)))
                g.FillEllipse(iconBrush, iconRect);
            using (var iconFont = new Font("Segoe UI", 16f, FontStyle.Regular))
            using (var iconForeground = new SolidBrush(AccentColor))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(IconText, iconFont, iconForeground, iconRect, sf);
            }

            // Content area
            var contentX    = cardRect.X + 18;
            var contentY    = cardRect.Y + 18;
            var contentW    = iconRect.X - contentX - 4;

            // Value
            using (var valFont  = new Font("Segoe UI", 24f, FontStyle.Bold))
            using (var valBrush = new SolidBrush(AppTheme.TextPrimary))
                g.DrawString(Value, valFont, valBrush, new RectangleF(contentX, contentY, contentW, 36));

            // Title
            using (var titleBrush = new SolidBrush(AppTheme.TextSecondary))
                g.DrawString(Title, AppTheme.FontCaption, titleBrush, new RectangleF(contentX, contentY + 38, contentW, 18));

            // Sub text
            if (!string.IsNullOrEmpty(SubText))
                using (var subBrush = new SolidBrush(AccentColor))
                    g.DrawString(SubText, AppTheme.FontCaption, subBrush, new RectangleF(contentX, contentY + 56, contentW, 16));
        }

        private static GraphicsPath RoundedRect(Rectangle b, int r)
        {
            int d = r * 2;
            var p = new GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath RoundedLeft(Rectangle b, int r)
        {
            int d = r * 2;
            var p = new GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddLine(b.Right, b.Y, b.Right, b.Bottom);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
