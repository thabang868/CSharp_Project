using System;
using System.Drawing;
using System.Windows.Forms;
using InternManagementSystem.UI.Controls;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Forms
{
    /// <summary>
    /// Prompts the admin / candidate to enter the 6-digit verification code
    /// that was emailed to the registered address.
    /// DialogResult.OK  → code matched, account can be activated.
    /// DialogResult.Cancel → user chose to activate later.
    /// </summary>
    public class VerifyEmailDialog : Form
    {
        private readonly string _expectedCode;
        private readonly string _email;
        private readonly bool   _smtpSent;

        private TextBox      txtCode;
        private Label        lblError;
        private ModernButton btnVerify, btnSkip;

        public VerifyEmailDialog(string email, string expectedCode, bool smtpSent)
        {
            _email        = email;
            _expectedCode = expectedCode;
            _smtpSent     = smtpSent;
            BuildUI();
        }

        private void BuildUI()
        {
            Text            = "Verify Email Address";
            Size            = new Size(500, 380);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.White;
            Font            = AppTheme.FontBody;

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = AppTheme.SidebarBg };
            pnlHeader.Controls.Add(new Label
            {
                Text      = "✉  Verify Email Address",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(24, 0, 0, 0)
            });

            lblError = new Label
            {
                Location  = new Point(24, 78),
                Size      = new Size(434, 28),
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Danger,
                BackColor = AppTheme.DangerLight,
                Visible   = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(8, 0, 0, 0)
            };

            string infoText = _smtpSent
                ? $"A 6-digit verification code has been sent to:\n{_email}\n\nPlease enter the code to activate the account."
                : $"SMTP is not configured — the verification code is:\n\n" +
                  $"  {_expectedCode}\n\nPlease give this code to the registrant to enter below.";

            var lblInfo = new Label
            {
                Text      = infoText,
                Font      = AppTheme.FontBody,
                ForeColor = _smtpSent ? AppTheme.TextSecondary : AppTheme.Warning,
                Location  = new Point(24, 114),
                Size      = new Size(434, 90),
                AutoSize  = false
            };

            var lblCodeLbl = new Label
            {
                Text      = "Verification Code *",
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                AutoSize  = true,
                Location  = new Point(24, 214)
            };

            txtCode = new TextBox
            {
                Location    = new Point(24, 236),
                Size        = new Size(180, 40),
                Font        = new Font("Segoe UI", 18f, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = AppTheme.ContentBg,
                MaxLength   = 6,
                TextAlign   = HorizontalAlignment.Center
            };
            txtCode.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            };
            // Auto-submit when 6 digits entered
            txtCode.TextChanged += (s, e) =>
            {
                if (txtCode.Text.Length == 6) BtnVerify_Click(s, e);
            };

            // Footer
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = AppTheme.ContentBg };
            pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            btnVerify = new ModernButton
            {
                Text     = "Verify & Activate",
                Size     = new Size(160, 42),
                Location = new Point(24, 11),
                Variant  = ButtonVariant.Primary
            };
            btnVerify.Click += BtnVerify_Click;

            btnSkip = new ModernButton
            {
                Text      = "Activate Later",
                Size      = new Size(140, 42),
                Location  = new Point(196, 11),
                Variant   = ButtonVariant.Danger,
                ForeColor = Color.White
            };
            btnSkip.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var lblNote = new Label
            {
                Text      = "Account will remain inactive until verified.",
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = AppTheme.TextMuted,
                AutoSize  = true,
                Location  = new Point(348, 22)
            };

            pnlFooter.Controls.AddRange(new Control[] { btnVerify, btnSkip, lblNote });
            Controls.AddRange(new Control[]
            {
                pnlHeader, lblError, lblInfo, lblCodeLbl, txtCode, pnlFooter
            });

            AcceptButton = btnVerify;
        }

        private void BtnVerify_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() == _expectedCode)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text    = "  ⚠  Incorrect code. Please check and try again.";
                lblError.Visible = true;
                txtCode.Clear();
                txtCode.Focus();
            }
        }
    }
}
