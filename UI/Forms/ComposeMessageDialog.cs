using System;
using System.Drawing;
using System.Windows.Forms;
using InternManagementSystem.Data;
using InternManagementSystem.Models;
using InternManagementSystem.Services;
using InternManagementSystem.UI.Controls;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Forms
{
    /// <summary>
    /// Modal dialog for composing a new direct message to a specific user.
    /// </summary>
    public class ComposeMessageDialog : Form
    {
        private readonly MessageRepository _msgRepo = new MessageRepository();
        private ComboBox     _cboRecipient;
        private TextBox      _txtSubject;
        private TextBox      _txtBody;
        private ModernButton _btnSend;
        private ModernButton _btnCancel;
        private Label        _lblTo, _lblSubject, _lblMessage;

        public ComposeMessageDialog()
        {
            BuildUI();
            LoadRecipients();
        }

        private void BuildUI()
        {
            Text          = "New Message";
            Size          = new Size(540, 440);
            MinimumSize   = new Size(480, 400);
            StartPosition = FormStartPosition.CenterParent;
            BackColor     = AppTheme.ContentBg;
            Font          = AppTheme.FontBody;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox   = false;
            MinimizeBox   = false;

            // ── Title panel ──────────────────────────────────────────────────
            var pnlTitle = new Panel
            {
                Dock = DockStyle.Top, Height = 52, BackColor = AppTheme.Primary
            };
            var lblTitle = new Label
            {
                Text      = "✏  New Message",
                Font      = AppTheme.FontH3,
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(18, 0, 0, 0)
            };
            pnlTitle.Controls.Add(lblTitle);

            // ── Body ─────────────────────────────────────────────────────────
            var pnlBody = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 16, 24, 8) };

            int lx = 24, fx = 130, fw = 350;
            int y  = 16;

            _lblTo = new Label
            {
                Text      = "To:",
                Font      = AppTheme.FontBold,
                ForeColor = AppTheme.TextPrimary,
                Location  = new Point(lx, y + 4),
                AutoSize  = true
            };
            _cboRecipient = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location      = new Point(fx, y),
                Size          = new Size(fw, 28),
                Font          = AppTheme.FontBody,
                BackColor     = Color.White
            };
            y += 42;

            _lblSubject = new Label
            {
                Text      = "Subject:",
                Font      = AppTheme.FontBold,
                ForeColor = AppTheme.TextPrimary,
                Location  = new Point(lx, y + 4),
                AutoSize  = true
            };
            _txtSubject = new TextBox
            {
                Location      = new Point(fx, y),
                Size          = new Size(fw, 28),
                BorderStyle   = BorderStyle.FixedSingle,
                Font          = AppTheme.FontBody,
                BackColor     = Color.White
            };
            y += 42;

            _lblMessage = new Label
            {
                Text      = "Message:",
                Font      = AppTheme.FontBold,
                ForeColor = AppTheme.TextPrimary,
                Location  = new Point(lx, y + 4),
                AutoSize  = true
            };
            _txtBody = new TextBox
            {
                Location      = new Point(fx, y),
                Size          = new Size(fw, 130),
                Multiline     = true,
                ScrollBars    = ScrollBars.Vertical,
                BorderStyle   = BorderStyle.FixedSingle,
                Font          = AppTheme.FontBody,
                BackColor     = Color.White,
                AcceptsReturn = true
            };

            pnlBody.Controls.AddRange(new Control[]
            {
                _lblTo, _cboRecipient,
                _lblSubject, _txtSubject,
                _lblMessage, _txtBody
            });

            // ── Footer ────────────────────────────────────────────────────────
            var pnlFooter = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 58,
                BackColor = Color.White
            };
            pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 0, ((Panel)s).Width, 0);
            };

            _btnSend = new ModernButton
            {
                Text     = "  Send  ↑",
                Location = new Point(24, 13),
                Size     = new Size(120, 32),
                Variant  = ButtonVariant.Primary
            };
            _btnCancel = new ModernButton
            {
                Text      = "Cancel",
                Location  = new Point(152, 13),
                Size      = new Size(90, 32),
                Variant   = ButtonVariant.Danger,
                ForeColor = Color.White
            };

            _btnSend.Click   += BtnSend_Click;
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            pnlFooter.Controls.AddRange(new Control[] { _btnSend, _btnCancel });

            // ── Stack (Fill first, Footer second, Title last = correct docking) ──
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTitle);
        }

        private void LoadRecipients()
        {
            try
            {
                var users = _msgRepo.GetUsersForMessaging(
                    AppSession.CurrentUser.Id,
                    AppSession.CurrentUser.Role);
                _cboRecipient.Items.Clear();
                foreach (var u in users)
                    _cboRecipient.Items.Add(new UserItem(u));
                if (_cboRecipient.Items.Count > 0)
                    _cboRecipient.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load recipients: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            if (_cboRecipient.SelectedItem == null)
            {
                MessageBox.Show("Please select a recipient.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string subject = _txtSubject.Text.Trim();
            string body    = _txtBody.Text.Trim();
            if (string.IsNullOrEmpty(subject))
            {
                MessageBox.Show("Please enter a subject.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(body))
            {
                MessageBox.Show("Please enter a message body.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var recipItem = (UserItem)_cboRecipient.SelectedItem;
                _msgRepo.SendDirect(AppSession.CurrentUser.Id, subject, body, recipItem.Id);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to send: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Inner helper ──────────────────────────────────────────────────────
        private class UserItem
        {
            public int    Id    { get; }
            public string Email { get; }
            private readonly string _display;

            public UserItem(User u)
            {
                Id      = u.Id;
                Email   = u.Email;
                _display = $"{u.Username}  ·  {u.Email}  [{u.Role}]";
            }

            public override string ToString() => _display;
        }
    }
}
