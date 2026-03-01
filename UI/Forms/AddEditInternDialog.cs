/*
 * Intern Management System
 * © 2026 Thabang Maleka. All rights reserved.
 */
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
    public class AddEditInternDialog : Form
    {
        private readonly Intern               _intern;
        private readonly bool                 _isEdit;
        private readonly InternRepository     _internRepo = new InternRepository();
        private readonly DepartmentRepository _deptRepo   = new DepartmentRepository();
        private readonly StaffRepository      _staffRepo  = new StaffRepository();
        private readonly UserRepository       _userRepo   = new UserRepository();

        // Basic info
        private TextBox  txtInternNo, txtFirstName, txtLastName, txtEmail, txtPhone;
        // Academic
        private TextBox  txtUniversity, txtFieldOfStudy;
        private ComboBox cboQualification;
        // Career
        private ComboBox cboDivision;
        private TextBox  txtSkills;
        // Organisation
        private ComboBox cboDepartment, cboSupervisor, cboStatus;
        // Dates
        private DateTimePicker dtpStartDate, dtpEndDate;
        private CheckBox       chkEndDateNA;
        // Notes
        private TextBox  txtNotes;
        // Login credentials
        private TextBox  txtUsername, txtPassword;
        // Footer
        private ModernButton btnSave, btnCancel;
        private Label        lblTitle, lblError;

        private static readonly string[] Divisions =
        {
            "— Select Division —",
            "Software Development",
            "Data Science & Analytics",
            "Information Technology",
            "Business Analysis",
            "Finance & Accounting",
            "Human Resources",
            "Marketing & Communications",
            "Operations Management",
            "Project Management",
            "Legal & Compliance",
            "Customer Service",
            "Engineering",
            "Research & Development",
            "Other"
        };

        public AddEditInternDialog(Intern intern = null)
        {
            _intern = intern;
            _isEdit = intern != null;
            BuildUI();
            if (_isEdit) PopulateFields();
        }

        private void BuildUI()
        {
            this.Text            = _isEdit ? "Edit Candidate Record" : "Register New Candidate";
            this.Size            = new Size(840, 760);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.BackColor       = Color.White;
            this.Font            = AppTheme.FontBody;

            // Title bar
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = AppTheme.SidebarBg };
            lblTitle = new Label
            {
                Text      = _isEdit ? "✏   Edit Candidate Record" : "🎓   Register New Candidate",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(24, 0, 0, 0)
            };
            pnlTitle.Controls.Add(lblTitle);

            // Error banner
            lblError = new Label
            {
                Location  = new Point(24, 78),
                Size      = new Size(776, 30),
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Danger,
                BackColor = AppTheme.DangerLight,
                Visible   = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(10, 0, 0, 0)
            };

            // Scrollable body — Dock=Fill so it always stays between title and footer
            var pnlBody = new Panel
            {
                Dock       = DockStyle.Fill,
                AutoScroll = true,
                BackColor  = Color.White
            };

            int lx = 24, rx = 428, y = 18;
            const int lw = 370, fw = 370;

            // ── Identification ────────────────────────────────────────────────
            AddSectionLabel(pnlBody, "IDENTIFICATION", lx, y); y += 26;

            AddField(pnlBody, "Candidate Number *", lx, y, lw, out txtInternNo);
            txtInternNo.Text = _isEdit ? "" : GenerateInternNumber();
            AddComboField(pnlBody, "Status *", rx, y, fw, out cboStatus,
                new[] { "Active", "Completed", "Terminated" });
            y += 72;

            AddField(pnlBody, "First Name *", lx, y, lw, out txtFirstName);
            AddField(pnlBody, "Last Name *",  rx, y, fw, out txtLastName);
            y += 72;

            AddField(pnlBody, "Email Address", lx, y, lw, out txtEmail);
            AddField(pnlBody, "Phone Number",  rx, y, fw, out txtPhone);
            y += 82;

            // ── Academic Background ───────────────────────────────────────────
            AddSectionLabel(pnlBody, "ACADEMIC BACKGROUND", lx, y); y += 26;

            AddField(pnlBody, "University / Institution", lx, y, lw, out txtUniversity);
            AddField(pnlBody, "Field of Study",           rx, y, fw, out txtFieldOfStudy);
            y += 72;

            AddComboField(pnlBody, "Qualification", lx, y, lw, out cboQualification,
                new[] { "Certificate", "Diploma", "Bachelor's Degree", "Honours", "Master's", "Doctorate", "Other" });
            y += 82;

            // ── Career Division & Skills ──────────────────────────────────────
            AddSectionLabel(pnlBody, "CAREER DIVISION & SKILLS", lx, y); y += 26;

            AddComboField(pnlBody, "Division  (Career track / business unit) *",
                lx, y, lw + fw + 34, out cboDivision, Divisions);
            y += 72;

            MakeLabel("Skills  (comma-separated — e.g.  Python, SQL, Communication, Teamwork)", lx, y, pnlBody);
            txtSkills = new TextBox
            {
                Location    = new Point(lx, y + 22),
                Size        = new Size(lw + fw + 34, 70),
                Multiline   = true,
                ScrollBars  = ScrollBars.Vertical,
                Font        = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = AppTheme.ContentBg
            };
            pnlBody.Controls.Add(txtSkills);
            y += 102;

            // ── Organisation ──────────────────────────────────────────────────
            AddSectionLabel(pnlBody, "ORGANISATION", lx, y); y += 26;

            AddComboField(pnlBody, "Department", lx, y, lw, out cboDepartment);
            AddComboField(pnlBody, "Supervisor  (responsible Manager)", rx, y, fw, out cboSupervisor);
            LoadDepartments();
            LoadSupervisors();
            y += 82;

            // ── Programme Dates ───────────────────────────────────────────────
            AddSectionLabel(pnlBody, "PROGRAMME DATES", lx, y); y += 26;

            MakeLabel("Start Date", lx, y, pnlBody);
            dtpStartDate = new DateTimePicker
            {
                Location = new Point(lx, y + 22),
                Size     = new Size(lw, 36),
                Format   = DateTimePickerFormat.Short,
                Font     = AppTheme.FontBody
            };
            pnlBody.Controls.Add(dtpStartDate);

            MakeLabel("End Date", rx, y, pnlBody);
            dtpEndDate = new DateTimePicker
            {
                Location = new Point(rx, y + 22),
                Size     = new Size(fw - 100, 36),
                Format   = DateTimePickerFormat.Short,
                Font     = AppTheme.FontBody
            };
            chkEndDateNA = new CheckBox
            {
                Text      = "N/A",
                Location  = new Point(rx + fw - 88, y + 28),
                AutoSize  = true,
                Font      = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary
            };
            chkEndDateNA.CheckedChanged += (s, e) => dtpEndDate.Enabled = !chkEndDateNA.Checked;
            pnlBody.Controls.AddRange(new Control[] { dtpEndDate, chkEndDateNA });
            y += 82;

            // ── Notes ─────────────────────────────────────────────────────────
            MakeLabel("Notes / Additional Information", lx, y, pnlBody);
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

            // ── Login Credentials ─────────────────────────────────────────────
            AddSectionLabel(pnlBody, "LOGIN CREDENTIALS", lx, y); y += 26;

            bool hasAccount = _isEdit && _intern?.UserId.HasValue == true;

            AddField(pnlBody, "Username *", lx, y, lw, out txtUsername);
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

            // ── Candidate Access Rights panel (always visible, read-only info) ─
            var pnlRights = new Panel
            {
                Location    = new Point(lx, y),
                Size        = new Size(lw + fw + 34, 118),
                BackColor   = Color.FromArgb(236, 252, 243),
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlRights.Controls.Add(new Label
            {
                Text      = "🔒  Candidate Access Rights  (auto-assigned — Read Only)",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 128, 61),
                Location  = new Point(10, 8),
                AutoSize  = true
            });

            pnlRights.Controls.Add(new Label
            {
                Text =
                    "✓  View own candidate profile and programme details\r\n" +
                    "✓  Browse department information\r\n" +
                    "✓  Send and receive internal messages\r\n" +
                    "✓  View My Projects board (Kanban tasks)\r\n" +
                    "✗  Cannot access Dashboard, Manager records, Reports or DB Schema\r\n" +
                    "✗  Cannot modify or delete any records",
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = AppTheme.TextSecondary,
                Location  = new Point(10, 30),
                Size      = new Size(lw + fw + 14, 82),
                AutoSize  = false
            });

            pnlBody.Controls.Add(pnlRights);
            y += 128;

            string noteText = hasAccount
                ? "ℹ  This candidate already has a linked system account. Use Manage Users to update credentials."
                : "ℹ  Leave Username blank to register without a system account. Role: Candidate (Read Only).";

            var lblCredNote = new Label
            {
                Text      = noteText,
                Font      = AppTheme.FontBodySmall,
                ForeColor = hasAccount ? AppTheme.Success : AppTheme.Info,
                Location  = new Point(lx, y),
                Size      = new Size(lw + fw + 34, 22)
            };
            pnlBody.Controls.Add(lblCredNote);

            // ── Footer ────────────────────────────────────────────────────────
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
                Text     = _isEdit ? "Save Changes" : "Register Candidate",
                Size     = new Size(185, 44),
                Location = new Point(24, 13),
                Variant  = ButtonVariant.Primary,
                Font     = new Font("Segoe UI", 10f)
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new ModernButton
            {
                Text      = "Cancel",
                Size      = new Size(110, 44),
                Location  = new Point(220, 13),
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
                Location  = new Point(545, 26)
            };

            pnlFooter.Controls.AddRange(new Control[] { btnSave, btnCancel, lblCopyright });
            // Docking order matters: Top → Bottom → Fill, then fixed-position controls on top
            this.Controls.Add(pnlTitle);    // Dock=Top
            this.Controls.Add(pnlFooter);   // Dock=Bottom  ← always visible at bottom
            this.Controls.Add(pnlBody);     // Dock=Fill    ← scrolls between title & footer
            this.Controls.Add(lblError);    // no dock, floats over body when visible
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
            txtInternNo.Text     = _intern.InternNumber;
            txtFirstName.Text    = _intern.FirstName;
            txtLastName.Text     = _intern.LastName;
            txtEmail.Text        = _intern.Email;
            txtPhone.Text        = _intern.Phone;
            txtUniversity.Text   = _intern.University;
            txtFieldOfStudy.Text = _intern.FieldOfStudy;
            txtSkills.Text       = _intern.Skills;
            txtNotes.Text        = _intern.Notes;

            cboStatus.SelectedItem        = _intern.Status;
            cboQualification.SelectedItem = _intern.Qualification;

            if (!string.IsNullOrEmpty(_intern.Division))
                for (int i = 0; i < cboDivision.Items.Count; i++)
                    if (cboDivision.Items[i].ToString() == _intern.Division)
                    { cboDivision.SelectedIndex = i; break; }

            if (_intern.DepartmentId.HasValue)
                foreach (Department d in cboDepartment.Items)
                    if (d.Id == _intern.DepartmentId.Value) { cboDepartment.SelectedItem = d; break; }

            if (_intern.SupervisorId.HasValue)
                foreach (Staff s in cboSupervisor.Items)
                    if (s.Id == _intern.SupervisorId.Value) { cboSupervisor.SelectedItem = s; break; }

            if (_intern.StartDate.HasValue) dtpStartDate.Value = _intern.StartDate.Value;
            if (_intern.EndDate.HasValue)   dtpEndDate.Value   = _intern.EndDate.Value;
            else chkEndDateNA.Checked = true;

            if (_intern.UserId.HasValue)
            {
                var user = _userRepo.GetById(_intern.UserId.Value);
                if (user != null)
                    txtUsername.Text = user.Username;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            if (string.IsNullOrWhiteSpace(txtInternNo.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowError("Candidate Number, First Name and Last Name are required fields.");
                return;
            }

            // Email domain validation
            string emailVal = txtEmail.Text.Trim().ToLower();
            if (!string.IsNullOrWhiteSpace(emailVal))
            {
                if (!emailVal.EndsWith("@gmail.com") && !emailVal.EndsWith("@gijima.com"))
                {
                    ShowError("Email must end with @gmail.com or @gijima.com.");
                    return;
                }
            }

            bool hasAccount = _isEdit && _intern?.UserId.HasValue == true;

            // Validate credentials if username is provided and no account exists yet
            bool wantAccount = !string.IsNullOrWhiteSpace(txtUsername.Text) && !hasAccount;
            if (wantAccount)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length < 6)
                {
                    ShowError("Password must be at least 6 characters to create a login account.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(emailVal))
                {
                    ShowError("An email address is required to create a login account.");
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

            // ── Resolve FK values — placeholder items (Id=0) must become NULL ──
            var selectedDept = cboDepartment.SelectedItem as Department;
            var selectedSup  = cboSupervisor.SelectedItem as Staff;
            int? deptId = (selectedDept != null && selectedDept.Id > 0) ? selectedDept.Id : (int?)null;
            int? supId  = (selectedSup  != null && selectedSup.Id  > 0) ? selectedSup.Id  : (int?)null;

            string division = cboDivision.SelectedIndex > 0
                ? cboDivision.SelectedItem?.ToString() : null;

            var intern = new Intern
            {
                InternNumber  = txtInternNo.Text.Trim(),
                FirstName     = txtFirstName.Text.Trim(),
                LastName      = txtLastName.Text.Trim(),
                Email         = txtEmail.Text.Trim(),
                Phone         = txtPhone.Text.Trim(),
                University    = txtUniversity.Text.Trim(),
                FieldOfStudy  = txtFieldOfStudy.Text.Trim(),
                Qualification = cboQualification.SelectedItem?.ToString() ?? "",
                Division      = division,
                Skills        = txtSkills.Text.Trim(),
                DepartmentId  = deptId,
                SupervisorId  = supId,
                StartDate     = dtpStartDate.Value.Date,
                EndDate       = chkEndDateNA.Checked ? (DateTime?)null : dtpEndDate.Value.Date,
                Status        = cboStatus.SelectedItem?.ToString() ?? "Active",
                Notes         = txtNotes.Text.Trim()
            };

            try
            {
                int internId;
                if (_isEdit)
                {
                    intern.Id = _intern.Id;
                    _internRepo.Update(intern);
                    internId = _intern.Id;
                    _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Edit Candidate",
                        $"Updated {intern.FullName} ({intern.InternNumber})");
                }
                else
                {
                    internId = _internRepo.Create(intern);
                    _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Create Candidate",
                        $"Registered {intern.FullName} ({intern.InternNumber})");
                }

                // Create login account if a username was provided and no account exists yet
                if (wantAccount)
                {
                    string uname = txtUsername.Text.Trim().ToLower();

                    // Admin/Manager-created accounts are activated immediately — no email
                    // verification step needed since the account is being created on behalf
                    // of the candidate by a trusted staff member.
                    int userId = _userRepo.Create(new User
                    {
                        Username    = uname,
                        Email       = intern.Email,
                        Role        = "Candidate",
                        AccessLevel = "ReadOnly",
                        IsActive    = true
                    }, txtPassword.Text);

                    // Mark as fully approved right away
                    using (var conn2 = DatabaseManager.Instance.GetConnection())
                    using (var cmd2  = new Npgsql.NpgsqlCommand(
                        "UPDATE users SET email_verified=TRUE, approval_status='Approved', " +
                        "approved_by=@ab, approved_at=CURRENT_TIMESTAMP WHERE id=@id", conn2))
                    {
                        cmd2.Parameters.AddWithValue("@ab", AppSession.CurrentUser?.Id ?? (object)DBNull.Value);
                        cmd2.Parameters.AddWithValue("@id", userId);
                        cmd2.ExecuteNonQuery();
                    }

                    // Link the user record to the intern record
                    using (var conn = DatabaseManager.Instance.GetConnection())
                    using (var cmd  = new Npgsql.NpgsqlCommand(
                        "UPDATE interns SET user_id = @uid WHERE id = @iid", conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        cmd.Parameters.AddWithValue("@iid", internId);
                        cmd.ExecuteNonQuery();
                    }

                    _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Grant Candidate Access",
                        $"Created and activated login '{uname}' (ReadOnly) for {intern.FullName}");

                    MessageBox.Show(
                        $"Login account created successfully for {intern.FullName}.\n\n" +
                        $"Username: {uname}\n" +
                        "The candidate can now sign in immediately.",
                        "Account Activated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Save failed: " + ex.Message);
            }
        }

        private void LoadDepartments()
        {
            cboDepartment.Items.Clear();
            cboDepartment.Items.Add(new Department { Id = 0, Name = "— Select Department —" });
            foreach (var d in _deptRepo.GetAll()) cboDepartment.Items.Add(d);
            cboDepartment.SelectedIndex = 0;
            cboDepartment.DisplayMember = "Name";
        }

        private void LoadSupervisors()
        {
            cboSupervisor.Items.Clear();
            cboSupervisor.Items.Add(new Staff { Id = 0, FirstName = "—", LastName = "No Supervisor" });
            foreach (var s in _staffRepo.GetAll(true)) cboSupervisor.Items.Add(s);
            cboSupervisor.SelectedIndex = 0;
            cboSupervisor.DisplayMember = "FullName";
        }

        private void ShowError(string msg)
        {
            lblError.Text    = "  ⚠   " + msg;
            lblError.Visible = true;
        }

        private static string GenerateInternNumber() =>
            $"INT-{DateTime.Now:yyyyMMdd}-{new Random().Next(100, 999)}";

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
                Size      = new Size(782, 1),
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

        private static void AddComboField(Panel parent, string label, int x, int y, int width,
                                          out ComboBox cb, string[] items = null)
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
            if (items != null) cb.Items.AddRange(items);
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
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
