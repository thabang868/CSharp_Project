using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Controls
{
    public enum ButtonVariant { Primary, Success, Danger, Warning, Secondary, Ghost, Azure }

    /// <summary>
    /// Fully owner-drawn rounded button with hover/press animations.
    /// </summary>
    public class ModernButton : Button
    {
        private bool _isHovered;
        private bool _isPressed;

        public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;
        public int           CornerRadius { get; set; } = 8;
        public bool          ShowShadow   { get; set; } = true;

        public ModernButton()
        {
            FlatStyle   = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor   = AppTheme.Primary;
            ForeColor   = Color.White;
            Font        = AppTheme.FontButton;
            Cursor      = Cursors.Hand;
            Size        = new Size(130, 40);
            UseVisualStyleBackColor = false;
        }

        protected override void OnMouseEnter(EventArgs e) { _isHovered = true;  Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _isPressed = true;  Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e)   { _isPressed = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode     = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var rect = new Rectangle(0, 0, Width, Height);

            // Shadow
            if (ShowShadow && !_isPressed)
            {
                var shadowRect = new Rectangle(2, 3, Width - 4, Height - 2);
                using (var shadowPath = RoundedRect(shadowRect, CornerRadius))
                using (var sb = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
                    e.Graphics.FillPath(sb, shadowPath);
            }

            // Background
            var bgColor = GetBackColor();
            if (_isPressed) bgColor = ControlPaint.Dark(bgColor, 0.1f);

            using (var path = RoundedRect(rect, CornerRadius))
            using (var brush = new SolidBrush(bgColor))
            {
                e.Graphics.FillPath(brush, path);

                // Subtle inner highlight
                if (!_isPressed)
                {
                    var hlRect = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2);
                    using (var hlPath = RoundedRect(hlRect, CornerRadius))
                    using (var hlBrush = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
                        e.Graphics.FillPath(hlBrush, hlPath);
                }
            }

            // Text
            var textColor = Variant == ButtonVariant.Ghost ? AppTheme.Primary : Color.White;
            var sf = new StringFormat
            {
                Alignment     = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            e.Graphics.DrawString(Text, Font, new SolidBrush(textColor), rect, sf);
        }

        private Color GetBackColor()
        {
            if (!Enabled) return Color.FromArgb(200, 200, 200);
            return Variant switch
            {
                ButtonVariant.Primary   => _isHovered ? AppTheme.PrimaryHover : AppTheme.Primary,
                ButtonVariant.Success   => _isHovered ? Color.FromArgb(21, 128, 61) : AppTheme.Success,
                ButtonVariant.Danger    => _isHovered ? Color.FromArgb(185, 28, 28) : AppTheme.Danger,
                ButtonVariant.Warning   => _isHovered ? Color.FromArgb(180, 83, 9)  : AppTheme.Warning,
                ButtonVariant.Secondary => _isHovered ? AppTheme.BorderColor : AppTheme.ContentBg,
                ButtonVariant.Ghost     => _isHovered ? AppTheme.PrimaryLight : Color.Transparent,
                ButtonVariant.Azure     => _isHovered ? Color.FromArgb(0, 100, 180) : Color.FromArgb(0, 120, 212),
                _                       => AppTheme.Primary
            };
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
