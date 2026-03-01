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
    public class AddEditStaffDialog : Form
    {
        private readonly Staff                _staff;
        private readonly bool                 _isEdit;
        private readonly StaffRepository      _staffRepo = new StaffRepository();
        private readonly DepartmentRepository _deptRepo  = new DepartmentRepository();
        private readonly UserRepository       _userRepo  = new UserRepository();

        // Fields
        private TextBox  txtEmpNo, txtFirstName, txtLastName, txtEmail, txtPhone, txtPosition, txtNotes;
        private ComboBox cboDepartment;
        private CheckBox chkIsActive;
        private DateTimePicker dtpStartDate;
        private CheckBox chkStartDateNA;
        // Login credentials
        private TextBox  txtUsername, txtPassword;
        private ComboBox cboAccessLevel;
        // Footer
        private ModernButton btnSave, btnCancel;
        private Label        lblTitle, lblError;

        public AddEditStaffDialog(Staff staff = null)
        {
            _staff  = staff;
            _isEdit = staff != null;
            BuildUI();
            if (_isEdit) PopulateFields();
        }

        private void BuildUI()
        {
            this.Text            = _isEdit ? "Edit Manager Record" : "Add New Manager";
            this.Size            = new Size(780, 760);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.BackColor       = Color.White;
            this.Font            = AppTheme.FontBody;

            // Title bar
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = AppTheme.SidebarBg };
            lblTitle = new Label
            {
                Text      = _isEdit ? "✏  Edit Manager Record" : "👤  Add New Manager",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = false,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(24, 0, 0, 0)
            };
            pnlTitle.Controls.Add(lblTitle);

            // Error label
            lblError = new Label
            {
                Location  = new Point(24, 78),
                Size      = new Size(710, 28),
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Danger,
                BackColor = AppTheme.DangerLight,
                Visible   = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(8, 0, 0, 0)
            };

            // Body
            var pnlBody = new Panel
            {
                Location   = new Point(0, 70),
                Size       = new Size(770, 610),
                AutoScroll = true,
                BackColor  = Color.White
            };

            int lx = 24, rx = 400, y = 20, fw = 330, lw = 340;

            AddField(pnlBody, "Employee Number *",    lx, y, lw, out txtEmpNo);
            txtEmpNo.Text = _isEdit ? "" : GenerateEmpNumber();
            AddField(pnlBody, "Position / Job Title", rx, y, fw, out txtPosition);
            y += 72;

            AddField(pnlBody, "First Name *", lx, y, lw, out txtFirstName);
            AddField(pnlBody, "Last Name *",  rx, y, fw, out txtLastName);
            y += 72;

            AddField(pnlBody, "Email Address *", lx, y, lw, out txtEmail);
            AddField(pnlBody, "Phone Number",    rx, y, fw, out txtPhone);
            y += 72;

            AddComboField(pnlBody, "Department", lx, y, lw, out cboDepartment);
            LoadDepartments();

            MakeLabel("Start Date", rx, y + 2, pnlBody);
            dtpStartDate = new DateTimePicker
            {
                Location = new Point(rx, y + 22),
                Size     = new Size(220, 36),
                Format   = DateTimePickerFormat.Short,
                Font     = AppTheme.FontBody
            };
            chkStartDateNA = new CheckBox
            {
                Text      = "N/A",
                Location  = new Point(rx + 226, y + 28),
                AutoSize  = true,
                Font      = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary
            };
            chkStartDateNA.CheckedChanged += (s, e) => dtpStartDate.Enabled = !chkStartDateNA.Checked;
            pnlBody.Controls.AddRange(new Control[] { dtpStartDate, chkStartDateNA });
            y += 72;

            MakeLabel("Notes", lx, y + 2, pnlBody);
            txtNotes = new TextBox
            {
                Location    = new Point(lx, y + 22),
                Size        = new Size(lw + fw + 34, 70),
                Multiline   = true,
                ScrollBars  = ScrollBars.Vertical,
                Font        = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = AppTheme.ContentBg
            };
            pnlBody.Controls.Add(txtNotes);
            y += 100;

            chkIsActive = new CheckBox
            {
                Text      = "Manager is active",
                Location  = new Point(lx, y + 4),
                AutoSize  = true,
                Font      = AppTheme.FontBody,
                ForeColor = AppTheme.TextPrimary,
                Checked   = true
            };
            pnlBody.Controls.Add(chkIsActive);
            y += 40;

            // ── Login Credentials ─────────────────────────────────────────────
            AddSectionLabel(pnlBody, "LOGIN CREDENTIALS  &  ACCESS RIGHTS", lx, y); y += 26;

            bool hasAccount = _isEdit && _staff?.UserId.HasValue == true;

            AddField(pnlBody, "Username *",               lx, y, lw, out txtUsername);
            AddField(pnlBody, "Password  (min. 6 chars)", rx, y, fw, out txtPassword);
            txtPassword.UseSystemPasswordChar = true;

            if (hasAccount)
            {
                txtUsername.ReadOnly  = true;
                txtUsername.BackColor = SystemColors.Control;
                txtPassword.ReadOnly  = true;
                txtPassword.BackColor = SystemColors.Control;
            }
            else
            {
                txtFirstName.TextChanged += AutoFillUsername;
                txtLastName.TextChanged  += AutoFillUsername;
            }
            y += 72;

            // ── Access Level selector (only when creating a new account) ──────
            MakeLabel("Access Level  (required when granting login)", lx, y, pnlBody);
            cboAccessLevel = new ComboBox
            {
                Location      = new Point(lx, y + 22),
                Size          = new Size(lw, 36),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody,
                BackColor     = AppTheme.ContentBg,
                FlatStyle     = FlatStyle.Flat,
                Enabled       = !hasAccount
            };
            cboAccessLevel.Items.AddRange(new[]
            {
                "Read Only          —  View records, no edits",
                "Write / Modify     —  View and edit records",
                "Read & Execute     —  View, edit and approve",
                "Full Control       —  All rights, incl. delete"
            });
            cboAccessLevel.SelectedIndex = 0;
            pnlBody.Controls.Add(cboAccessLevel);

            // Rights summary card (right side)
            var pnlRights = new Panel
            {
                Location    = new Point(rx, y + 22),
                Size        = new Size(fw, 100),
                BackColor   = Color.FromArgb(240, 248, 255),
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlRights.Controls.Add(new Label
            {
                Text      = "Manager Access Summary",
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = AppTheme.Primary,
                Location  = new Point(8, 6),
                AutoSize  = true
            });
            pnlRights.Controls.Add(new Label
            {
                Text      = hasAccount
                    ? "Account already linked — use Manage Users to change rights."
                    : "Read Only → view only\r\nWrite / Modify → view + edit candidates & projects\r\nRead & Execute → + approve projects\r\nFull Control → + delete records",
                Font      = new Font("Segoe UI", 8f),
                ForeColor = AppTheme.TextSecondary,
                Location  = new Point(8, 24),
                Size      = new Size(fw - 16, 70),
                AutoSize  = false
            });
            pnlBody.Controls.Add(pnlRights);
            y += 110;

            string noteText = hasAccount
                ? "ℹ  This manager already has a linked system account. Use Manage Users to update credentials."
                : "ℹ  Leave Username blank to register without a system account.";

            var lblCredNote = new Label
            {
                Text      = noteText,
                Font      = AppTheme.FontBodySmall,
                ForeColor = hasAccount ? AppTheme.Success : AppTheme.Info,
                Location  = new Point(lx, y),
                Size      = new Size(lw + fw + 34, 22)
            };
            pnlBody.Controls.Add(lblCredNote);

            // Footer
            var pnlFooter = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 70,
                BackColor = AppTheme.ContentBg
            };
            pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            btnSave = new ModernButton
            {
                Text     = _isEdit ? "Save Changes" : "Add Manager",
                Size     = new Size(160, 44),
                Location = new Point(24, 14),
                Variant  = ButtonVariant.Primary
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new ModernButton
            {
                Text      = "Cancel",
                Size      = new Size(110, 44),
                Location  = new Point(196, 14),
                Variant   = ButtonVariant.Danger,
                ForeColor = Color.White
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var lblCopyright = new Label
            {
                Text      = "© 2026 Thabang Maleka. All rights reserved.",
                Font      = new Font("Segoe UI", 7.5f, FontStyle.Regular),
                ForeColor = AppTheme.TextMuted,
                AutoSize  = true,
                Location  = new Point(340, 28)
            };

            pnlFooter.Controls.AddRange(new Control[] { btnSave, btnCancel, lblCopyright });
            this.Controls.AddRange(new Control[] { pnlTitle, lblError, pnlBody, pnlFooter });
        }

        private void AutoFillUsername(object sender, EventArgs e)
        {
            if (txtUsername == null || txtUsername.ReadOnly) return;
            string fn = txtFirstName.Text.Trim().ToLower().Replace(" ", "");
            string ln = txtLastName.Text.Trim().ToLower().Replace(" ", "").Replace("'", "");
            txtUsername.Text = fn + (fn.Length > 0 && ln.Length > 0 ? "." : "") + ln;
        }

        private void PopulateFields()
        {
            txtEmpNo.Text     = _staff.EmployeeNumber;
            txtFirstName.Text = _staff.FirstName;
            txtLastName.Text  = _staff.LastName;
            txtEmail.Text     = _staff.Email;
            txtPhone.Text     = _staff.Phone;
            txtPosition.Text  = _staff.Position;
            txtNotes.Text     = _staff.Notes;
            chkIsActive.Checked = _staff.IsActive;

            if (_staff.DepartmentId.HasValue)
                foreach (Department d in cboDepartment.Items)
                    if (d.Id == _staff.DepartmentId.Value) { cboDepartment.SelectedItem = d; break; }

            if (_staff.StartDate.HasValue) dtpStartDate.Value = _staff.StartDate.Value;
            else chkStartDateNA.Checked = true;

            // Show existing username and access level if account is linked
            if (_staff.UserId.HasValue)
            {
                var user = _userRepo.GetById(_staff.UserId.Value);
                if (user != null)
                {
                    txtUsername.Text = user.Username;
                    // Show current access level (read-only context — combo is disabled)
                    string al = user.AccessLevel ?? "ReadOnly";
                    int idx = al == "WriteModify"  ? 1
                            : al == "ReadExecute"  ? 2
                            : al == "FullControl"  ? 3
                            : 0;
                    cboAccessLevel.SelectedIndex = idx;
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            if (string.IsNullOrWhiteSpace(txtEmpNo.Text)    ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text)  ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                ShowError("Employee Number, First Name, Last Name and Email are required.");
                return;
            }

            if (!(cboDepartment.SelectedItem is Department))
            {
                ShowError("Please select a Department before saving.");
                cboDepartment.Focus();
                return;
            }

            // Email domain validation
            string emailVal = txtEmail.Text.Trim().ToLower();
            if (!emailVal.EndsWith("@gmail.com") && !emailVal.EndsWith("@gijima.com"))
            {
                ShowError("Email must end with @gmail.com or @gijima.com.");
                return;
            }

            bool hasAccount = _isEdit && _staff?.UserId.HasValue == true;

            // Validate credentials if username provided and no account exists yet
            bool wantAccount = !string.IsNullOrWhiteSpace(txtUsername.Text) && !hasAccount;
            if (wantAccount)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length < 6)
                {
                    ShowError("Password must be at least 6 characters to create a login account.");
                    return;
                }

                // ── Username uniqueness check ──────────────────────────────────
                string uname = txtUsername.Text.Trim().ToLower();
                if (_userRepo.UsernameExists(uname))
                {
                    ShowError($"Username '{uname}' is already taken. Please choose a different username.");
                    txtUsername.Focus();
                    txtUsername.SelectAll();
                    return;
                }
            }

            // Determine access level from combobox selection
            string accessLevel = "ReadOnly";
            if (wantAccount)
            {
                switch (cboAccessLevel.SelectedIndex)
                {
                    case 1: accessLevel = "WriteModify";  break;
                    case 2: accessLevel = "ReadExecute";  break;
                    case 3: accessLevel = "FullControl";  break;
                    default: accessLevel = "ReadOnly";    break;
                }
            }

            // Create login account first as inactive — activated after verification
            int? newUserId = null;
            if (wantAccount)
            {
                try
                {
                    string uname = txtUsername.Text.Trim().ToLower();
                    newUserId = _userRepo.Create(new User
                    {
                        Username    = uname,
                        Email       = txtEmail.Text.Trim(),
                        Role        = "Manager",
                        AccessLevel = accessLevel,
                        IsActive    = false   // activated after verification
                    }, txtPassword.Text);
                }
                catch (Exception ex)
                {
                    ShowError("Could not create login account: " + ex.Message);
                    return;
                }
            }

            var staff = new Staff
            {
                EmployeeNumber = txtEmpNo.Text.Trim(),
                FirstName      = txtFirstName.Text.Trim(),
                LastName       = txtLastName.Text.Trim(),
                Email          = txtEmail.Text.Trim(),
                Phone          = txtPhone.Text.Trim(),
                Position       = txtPosition.Text.Trim(),
                DepartmentId   = (cboDepartment.SelectedItem as Department)?.Id,
                StartDate      = chkStartDateNA.Checked ? (DateTime?)null : dtpStartDate.Value.Date,
                IsActive       = chkIsActive.Checked,
                Notes          = txtNotes.Text.Trim(),
                UserId         = newUserId ?? (_isEdit ? _staff.UserId : null)
            };

            try
            {
                if (_isEdit)
                {
                    staff.Id = _staff.Id;
                    _staffRepo.Update(staff);
                    _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Edit Manager",
                        $"Updated {staff.FullName}");
                }
                else
                {
                    _staffRepo.Create(staff);
                    _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Create Manager",
                        $"Added {staff.FullName}");
                }

                if (newUserId.HasValue)
                {
                    string uname = txtUsername.Text.Trim().ToLower();
                    _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Grant Manager Access",
                        $"Created login '{uname}' ({accessLevel}) for {staff.FullName} (pending verification)");

                    // Send verification code and activate on success
                    string code     = EmailService.GenerateCode();
                    bool   smtpSent = false;
                    if (EmailService.IsConfigured)
                    {
                        try   { EmailService.SendVerificationCode(staff.Email, staff.FullName, code); smtpSent = true; }
                        catch { /* SMTP not available — code shown in dialog */ }
                    }

                    using (var dlg = new VerifyEmailDialog(staff.Email, code, smtpSent))
                    {
                        if (dlg.ShowDialog(this) == DialogResult.OK)
                        {
                            // Mark email verified and set approval_status to 'Pending' —
                            // account stays INACTIVE until the Admin approves in the Approval Queue.
                            using (var conn2 = DatabaseManager.Instance.GetConnection())
                            using (var cmd2  = new Npgsql.NpgsqlCommand(
                                "UPDATE users SET email_verified=TRUE, approval_status='Pending' WHERE id=@id", conn2))
                            {
                                cmd2.Parameters.AddWithValue("@id", newUserId.Value);
                                cmd2.ExecuteNonQuery();
                            }
                            _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Email Verified",
                                $"Account '{uname}' for {staff.FullName} — email verified, pending admin approval");
                            MessageBox.Show(
                                $"Email verified successfully.\n\nThe account for {staff.FullName} is now pending Admin approval.\n" +
                                "Go to the Approvals panel to activate the account.",
                                "Pending Approval", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Save failed: " + ex.Message);
            }
        }

        private void ShowError(string msg)
        {
            lblError.Text    = "  ⚠  " + msg;
            lblError.Visible = true;
        }

        private void LoadDepartments()
        {
            cboDepartment.Items.Clear();
            cboDepartment.Items.Add(new Department { Id = 0, Name = "— Select Department —" });
            foreach (var d in _deptRepo.GetAll()) cboDepartment.Items.Add(d);
            cboDepartment.SelectedIndex = 0;
            cboDepartment.DisplayMember = "Name";
        }

        private static string GenerateEmpNumber()
            => $"EMP-{DateTime.Now:yyyy}-{new Random().Next(1000, 9999)}";

        // ── Builder helpers ───────────────────────────────────────────────────

        private static void AddSectionLabel(Panel parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = AppTheme.Primary,
                AutoSize  = true,
                Location  = new Point(x, y)
            });
            parent.Controls.Add(new Panel
            {
                Location  = new Point(x, y + 18),
                Size      = new Size(710, 1),
                BackColor = AppTheme.PrimaryLight
            });
        }

        private static void AddField(Panel parent, string label, int x, int y, int width, out TextBox tb)
        {
            MakeLabel(label, x, y, parent);
            tb = new TextBox
            {
                Location    = new Point(x, y + 22),
                Size        = new Size(width, 36),
                BorderStyle = BorderStyle.FixedSingle,
                Font        = AppTheme.FontBody,
                BackColor   = AppTheme.ContentBg,
                ForeColor   = AppTheme.TextPrimary
            };
            parent.Controls.Add(tb);
        }

        private static void AddComboField(Panel parent, string label, int x, int y, int width, out ComboBox cb)
        {
            MakeLabel(label, x, y, parent);
            cb = new ComboBox
            {
                Location      = new Point(x, y + 22),
                Size          = new Size(width, 36),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody,
                BackColor     = AppTheme.ContentBg,
                FlatStyle     = FlatStyle.Flat
            };
            parent.Controls.Add(cb);
        }

        private static Label MakeLabel(string text, int x, int y, Panel parent)
        {
            var lbl = new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                AutoSize  = true,
                Location  = new Point(x, y)
            };
            parent.Controls.Add(lbl);
            return lbl;
        }
    }
}
