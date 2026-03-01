using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using InternManagementSystem.Data;
using InternManagementSystem.Models;
using InternManagementSystem.Services;
using InternManagementSystem.UI.Controls;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Forms
{
    /// <summary>
    /// Dialog for adding or editing a candidate project assignment.
    /// Supports multi-candidate selection and responsible manager assignment.
    /// Automatically sends project notification messages to candidates and the manager.
    /// </summary>
    public class AddEditProjectDialog : Form
    {
        private readonly Project              _project;
        private readonly bool                 _isEdit;
        private readonly ProjectRepository    _projRepo   = new ProjectRepository();
        private readonly InternRepository     _internRepo = new InternRepository();
        private readonly DepartmentRepository _deptRepo   = new DepartmentRepository();
        private readonly StaffRepository      _staffRepo  = new StaffRepository();
        private readonly UserRepository       _userRepo   = new UserRepository();
        private readonly MessageRepository    _msgRepo    = new MessageRepository();

        private CheckedListBox clbCandidates;
        private ComboBox       cboManager, cboStatus, cboProcessType, cboDept, cboPriorityFlag;
        private TextBox        txtTitle, txtDescription, txtNotes, txtDuration;
        private DateTimePicker dtpStartDate, dtpDueDate;
        private CheckBox       chkStartNA, chkDueNA;
        private NumericUpDown  nudProgress;
        private ProgressBar    pbProgress;
        private Label          lblApprovalInfo;
        private ModernButton   btnSave, btnCancel, btnApprove;

        public AddEditProjectDialog(Project project = null)
        {
            _project = project;
            _isEdit  = project != null;
            BuildUI();
            if (_isEdit) PopulateFields();
        }

        private void BuildUI()
        {
            Text            = _isEdit ? "Edit Project Assignment" : "Assign New Project";
            Size            = new Size(840, 740);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.White;
            Font            = AppTheme.FontBody;

            // ── Title bar ─────────────────────────────────────────────────────
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = AppTheme.SidebarBg };
            var lblHead  = new Label
            {
                Text      = _isEdit ? "✏  Edit Project Assignment" : "📋  Assign New Project",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(24, 0, 0, 0)
            };
            pnlTitle.Controls.Add(lblHead);

            // ── Scrollable body ───────────────────────────────────────────────
            var pnlBody = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
            int lx = 24, rx = 432, y = 16, lw = 380, fw = 366, fw_full = 772;

            // ── Row 1: Candidates (multi-select checklist) ────────────────────
            MkLabel(_isEdit ? "Candidate (assigned)" : "Candidates *  (check one or more)", lx, y, pnlBody);
            clbCandidates = new CheckedListBox
            {
                Location     = new Point(lx, y + 22),
                Size         = new Size(fw_full, 100),
                Font         = AppTheme.FontBody,
                CheckOnClick = true,
                BorderStyle  = BorderStyle.FixedSingle,
                BackColor    = AppTheme.ContentBg
            };
            LoadCandidates();
            pnlBody.Controls.Add(clbCandidates);
            y += 22 + 100 + 14;   // → y = 152

            // ── Row 2: Responsible Manager (left) + Status (right) ────────────
            MkLabel("Responsible Manager", lx, y, pnlBody);
            cboManager = new ComboBox
            {
                Location      = new Point(lx, y + 22),
                Size          = new Size(lw, 36),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody,
                BackColor     = AppTheme.ContentBg
            };
            LoadManagers();
            pnlBody.Controls.Add(cboManager);

            MkLabel("Status *", rx, y, pnlBody);
            cboStatus = new ComboBox
            {
                Location      = new Point(rx, y + 22),
                Size          = new Size(fw, 36),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody
            };
            cboStatus.Items.AddRange(new object[] { "In Progress", "On Hold", "Completed", "Cancelled" });
            cboStatus.SelectedIndex = 0;
            pnlBody.Controls.Add(cboStatus);
            y += 72;   // → y = 224

            // ── Row 3: Project Title (full width) ─────────────────────────────
            MkLabel("Project Title *", lx, y, pnlBody);
            txtTitle = MkTextBox(lx, y + 22, fw_full, pnlBody);
            y += 72;   // → y = 296

            // ── Row 4: Process Type (left) + Department (right) ───────────────
            MkLabel("Software Process Type *", lx, y, pnlBody);
            cboProcessType = new ComboBox
            {
                Location      = new Point(lx, y + 22),
                Size          = new Size(lw, 36),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody
            };
            cboProcessType.Items.AddRange(new object[]
                { "Agile", "Scrum", "Waterfall", "Prototype", "XP (Extreme Programming)", "Kanban" });
            cboProcessType.SelectedIndex = 0;
            pnlBody.Controls.Add(cboProcessType);

            MkLabel("Department", rx, y, pnlBody);
            cboDept = new ComboBox
            {
                Location      = new Point(rx, y + 22),
                Size          = new Size(fw, 36),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody
            };
            LoadDepartments();
            pnlBody.Controls.Add(cboDept);
            y += 72;   // → y = 368

            // ── Row 5: Duration (full width) ──────────────────────────────────
            MkLabel("Duration (from Stakeholders)", lx, y, pnlBody);
            txtDuration = MkTextBox(lx, y + 22, fw_full, pnlBody);
            y += 72;   // → y = 440

            // ── Row 6: Priority Flag ──────────────────────────────────────────
            MkLabel("Priority Flag", lx, y, pnlBody);
            cboPriorityFlag = new ComboBox
            {
                Location      = new Point(lx, y + 22),
                Size          = new Size(lw, 36),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody
            };
            cboPriorityFlag.Items.AddRange(new object[]
            {
                "— None —",
                "🔴  Red  —  Urgent: +2 days granted, prioritise immediately",
                "🟡  Yellow  —  Must be completed and presented at next meeting",
                "🟢  Green  —  Completed! Team will be celebrated and rated"
            });
            cboPriorityFlag.SelectedIndex = 0;
            pnlBody.Controls.Add(cboPriorityFlag);
            pnlBody.Controls.Add(new Label
            {
                Text      = "Candidates see this flag on the right side of their My Projects board.",
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.TextMuted,
                Location  = new Point(rx, y + 30),
                Size      = new Size(fw, 20)
            });
            y += 72;   // → y = 512

            // ── Row 7: Description (full width) ───────────────────────────────
            MkLabel("Description", lx, y, pnlBody);
            txtDescription = new TextBox
            {
                Location    = new Point(lx, y + 22),
                Size        = new Size(fw_full, 80),
                Multiline   = true,
                ScrollBars  = ScrollBars.Vertical,
                Font        = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = AppTheme.ContentBg
            };
            pnlBody.Controls.Add(txtDescription);
            y += 22 + 80 + 14;   // → y = 628

            // ── Row 8: Dates ──────────────────────────────────────────────────
            MkLabel("Start Date", lx, y, pnlBody);
            dtpStartDate = new DateTimePicker
                { Location = new Point(lx, y + 22), Size = new Size(210, 36), Format = DateTimePickerFormat.Short, Font = AppTheme.FontBody };
            chkStartNA = new CheckBox
                { Text = "N/A", Location = new Point(lx + 216, y + 28), AutoSize = true, Font = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary };
            chkStartNA.CheckedChanged += (s, e) => dtpStartDate.Enabled = !chkStartNA.Checked;
            pnlBody.Controls.AddRange(new Control[] { dtpStartDate, chkStartNA });

            MkLabel("Due Date", rx, y, pnlBody);
            dtpDueDate = new DateTimePicker
                { Location = new Point(rx, y + 22), Size = new Size(210, 36), Format = DateTimePickerFormat.Short, Font = AppTheme.FontBody };
            chkDueNA = new CheckBox
                { Text = "N/A", Location = new Point(rx + 216, y + 28), AutoSize = true, Font = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary };
            chkDueNA.CheckedChanged += (s, e) => dtpDueDate.Enabled = !chkDueNA.Checked;
            pnlBody.Controls.AddRange(new Control[] { dtpDueDate, chkDueNA });
            y += 72;   // → y = 700

            // ── Row 9: Progress ───────────────────────────────────────────────
            MkLabel("Progress (%)", lx, y, pnlBody);
            nudProgress = new NumericUpDown
            {
                Location    = new Point(lx, y + 22),
                Size        = new Size(90, 36),
                Minimum     = 0,
                Maximum     = 100,
                Font        = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle
            };
            nudProgress.ValueChanged += (s, e) => pbProgress.Value = (int)nudProgress.Value;
            pbProgress = new ProgressBar
            {
                Location = new Point(lx + 100, y + 28),
                Size     = new Size(260, 22),
                Minimum  = 0,
                Maximum  = 100,
                Value    = 0,
                Style    = ProgressBarStyle.Continuous
            };
            pnlBody.Controls.AddRange(new Control[] { nudProgress, pbProgress });
            y += 72;   // → y = 772

            // ── Row 10: Notes ─────────────────────────────────────────────────
            MkLabel("Notes", lx, y, pnlBody);
            txtNotes = new TextBox
            {
                Location    = new Point(lx, y + 22),
                Size        = new Size(fw_full, 60),
                Multiline   = true,
                ScrollBars  = ScrollBars.Vertical,
                Font        = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = AppTheme.ContentBg
            };
            pnlBody.Controls.Add(txtNotes);
            y += 22 + 60 + 10;   // → y = 864

            // Approval banner (visible in edit mode when approved)
            lblApprovalInfo = new Label
            {
                Location  = new Point(lx, y),
                Size      = new Size(fw_full, 26),
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Success,
                BackColor = AppTheme.SuccessLight,
                Visible   = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(8, 0, 0, 0)
            };
            pnlBody.Controls.Add(lblApprovalInfo);

            // ── Footer (always visible) ───────────────────────────────────────
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = AppTheme.ContentBg };
            pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            btnSave = new ModernButton
            {
                Text     = _isEdit ? "Save Changes" : "Assign Project",
                Size     = new Size(160, 44),
                Location = new Point(24, 14),
                Variant  = ButtonVariant.Primary
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new ModernButton
            {
                Text      = "Cancel",
                Size      = new Size(100, 44),
                Location  = new Point(196, 14),
                Variant   = ButtonVariant.Danger,
                ForeColor = Color.White
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            btnApprove = new ModernButton
            {
                Text    = "✔ Approve Completion",
                Size    = new Size(200, 44),
                Location = new Point(316, 14),
                Variant = ButtonVariant.Success,
                Visible = false
            };
            btnApprove.Click += BtnApprove_Click;

            var lblCopy = new Label
            {
                Text      = "© 2026 Thabang Maleka. All rights reserved.",
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = AppTheme.TextMuted,
                AutoSize  = true,
                Location  = new Point(560, 28)
            };

            pnlFooter.Controls.AddRange(new Control[] { btnSave, btnCancel, btnApprove, lblCopy });

            // Correct docking: Fill first (high index → processed last), Bottom second, Top last (index 0 → first)
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTitle);

            if (_isEdit && AppSession.CanApprove && !(_project?.IsApproved ?? true))
                btnApprove.Visible = true;
        }

        // ── Data loaders ──────────────────────────────────────────────────────

        private void LoadCandidates()
        {
            clbCandidates.Items.Clear();
            foreach (var i in _internRepo.GetAll())
                clbCandidates.Items.Add(new InternItem(i.Id, i.UserId, i.FullName));
            if (_isEdit) clbCandidates.Enabled = false;
        }

        private void LoadManagers()
        {
            cboManager.Items.Clear();
            cboManager.Items.Add(new StaffItem(0, null, "— None / Not Assigned —"));
            // Only show managers with a linked FullControl account (have all rights)
            foreach (var s in _staffRepo.GetFullControlManagers())
                cboManager.Items.Add(new StaffItem(s.Id, s.UserId, s.FullName));
            cboManager.SelectedIndex = 0;
        }

        private void LoadDepartments()
        {
            cboDept.Items.Clear();
            cboDept.Items.Add(new Department { Id = 0, Name = "— None / General —" });
            foreach (var d in _deptRepo.GetAll())
                cboDept.Items.Add(d);
            cboDept.DisplayMember = "Name";
            cboDept.SelectedIndex = 0;
        }

        // ── Populate for edit mode ────────────────────────────────────────────

        private void PopulateFields()
        {
            // Pre-check the current candidate (list is disabled in edit mode)
            for (int i = 0; i < clbCandidates.Items.Count; i++)
                if (((InternItem)clbCandidates.Items[i]).Id == _project.InternId)
                    { clbCandidates.SetItemChecked(i, true); break; }

            txtTitle.Text       = _project.Title;
            txtDescription.Text = _project.Description;
            txtNotes.Text       = _project.Notes;
            txtDuration.Text    = _project.Duration ?? "";
            nudProgress.Value   = _project.Progress;
            pbProgress.Value    = _project.Progress;

            foreach (var item in cboProcessType.Items)
                if (item.ToString() == _project.ProcessType) { cboProcessType.SelectedItem = item; break; }

            if (_project.DeptId.HasValue)
                foreach (Department d in cboDept.Items)
                    if (d.Id == _project.DeptId.Value) { cboDept.SelectedItem = d; break; }

            if (_project.ManagerId.HasValue)
                for (int i = 0; i < cboManager.Items.Count; i++)
                    if (((StaffItem)cboManager.Items[i]).Id == _project.ManagerId.Value)
                        { cboManager.SelectedIndex = i; break; }

            for (int i = 0; i < cboStatus.Items.Count; i++)
                if (cboStatus.Items[i].ToString() == _project.Status) { cboStatus.SelectedIndex = i; break; }

            if (_project.StartDate.HasValue) dtpStartDate.Value = _project.StartDate.Value;
            else chkStartNA.Checked = true;

            if (_project.DueDate.HasValue) dtpDueDate.Value = _project.DueDate.Value;
            else chkDueNA.Checked = true;

            if (!string.IsNullOrEmpty(_project.PriorityFlag))
            {
                int idx = _project.PriorityFlag == "Red"    ? 1
                        : _project.PriorityFlag == "Yellow" ? 2
                        : _project.PriorityFlag == "Green"  ? 3 : 0;
                cboPriorityFlag.SelectedIndex = idx;
            }

            if (_project.IsApproved)
            {
                lblApprovalInfo.Text    = $"  ✔  Approved by {_project.ApprovedByName} on {_project.ApprovedAt:dd MMM yyyy HH:mm}";
                lblApprovalInfo.Visible = true;
                btnApprove.Visible      = false;
            }
        }

        // ── Save / Assign ─────────────────────────────────────────────────────

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var selectedItems = clbCandidates.CheckedItems.Cast<InternItem>().ToList();
            if (!_isEdit && selectedItems.Count == 0)
                { ShowError("Please select at least one candidate."); return; }
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
                { ShowError("Project title is required."); return; }

            var dept   = cboDept.SelectedItem as Department;
            var mgrItm = cboManager.SelectedItem as StaffItem;
            int? mgrId = mgrItm != null && mgrItm.Id > 0 ? mgrItm.Id : (int?)null;

            string priorityFlag = cboPriorityFlag.SelectedIndex == 1 ? "Red"
                                : cboPriorityFlag.SelectedIndex == 2 ? "Yellow"
                                : cboPriorityFlag.SelectedIndex == 3 ? "Green" : null;

            var template = new Project
            {
                Title        = txtTitle.Text.Trim(),
                Description  = txtDescription.Text.Trim(),
                StartDate    = chkStartNA.Checked ? (DateTime?)null : dtpStartDate.Value.Date,
                DueDate      = chkDueNA.Checked   ? (DateTime?)null : dtpDueDate.Value.Date,
                Status       = cboStatus.SelectedItem?.ToString() ?? "In Progress",
                Progress     = (int)nudProgress.Value,
                Notes        = txtNotes.Text.Trim(),
                ProcessType  = cboProcessType.SelectedItem?.ToString() ?? "Agile",
                Duration     = txtDuration.Text.Trim(),
                DeptId       = dept != null && dept.Id > 0 ? dept.Id : (int?)null,
                ManagerId    = mgrId,
                PriorityFlag = priorityFlag
            };

            try
            {
                if (_isEdit)
                {
                    template.Id       = _project.Id;
                    template.InternId = _project.InternId;
                    _projRepo.Update(template);
                    _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Edit Project",
                        $"Updated project '{template.Title}' for candidate ID {template.InternId}");
                }
                else
                {
                    string candidateNames = string.Join(", ", selectedItems.Select(x => x.Name));
                    string mgrName        = mgrItm != null && mgrItm.Id > 0 ? mgrItm.Name : "Not Assigned";
                    var    candidateUserIds = new List<int>();

                    foreach (var item in selectedItems)
                    {
                        _projRepo.Create(new Project
                        {
                            InternId     = item.Id,
                            Title        = template.Title,
                            Description  = template.Description,
                            StartDate    = template.StartDate,
                            DueDate      = template.DueDate,
                            Status       = template.Status,
                            Progress     = template.Progress,
                            Notes        = template.Notes,
                            ProcessType  = template.ProcessType,
                            Duration     = template.Duration,
                            DeptId       = template.DeptId,
                            ManagerId    = template.ManagerId,
                            PriorityFlag = template.PriorityFlag
                        });
                        _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Assign Project",
                            $"Assigned '{template.Title}' to candidate ID {item.Id}");
                        if (item.UserId.HasValue)
                            candidateUserIds.Add(item.UserId.Value);
                    }

                    // ── Notify candidates ──────────────────────────────────────
                    int senderId = AppSession.CurrentUser?.Id ?? 0;
                    if (candidateUserIds.Count > 0)
                    {
                        _msgRepo.SendBroadcast(
                            senderId,
                            $"New Project Assigned: {template.Title}",
                            BuildCandidateMessage(template, mgrName, candidateNames),
                            candidateUserIds, "Project", "High");
                    }

                    // ── Notify responsible manager ─────────────────────────────
                    if (mgrItm != null && mgrItm.UserId.HasValue)
                    {
                        _msgRepo.SendBroadcast(
                            senderId,
                            $"[Manager] Project Assignment: {template.Title}",
                            BuildManagerMessage(template, candidateNames),
                            new List<int> { mgrItm.UserId.Value }, "Project", "Normal");
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { ShowError("Save failed: " + ex.Message); }
        }

        // ── Message body builders ─────────────────────────────────────────────

        private static string BuildCandidateMessage(Project p, string managerName, string allCandidates)
        {
            string start = p.StartDate.HasValue ? p.StartDate.Value.ToString("dd MMM yyyy") : "TBD";
            string due   = p.DueDate.HasValue   ? p.DueDate.Value.ToString("dd MMM yyyy")   : "TBD";
            return "Dear Candidate,\n\n"
                 + "You have been assigned a new project. Please log in and visit your My Projects board to view your tasks and begin working.\n\n"
                 + $"Project Title : {p.Title}\n"
                 + $"Description   : {(string.IsNullOrWhiteSpace(p.Description) ? "—" : p.Description)}\n"
                 + $"Status        : {p.Status}\n"
                 + $"Start Date    : {start}\n"
                 + $"Due Date      : {due}\n"
                 + $"Duration      : {(string.IsNullOrWhiteSpace(p.Duration) ? "—" : p.Duration)}\n"
                 + $"Manager       : {managerName}\n\n"
                 + "— CMS Administration";
        }

        private static string BuildManagerMessage(Project p, string candidateNames)
        {
            string start = p.StartDate.HasValue ? p.StartDate.Value.ToString("dd MMM yyyy") : "TBD";
            string due   = p.DueDate.HasValue   ? p.DueDate.Value.ToString("dd MMM yyyy")   : "TBD";
            return "Dear Manager,\n\n"
                 + "You have been designated as the Responsible Manager for the following project.\n\n"
                 + $"Project Title      : {p.Title}\n"
                 + $"Description        : {(string.IsNullOrWhiteSpace(p.Description) ? "—" : p.Description)}\n"
                 + $"Status             : {p.Status}\n"
                 + $"Start Date         : {start}\n"
                 + $"Due Date           : {due}\n"
                 + $"Duration           : {(string.IsNullOrWhiteSpace(p.Duration) ? "—" : p.Duration)}\n"
                 + $"Assigned Candidates: {candidateNames}\n\n"
                 + "Please log in to monitor candidate progress and provide guidance.\n\n"
                 + "— CMS Administration";
        }

        // ── Approve completion ────────────────────────────────────────────────

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Approve project completion for '{_project.Title}'?\nThis will mark the project as Completed.",
                "Confirm Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int? staffId = null;
            try
            {
                // Try to find a linked staff record for the approver
                using (var conn = DatabaseManager.Instance.GetConnection())
                using (var cmd  = new Npgsql.NpgsqlCommand("SELECT id FROM staff WHERE user_id = @uid LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", AppSession.CurrentUser.Id);
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        staffId = Convert.ToInt32(result);
                }

                // Non-admin users must have a linked staff record
                if (!staffId.HasValue && AppSession.CurrentUser?.Role != "Admin")
                {
                    MessageBox.Show("Your account is not linked to a staff record.\nPlease link your account to a staff member to approve.",
                        "Cannot Approve", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Admin can approve directly (staffId may be null — approverUserId captures the admin)
                _projRepo.Approve(_project.Id, staffId, AppSession.CurrentUser.Id);
                _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Approve Project",
                    $"Approved project '{_project.Title}' (ID {_project.Id})");

                MessageBox.Show("Project approved successfully!", "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Approval failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────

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

        // ── Private wrapper types ─────────────────────────────────────────────

        private class InternItem
        {
            public int    Id     { get; }
            public int?   UserId { get; }
            public string Name   { get; }
            public InternItem(int id, int? userId, string name) { Id = id; UserId = userId; Name = name; }
            public override string ToString() => Name;
        }

        private class StaffItem
        {
            public int    Id     { get; }
            public int?   UserId { get; }
            public string Name   { get; }
            public StaffItem(int id, int? userId, string name) { Id = id; UserId = userId; Name = name; }
            public override string ToString() => Name;
        }
    }
}
