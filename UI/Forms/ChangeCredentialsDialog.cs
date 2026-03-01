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
    /// Allows an Administrator to change the username and/or password
    /// of an existing Candidate or Manager login account.
    /// </summary>
    public class ChangeCredentialsDialog : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly User           _user;

        private TextBox      txtUsername, txtPassword, txtConfirm;
        private Label        lblError;
        private ModernButton btnSave, btnCancel;

        public ChangeCredentialsDialog(User user)
        {
            _user = user;
            BuildUI();
        }

        private void BuildUI()
        {
            Text            = "Change Login Credentials";
            Size            = new Size(500, 450);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.White;
            Font            = AppTheme.FontBody;

            // Title bar
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = AppTheme.SidebarBg };
            var lblTitle = new Label
            {
                Text      = "🔑  Change Login Credentials",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(24, 0, 0, 0)
            };
            pnlTitle.Controls.Add(lblTitle);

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

            var pnlBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            int y = 20, x = 24, fw = 430;

            // Info: whose account we're editing
            var lblFor = new Label
            {
                Text      = $"Account:  {_user.Username}   ({_user.Role})",
                Font      = new Font("Segoe UI", 9f, FontStyle.Italic),
                ForeColor = AppTheme.TextSecondary,
                Location  = new Point(x, y),
                AutoSize  = true
            };
            pnlBody.Controls.Add(lblFor);
            y += 36;

            // New Username
            MkLabel("New Username *", x, y, pnlBody);
            txtUsername      = MkTextBox(x, y + 22, fw, pnlBody);
            txtUsername.Text = _user.Username;
            y += 72;

            // New Password
            MkLabel("New Password  (leave blank to keep current)", x, y, pnlBody);
            txtPassword = MkTextBox(x, y + 22, fw, pnlBody);
            txtPassword.UseSystemPasswordChar = true;
            y += 72;

            // Confirm Password
            MkLabel("Confirm New Password", x, y, pnlBody);
            txtConfirm = MkTextBox(x, y + 22, fw, pnlBody);
            txtConfirm.UseSystemPasswordChar = true;

            // Footer
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = AppTheme.ContentBg };
            pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            btnSave = new ModernButton
            {
                Text     = "Save Changes",
                Size     = new Size(140, 44),
                Location = new Point(24, 14),
                Variant  = ButtonVariant.Primary
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new ModernButton
            {
                Text      = "Cancel",
                Size      = new Size(100, 44),
                Location  = new Point(176, 14),
                Variant   = ButtonVariant.Danger,
                ForeColor = Color.White
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var lblCopy = new Label
            {
                Text      = "© 2026 Thabang Maleka. All rights reserved.",
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = AppTheme.TextMuted,
                AutoSize  = true,
                Location  = new Point(292, 28)
            };

            pnlFooter.Controls.AddRange(new Control[] { btnSave, btnCancel, lblCopy });

            // Correct docking order: add Fill first (→ high index → laid out last),
            // then Bottom, then Top last (→ index 0 → laid out first).
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTitle);
            Controls.Add(lblError);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string newUsername = txtUsername.Text.Trim().ToLower();
            string newPassword = txtPassword.Text;
            string confirm     = txtConfirm.Text;

            if (string.IsNullOrWhiteSpace(newUsername))
                { ShowError("Username cannot be empty."); return; }

            bool usernameChanged = !newUsername.Equals(_user.Username.ToLower(), StringComparison.OrdinalIgnoreCase);
            if (usernameChanged && _userRepo.UsernameExists(newUsername))
            {
                ShowError($"Username '{newUsername}' is already taken — choose a different one.");
                txtUsername.Focus(); txtUsername.SelectAll();
                return;
            }

            bool changePassword = !string.IsNullOrEmpty(newPassword);
            if (changePassword)
            {
                if (newPassword.Length < 6)
                    { ShowError("Password must be at least 6 characters."); return; }
                if (newPassword != confirm)
                    { ShowError("Passwords do not match."); return; }
            }

            if (!usernameChanged && !changePassword)
                { ShowError("No changes were made."); return; }

            try
            {
                if (usernameChanged)
                    _userRepo.UpdateUsername(_user.Id, newUsername);
                if (changePassword)
                    _userRepo.UpdatePassword(_user.Id, newPassword);

                _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Change Credentials",
                    $"Updated credentials for '{_user.Username}' (ID {_user.Id})" +
                    (usernameChanged ? $" → username: '{newUsername}'" : "") +
                    (changePassword  ? "; password changed" : ""));

                MessageBox.Show(
                    $"Credentials updated successfully!\n\nUsername: {newUsername}" +
                    (changePassword ? "\nPassword: updated" : "\nPassword: unchanged"),
                    "Credentials Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Failed to update credentials: " + ex.Message);
            }
        }

        private void ShowError(string msg) { lblError.Text = "  ⚠  " + msg; lblError.Visible = true; }

        private static TextBox MkTextBox(int x, int y, int w, Panel p)
        {
            var tb = new TextBox
            {
                Location    = new Point(x, y),
                Size        = new Size(w, 36),
                BorderStyle = BorderStyle.FixedSingle,
                Font        = AppTheme.FontBody,
                BackColor   = AppTheme.ContentBg,
                ForeColor   = AppTheme.TextPrimary
            };
            p.Controls.Add(tb);
            return tb;
        }

        private static void MkLabel(string text, int x, int y, Panel p)
        {
            p.Controls.Add(new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                AutoSize  = true,
                Location  = new Point(x, y)
            });
        }
    }
}
