using System;
using System.Collections.Generic;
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
    /// Admin dialog to compose and send broadcast messages to:
    ///   All Candidates | All Managers | All Users | Specific Department
    /// </summary>
    public class BroadcastMessageDialog : Form
    {
        private readonly UserRepository       _userRepo = new UserRepository();
        private readonly DepartmentRepository _deptRepo = new DepartmentRepository();
        private readonly MessageRepository    _msgRepo  = new MessageRepository();

        private ComboBox     cboBroadcastTo, cboDept, cboPriority;
        private TextBox      txtSubject, txtBody;
        private Label        lblError, lblDeptLabel;
        private ModernButton btnSend, btnCancel;

        public BroadcastMessageDialog()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            Text            = "Broadcast Message";
            Size            = new Size(620, 540);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.White;
            Font            = AppTheme.FontBody;

            // ── Header ────────────────────────────────────────────────────────
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = AppTheme.SidebarBg };
            pnlHeader.Controls.Add(new Label
            {
                Text      = "📢  Broadcast Message",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(24, 0, 0, 0)
            });

            // ── Error banner ──────────────────────────────────────────────────
            lblError = new Label
            {
                Location  = new Point(20, 78),
                Size      = new Size(565, 26),
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Danger,
                BackColor = AppTheme.DangerLight,
                Visible   = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(8, 0, 0, 0)
            };

            // ── Body panel (scrollable form area) ─────────────────────────────
            var pnlBody = new Panel
            {
                Location  = new Point(0, 70),
                Size      = new Size(604, 400),
                BackColor = Color.White
            };

            int y = 14;

            // Send To row
            pnlBody.Controls.Add(FieldLabel("Send To *", 20, y));
            cboBroadcastTo = new ComboBox
            {
                Location      = new Point(20, y + 20),
                Size          = new Size(260, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody,
                BackColor     = AppTheme.ContentBg,
                FlatStyle     = FlatStyle.Flat
            };
            cboBroadcastTo.Items.AddRange(new[]
            {
                "All Candidates",
                "All Managers",
                "All Users (Candidates + Managers)",
                "Specific Department"
            });
            cboBroadcastTo.SelectedIndex = 0;
            cboBroadcastTo.SelectedIndexChanged += (s, e) =>
            {
                bool showDept = cboBroadcastTo.SelectedIndex == 3;
                cboDept.Visible      = showDept;
                lblDeptLabel.Visible = showDept;
            };
            pnlBody.Controls.Add(cboBroadcastTo);

            pnlBody.Controls.Add(FieldLabel("Priority", 300, y));
            cboPriority = new ComboBox
            {
                Location      = new Point(300, y + 20),
                Size          = new Size(140, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody,
                BackColor     = AppTheme.ContentBg,
                FlatStyle     = FlatStyle.Flat
            };
            cboPriority.Items.AddRange(new[] { "Normal", "High" });
            cboPriority.SelectedIndex = 0;
            pnlBody.Controls.Add(cboPriority);
            y += 62;

            // Department row (visible only when Specific Department selected)
            lblDeptLabel = FieldLabel("Department *", 20, y);
            lblDeptLabel.Visible = false;
            pnlBody.Controls.Add(lblDeptLabel);

            cboDept = new ComboBox
            {
                Location      = new Point(20, y + 20),
                Size          = new Size(340, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody,
                BackColor     = AppTheme.ContentBg,
                FlatStyle     = FlatStyle.Flat,
                Visible       = false
            };
            LoadDepartments();
            pnlBody.Controls.Add(cboDept);
            y += 62;

            // Subject
            pnlBody.Controls.Add(FieldLabel("Subject *", 20, y));
            txtSubject = new TextBox
            {
                Location    = new Point(20, y + 20),
                Size        = new Size(560, 32),
                BorderStyle = BorderStyle.FixedSingle,
                Font        = AppTheme.FontBody,
                BackColor   = AppTheme.ContentBg
            };
            pnlBody.Controls.Add(txtSubject);
            y += 62;

            // Body
            pnlBody.Controls.Add(FieldLabel("Message Body *", 20, y));
            txtBody = new TextBox
            {
                Location    = new Point(20, y + 20),
                Size        = new Size(560, 130),
                Multiline   = true,
                ScrollBars  = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle,
                Font        = AppTheme.FontBody,
                BackColor   = AppTheme.ContentBg
            };
            pnlBody.Controls.Add(txtBody);
            y += 160;

            pnlBody.Controls.Add(new Label
            {
                Text      = "ℹ  Each recipient gets an individual message record for read-tracking.",
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Info,
                Location  = new Point(20, y),
                AutoSize  = true
            });

            // ── Footer ────────────────────────────────────────────────────────
            var pnlFooter = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 66,
                BackColor = AppTheme.ContentBg
            };
            pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            btnSend = new ModernButton
            {
                Text     = "📢  Send Broadcast",
                Size     = new Size(168, 42),
                Location = new Point(20, 12),
                Variant  = ButtonVariant.Primary
            };
            btnSend.Click += BtnSend_Click;

            btnCancel = new ModernButton
            {
                Text      = "Cancel",
                Size      = new Size(100, 42),
                Location  = new Point(200, 12),
                Variant   = ButtonVariant.Danger,
                ForeColor = Color.White
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            pnlFooter.Controls.AddRange(new Control[] { btnSend, btnCancel });
            Controls.AddRange(new Control[] { pnlHeader, lblError, pnlBody, pnlFooter });
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            { lblError.Text = "  ⚠  Subject is required."; lblError.Visible = true; return; }
            if (string.IsNullOrWhiteSpace(txtBody.Text))
            { lblError.Text = "  ⚠  Message body is required."; lblError.Visible = true; return; }

            List<int> recipients;
            string    rtype;
            string    priority = cboPriority.SelectedItem?.ToString() ?? "Normal";

            switch (cboBroadcastTo.SelectedIndex)
            {
                case 0:
                    recipients = _userRepo.GetUserIdsByRole("Candidate");
                    rtype      = "AllCandidates";
                    break;
                case 1:
                    // "Manager" is the current role value; "Staff" kept for legacy rows pre-migration
                    var mgrs = _userRepo.GetUserIdsByRole("Manager");
                    mgrs.AddRange(_userRepo.GetUserIdsByRole("Staff"));
                    recipients = mgrs;
                    rtype      = "AllManagers";
                    break;
                case 2:
                    var all  = _userRepo.GetUserIdsByRole("Candidate");
                    var mAll = _userRepo.GetUserIdsByRole("Manager");
                    mAll.AddRange(_userRepo.GetUserIdsByRole("Staff"));
                    all.AddRange(mAll);
                    recipients = all;
                    rtype      = "AllUsers";
                    break;
                case 3:
                    if (!(cboDept.SelectedItem is Department dept) || dept.Id == 0)
                    { lblError.Text = "  ⚠  Please select a department."; lblError.Visible = true; return; }
                    recipients = _userRepo.GetUserIdsByDept(dept.Id);
                    rtype      = $"Dept:{dept.Name}";
                    break;
                default:
                    return;
            }

            if (recipients.Count == 0)
            {
                MessageBox.Show("No active recipients found for the selected group.",
                    "No Recipients", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int sent = _msgRepo.SendBroadcast(
                    AppSession.CurrentUser.Id,
                    txtSubject.Text.Trim(),
                    txtBody.Text.Trim(),
                    recipients, rtype, priority);

                _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Broadcast Message",
                    $"Sent '{txtSubject.Text.Trim()}' → {rtype} ({sent} recipients, priority:{priority})");

                MessageBox.Show(
                    $"Broadcast sent to {sent} recipient{(sent == 1 ? "" : "s")} successfully.",
                    "Broadcast Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text    = "  ⚠  Send failed: " + ex.Message;
                lblError.Visible = true;
            }
        }

        private void LoadDepartments()
        {
            cboDept.Items.Clear();
            cboDept.Items.Add(new Department { Id = 0, Name = "— Select Department —" });
            foreach (var d in _deptRepo.GetAll()) cboDept.Items.Add(d);
            cboDept.SelectedIndex = 0;
            cboDept.DisplayMember = "Name";
        }

        private static Label FieldLabel(string text, int x, int y) => new Label
        {
            Text      = text,
            Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = AppTheme.TextSecondary,
            AutoSize  = true,
            Location  = new Point(x, y)
        };
    }
}
