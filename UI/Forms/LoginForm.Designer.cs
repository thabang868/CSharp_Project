using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InternManagementSystem.UI.Controls;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        // Left branding panel
        private Panel pnlBrand;
        // Right login panel
        private Panel pnlLogin;
        // Controls
        private Label       lblAppTitle;
        private Label       lblAppSubtitle;
        private Label       lblWelcome;
        private Label       lblSubWelcome;
        private Label       lblUsernameCaption;
        private Label       lblPasswordCaption;
        private TextBox     txtUsername;
        private TextBox     txtPassword;
        private Button      btnTogglePassword;
        private ModernButton btnLogin;
        private Label       lblError;
        private Panel       pnlUsernameBorder;
        private Panel       pnlPasswordBorder;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── Form ────────────────────────────────────────────────────────
            this.Text            = "Candidate Management System — Sign In";
            this.Size            = new Size(1000, 620);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;
            this.Font            = AppTheme.FontBody;

            // ── Left branding panel ─────────────────────────────────────────
            pnlBrand = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 420,
                BackColor = AppTheme.SidebarBg
            };
            pnlBrand.Paint += PnlBrand_Paint;

            // App title on brand panel
            lblAppTitle = new Label
            {
                Text      = "CMS",
                Font      = new Font("Segoe UI", 52f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = false,
                Size      = new Size(300, 90),
                Location  = new Point(60, 110),
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblAppSubtitle = new Label
            {
                Text      = "Candidate Management System",
                Font      = new Font("Segoe UI", 13f, FontStyle.Regular),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize  = false,
                Size      = new Size(320, 30),
                Location  = new Point(60, 200),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblDesc = new Label
            {
                Text      = "A comprehensive platform for managing\ncandidates, staff and departmental resources\nwith full lifecycle tracking.",
                Font      = new Font("Segoe UI", 10f, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize  = false,
                Size      = new Size(320, 72),
                Location  = new Point(60, 260)
            };

            // Feature bullets
            string[] features = { "  ✓  Centralised candidate profiles", "  ✓  Manager & department management", "  ✓  Real-time dashboards & reports", "  ✓  PostgreSQL-powered data integrity" };
            int featureY = 370;
            foreach (var f in features)
            {
                var lbl = new Label
                {
                    Text        = f,
                    Font        = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                    ForeColor   = Color.FromArgb(100, 116, 139),
                    AutoSize    = false,
                    Size        = new Size(320, 26),
                    Location    = new Point(60, featureY),
                    UseMnemonic = false   // prevent & from being consumed as accelerator key
                };
                featureY += 28;
                pnlBrand.Controls.Add(lbl);
            }

            var lblDeveloper = new Label
            {
                Text      = "Developed by Thabang Maleka  ·  © 2026. All rights reserved.",
                Font      = new Font("Segoe UI", 7f, FontStyle.Regular),
                ForeColor = Color.FromArgb(55, 68, 85),
                AutoSize  = false,
                Size      = new Size(320, 18),
                Location  = new Point(60, 560)
            };

            pnlBrand.Controls.AddRange(new Control[] { lblAppTitle, lblAppSubtitle, lblDesc, lblDeveloper });

            // ── Right login panel ───────────────────────────────────────────
            pnlLogin = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.White,
                Padding   = new Padding(60, 0, 60, 0)
            };

            lblWelcome = new Label
            {
                Text      = "Welcome back",
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                AutoSize  = true,
                Location  = new Point(60, 120)
            };

            lblSubWelcome = new Label
            {
                Text      = "Sign in to your account to continue",
                Font      = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                AutoSize  = true,
                Location  = new Point(60, 156)
            };

            // Divider
            var pnlDivider = new Panel
            {
                Location  = new Point(60, 188),
                Size      = new Size(400, 2),
                BackColor = AppTheme.BorderColor
            };

            // Username
            lblUsernameCaption = new Label
            {
                Text      = "Username",
                Font      = AppTheme.FontBold,
                ForeColor = AppTheme.TextPrimary,
                AutoSize  = true,
                Location  = new Point(60, 218)
            };

            pnlUsernameBorder = new Panel
            {
                Location  = new Point(60, 242),
                Size      = new Size(400, 48),
                BackColor = Color.White
            };
            pnlUsernameBorder.Paint += (s, e) => PaintInputBorder(e, pnlUsernameBorder, txtUsername.Focused);

            txtUsername = new TextBox
            {
                Location    = new Point(14, 12),
                Size        = new Size(368, 24),
                BorderStyle = BorderStyle.None,
                Font        = AppTheme.FontBody,
                BackColor   = Color.White,
                ForeColor   = AppTheme.TextPrimary
            };
            txtUsername.GotFocus  += (s, e) => { pnlUsernameBorder.Invalidate(); };
            txtUsername.LostFocus += (s, e) => { pnlUsernameBorder.Invalidate(); };
            txtUsername.KeyDown   += txtUsername_KeyDown;
            pnlUsernameBorder.Controls.Add(txtUsername);

            // Password
            lblPasswordCaption = new Label
            {
                Text      = "Password",
                Font      = AppTheme.FontBold,
                ForeColor = AppTheme.TextPrimary,
                AutoSize  = true,
                Location  = new Point(60, 312)
            };

            pnlPasswordBorder = new Panel
            {
                Location  = new Point(60, 336),
                Size      = new Size(400, 48),
                BackColor = Color.White
            };
            pnlPasswordBorder.Paint += (s, e) => PaintInputBorder(e, pnlPasswordBorder, txtPassword.Focused);

            txtPassword = new TextBox
            {
                Location              = new Point(14, 12),
                Size                  = new Size(336, 24),
                BorderStyle           = BorderStyle.None,
                Font                  = AppTheme.FontBody,
                BackColor             = Color.White,
                ForeColor             = AppTheme.TextPrimary,
                UseSystemPasswordChar = true
            };
            txtPassword.GotFocus  += (s, e) => { pnlPasswordBorder.Invalidate(); };
            txtPassword.LostFocus += (s, e) => { pnlPasswordBorder.Invalidate(); };
            txtPassword.KeyDown   += txtPassword_KeyDown;

            btnTogglePassword = new Button
            {
                Location  = new Point(360, 8),
                Size      = new Size(32, 32),
                FlatStyle = FlatStyle.Flat,
                Text      = "👁",
                BackColor = Color.Transparent,
                ForeColor = AppTheme.TextSecondary,
                Font      = new Font("Segoe UI", 12f),
                Cursor    = Cursors.Hand
            };
            btnTogglePassword.FlatAppearance.BorderSize = 0;
            btnTogglePassword.Click += btnTogglePassword_Click;

            pnlPasswordBorder.Controls.AddRange(new Control[] { txtPassword, btnTogglePassword });

            // Error label
            lblError = new Label
            {
                Location  = new Point(60, 396),
                Size      = new Size(400, 28),
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Danger,
                BackColor = AppTheme.DangerLight,
                Visible   = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(4, 0, 4, 0)
            };

            // Sign-in button
            btnLogin = new ModernButton
            {
                Location = new Point(60, 440),
                Size     = new Size(400, 50),
                Text     = "Sign In",
                Variant  = ButtonVariant.Primary,
                Font     = new Font("Segoe UI", 12f, FontStyle.Regular)
            };
            btnLogin.Click += btnLogin_Click;

            pnlLogin.Controls.AddRange(new Control[]
            {
                lblWelcome, lblSubWelcome, pnlDivider,
                lblUsernameCaption, pnlUsernameBorder,
                lblPasswordCaption, pnlPasswordBorder,
                lblError, btnLogin
            });

            this.Controls.AddRange(new Control[] { pnlLogin, pnlBrand });
            this.ActiveControl = txtUsername;
            this.ResumeLayout(false);
        }

        private void PnlBrand_Paint(object sender, PaintEventArgs e)
        {
            // Gradient overlay
            var rect = pnlBrand.ClientRectangle;
            using (var brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(15, 23, 42),
                Color.FromArgb(30, 41, 59),
                LinearGradientMode.ForwardDiagonal))
                e.Graphics.FillRectangle(brush, rect);

            // Decorative circle top-right
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var pen = new Pen(Color.FromArgb(20, 255, 255, 255), 60))
                e.Graphics.DrawEllipse(pen, rect.Right - 200, -100, 300, 300);
            using (var pen = new Pen(Color.FromArgb(12, 255, 255, 255), 40))
                e.Graphics.DrawEllipse(pen, -80, rect.Bottom - 200, 250, 250);
        }

        private void PaintInputBorder(PaintEventArgs e, Panel panel, bool focused)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var rect  = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            var color = focused ? AppTheme.BorderFocus : AppTheme.BorderColor;
            var width = focused ? 2f : 1f;
            using (var path = RoundedRect(rect, 8))
            {
                using (var b = new SolidBrush(Color.White)) e.Graphics.FillPath(b, path);
                using (var p = new Pen(color, width))        e.Graphics.DrawPath(p, path);
            }
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle b, int r)
        {
            int d = r * 2;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(b.X, b.Y, d, d, 180, 90);
            path.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            path.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            path.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
