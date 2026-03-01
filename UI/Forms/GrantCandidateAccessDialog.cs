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
    /// Allows an Administrator to create a system login for a candidate (intern),
    /// selecting both the candidate and their access level (ReadOnly or ReadExecute).
    /// </summary>
    public class GrantCandidateAccessDialog : Form
    {
        private readonly InternRepository _internRepo = new InternRepository();
        private readonly UserRepository   _userRepo   = new UserRepository();

        private ComboBox     cboCandidates, cboAccessLevel;
        private TextBox      txtUsername, txtPassword, txtConfirm;
        private ModernButton btnGrant, btnCancel;

        public GrantCandidateAccessDialog() { BuildUI(); }

        private void BuildUI()
        {
            Text            = "Grant Candidate Login Access";
            Size            = new Size(560, 590);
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
                Text      = "🎓  Grant Candidate Login",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(24, 0, 0, 0)
            };
            pnlTitle.Controls.Add(lblTitle);

            var pnlBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            int y = 20, x = 24, fw = 490;

            // ── Candidate selector ────────────────────────────────────────────
            MkLabel("Select Candidate *", x, y, pnlBody);
            cboCandidates = new ComboBox
            {
                Location      = new Point(x, y + 22),
                Size          = new Size(fw, 36),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody
            };
            LoadCandidates();
            cboCandidates.SelectedIndexChanged += CboCandidates_Changed;
            pnlBody.Controls.Add(cboCandidates);
            y += 72;

            // ── Username ──────────────────────────────────────────────────────
            MkLabel("Username *", x, y, pnlBody);
            txtUsername = MkTextBox(x, y + 22, fw, pnlBody);
            y += 72;

            // ── Password ──────────────────────────────────────────────────────
            MkLabel("Password *  (min. 6 characters)", x, y, pnlBody);
            txtPassword = MkTextBox(x, y + 22, fw, pnlBody);
            txtPassword.UseSystemPasswordChar = true;
            y += 72;

            // ── Confirm Password ──────────────────────────────────────────────
            MkLabel("Confirm Password *", x, y, pnlBody);
            txtConfirm = MkTextBox(x, y + 22, fw, pnlBody);
            txtConfirm.UseSystemPasswordChar = true;
            y += 72;

            // ── Access Level ──────────────────────────────────────────────────
            MkLabel("Access Level *", x, y, pnlBody);
            cboAccessLevel = new ComboBox
            {
                Location      = new Point(x, y + 22),
                Size          = new Size(fw, 36),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody
            };
            cboAccessLevel.Items.AddRange(new object[]
            {
                "Read-Only — view profile, departments and Kanban board",
                "Read & Execute — view content and approve project task completions"
            });
            cboAccessLevel.SelectedIndex = 0;
            pnlBody.Controls.Add(cboAccessLevel);
            y += 72;

            // ── Info note ─────────────────────────────────────────────────────
            var lblNote = new Label
            {
                Text      = "ℹ  The candidate can sign in immediately. System Account will show ✓ Linked.",
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Info,
                Location  = new Point(x, y + 4),
                Size      = new Size(fw, 28)
            };
            pnlBody.Controls.Add(lblNote);

            // ── Footer ────────────────────────────────────────────────────────
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = AppTheme.ContentBg };
            pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            btnGrant = new ModernButton
            {
                Text     = "Grant Access",
                Size     = new Size(160, 44),
                Location = new Point(24, 14),
                Variant  = ButtonVariant.Primary
            };
            btnGrant.Click += BtnGrant_Click;

            btnCancel = new ModernButton
            {
                Text      = "Cancel",
                Size      = new Size(100, 44),
                Location  = new Point(196, 14),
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
                Location  = new Point(316, 28)
            };

            pnlFooter.Controls.AddRange(new Control[] { btnGrant, btnCancel, lblCopy });

            // Correct docking order: add Fill first (→ high index → laid out last),
            // then Bottom, then Top last (→ index 0 → laid out first).
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTitle);
        }

        private void LoadCandidates()
        {
            cboCandidates.Items.Clear();
            cboCandidates.Items.Add(new Intern { Id = 0, FirstName = "— Select", LastName = "Candidate —" });
            foreach (var intern in _internRepo.GetAll())
                cboCandidates.Items.Add(intern);   // show ALL registered candidates
            cboCandidates.DisplayMember = "FullName";
            cboCandidates.SelectedIndex = 0;
        }

        private void CboCandidates_Changed(object sender, EventArgs e)
        {
            if (!(cboCandidates.SelectedItem is Intern intern) || intern.Id == 0) return;
            txtUsername.Text = (intern.FirstName.ToLower().Replace(" ", "") + "." +
                                intern.LastName.ToLower().Replace(" ", "")).Replace("'", "");
        }

        private void BtnGrant_Click(object sender, EventArgs e)
        {
            var intern = cboCandidates.SelectedItem as Intern;
            if (intern == null || intern.Id == 0)
                { ShowError("Please select a candidate."); return; }

            if (intern.UserId.HasValue)
            {
                ShowError($"{intern.FullName} already has a system account linked.\n\nUse the '🔑 Login' button on the Candidates panel to change their credentials.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
                { ShowError("Username is required."); return; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length < 6)
                { ShowError("Password must be at least 6 characters."); return; }
            if (txtPassword.Text != txtConfirm.Text)
                { ShowError("Passwords do not match."); return; }

            string uname = txtUsername.Text.Trim().ToLower();
            if (_userRepo.UsernameExists(uname))
            {
                ShowError($"Username '{uname}' is already taken — choose a different username.");
                txtUsername.Focus(); txtUsername.SelectAll();
                return;
            }

            // Map dropdown index → access level code
            string[] levelMap   = { "ReadOnly", "ReadExecute" };
            string   accessLevel = levelMap[cboAccessLevel.SelectedIndex];

            try
            {
                int userId = _userRepo.Create(new User
                {
                    Username    = uname,
                    Email       = string.IsNullOrWhiteSpace(intern.Email)
                                    ? $"{uname}@candidate.cms"
                                    : intern.Email,
                    Role        = "Candidate",
                    AccessLevel = accessLevel,
                    IsActive    = false   // inactive until Admin approves in the Approvals panel
                }, txtPassword.Text);

                // Set as Pending — will appear in Admin's Approvals queue
                using (var connA = DatabaseManager.Instance.GetConnection())
                using (var cmdA  = new Npgsql.NpgsqlCommand(
                    "UPDATE users SET email_verified=TRUE, approval_status='Pending' WHERE id=@id", connA))
                {
                    cmdA.Parameters.AddWithValue("@id", userId);
                    cmdA.ExecuteNonQuery();
                }

                // Link user account to the intern record immediately
                using (var conn = DatabaseManager.Instance.GetConnection())
                using (var cmd  = new Npgsql.NpgsqlCommand(
                    "UPDATE interns SET user_id = @uid WHERE id = @iid", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@iid", intern.Id);
                    cmd.ExecuteNonQuery();
                }

                _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Grant Candidate Access",
                    $"Submitted access request '{uname}' ({accessLevel}) for candidate {intern.FullName} — pending approval");

                MessageBox.Show(
                    $"✅  Access request submitted successfully!\n\n" +
                    $"Candidate:    {intern.FullName}\n" +
                    $"Username:     {uname}\n" +
                    $"Access Level: {accessLevel}\n\n" +
                    "The request is now in the Approvals queue.\n" +
                    "The candidate will be able to sign in once the Admin approves their account.",
                    "Request Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Failed to submit access request: " + ex.Message);
            }
        }

        private void ShowError(string msg)
        {
            MessageBox.Show(msg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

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
