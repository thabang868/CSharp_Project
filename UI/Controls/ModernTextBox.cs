using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Controls
{
    /// <summary>
    /// A bordered TextBox with placeholder support, rounded corners and focus highlighting.
    /// </summary>
    public class ModernTextBox : UserControl
    {
        private TextBox _inner;
        private Label   _placeholder;
        private bool    _isFocused;
        private string  _placeholderText = "";

        public string PlaceholderText
        {
            get => _placeholderText;
            set { _placeholderText = value; _placeholder.Text = value; Invalidate(); }
        }

        public override string Text
        {
            get => _inner.Text;
            set { _inner.Text = value; UpdatePlaceholder(); }
        }

        public bool UseSystemPasswordChar
        {
            get => _inner.UseSystemPasswordChar;
            set => _inner.UseSystemPasswordChar = value;
        }

        public bool ReadOnly
        {
            get => _inner.ReadOnly;
            set => _inner.ReadOnly = value;
        }

        public new event EventHandler TextChanged;

        public ModernTextBox()
        {
            Height   = 44;
            BackColor = Color.White;
            Padding  = new Padding(12, 0, 12, 0);

            _inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font        = AppTheme.FontBody,
                BackColor   = Color.White,
                ForeColor   = AppTheme.TextPrimary,
                Dock        = DockStyle.Fill,
                Margin      = new Padding(0)
            };

            _placeholder = new Label
            {
                Text      = _placeholderText,
                Font      = AppTheme.FontBody,
                ForeColor = AppTheme.TextMuted,
                BackColor = Color.Transparent,
                AutoSize  = false,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor    = Cursors.IBeam
            };

            var wrapper = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.White,
                Padding   = new Padding(12, 10, 12, 10)
            };

            wrapper.Controls.Add(_inner);
            wrapper.Controls.Add(_placeholder);
            Controls.Add(wrapper);

            _inner.GotFocus   += (s, e) => { _isFocused = true;  UpdatePlaceholder(); Invalidate(); };
            _inner.LostFocus  += (s, e) => { _isFocused = false; UpdatePlaceholder(); Invalidate(); };
            _inner.TextChanged += (s, e) => { UpdatePlaceholder(); TextChanged?.Invoke(this, e); };
            _placeholder.Click += (s, e) => _inner.Focus();

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        private void UpdatePlaceholder()
        {
            _placeholder.Visible  = string.IsNullOrEmpty(_inner.Text) && !_isFocused;
            _placeholder.BringToFront();
            if (!string.IsNullOrEmpty(_inner.Text)) _inner.BringToFront();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect   = new Rectangle(0, 0, Width - 1, Height - 1);
            var border = _isFocused ? AppTheme.BorderFocus : AppTheme.BorderColor;

            using (var path = RoundedRect(rect, 8))
            {
                using (var brush = new SolidBrush(Color.White))
                    e.Graphics.FillPath(brush, path);
                using (var pen = new Pen(border, _isFocused ? 2f : 1f))
                    e.Graphics.DrawPath(pen, path);
            }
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
    }
}
