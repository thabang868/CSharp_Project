using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using InternManagementSystem.UI.Controls;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Forms
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Layout regions ────────────────────────────────────────────────────
        private Panel pnlSidebar, pnlHeader, pnlContent;

        // ── Sidebar controls ──────────────────────────────────────────────────
        private Label  lblLogo, lblLogoSub;
        private Button btnNavDashboard, btnNavInterns, btnNavStaff, btnNavDepts,
                       btnNavReports, btnNavSchema, btnNavLogout,
                       btnNavMessages, btnNavMyProjects;
        private Label  lblUserName, lblUserRole;
        private Panel  pnlUserInfo;

        // ── Header controls ───────────────────────────────────────────────────
        private Label lblPageTitle;

        // ── Content panels ────────────────────────────────────────────────────
        private Panel pnlDashboardContent, pnlInternContent, pnlStaffContent,
                      pnlDeptContent, pnlReportsContent, pnlSchemaContent,
                      pnlMessagesContent, pnlMyProjectsContent;

        // ── Dashboard widgets ─────────────────────────────────────────────────
        private ListView lvActivity;
        private Chart    chartDivision, chartDepts;
        private Label    lblUnreadBanner;

        // ── Candidate panel controls ──────────────────────────────────────────
        private DataGridView dgvInterns;
        private TextBox      txtInternSearch;
        private ComboBox     cboInternDept;
        private ModernButton btnAddIntern, btnEditIntern, btnDeleteIntern, btnGrantCandidateAccess, btnChangeCredentials;
        private Label        lblInternCount;

        // ── Manager (Staff) panel controls ────────────────────────────────────
        private DataGridView dgvStaff;
        private TextBox      txtStaffSearch;
        private ComboBox     cboStaffDept;
        private ModernButton btnAddStaff, btnEditStaff, btnDeleteStaff, btnGrantAccess, btnChangeCredentialsMgr;
        private Label        lblStaffCount;

        // ── Department panel controls ─────────────────────────────────────────
        private DataGridView dgvDepts;
        private ModernButton btnAddDept, btnEditDept, btnDeleteDept;
        private Label        lblDeptCount;

        // ── Technology Toolbox (inside dept panel) ────────────────────────────
        private DataGridView dgvDeptTools;
        private ComboBox     cboDeptToolLevel;
        private Label        lblToolsHeader;

        // ── Reports panel controls ────────────────────────────────────────────
        private DataGridView dgvPerformance, dgvProjects;
        private Label        lblPerfCount, lblProjCount;
        private ModernButton btnAddProject, btnEditProject, btnDeleteProject, btnApproveProject;

        // ── Messages panel controls (conversation-thread design) ─────────────
        private Panel           pnlMsgLeft;
        private Panel           pnlMsgRight;
        private Panel           pnlThreadHeader;
        private Panel           pnlNoConvSelected;
        private Panel           pnlThreadView;
        private FlowLayoutPanel flpConversations;
        private RichTextBox     rtbThread;
        private Panel           pnlReplyArea;
        private TextBox         txtMsgReplyInput;
        private ModernButton    btnMsgSendReply;
        private ModernButton    btnMsgCompose;
        private Label           lblMsgCount;

        // ── Kanban (My Projects) panel controls ───────────────────────────────
        private FlowLayoutPanel flpDoing, flpDone;
        private Label           lblDoingCount, lblDoneCount;
        private ModernButton    btnAddTask;
        private Panel           pnlProjectFlags;    // right-side flag sidebar
        private FlowLayoutPanel flpProjectFlags;

        // ── Approval Queue panel controls ─────────────────────────────────────
        private Panel        pnlApprovalsContent;
        private DataGridView dgvApprovals;
        private ModernButton btnApproveUser, btnRejectUser, btnReqCorrection;
        private Label        lblApprovalCount;
        private Button       btnNavApprovals;

        // ── Audit Trail panel controls ────────────────────────────────────────
        private Panel        pnlAuditContent;
        private DataGridView dgvAuditLog;
        private TextBox      txtAuditSearch;
        private DateTimePicker dtpAuditFrom, dtpAuditTo;
        private ModernButton btnAuditFilter;
        private Label        lblAuditCount;
        private Button       btnNavAudit;

        // ── Broadcast button (Messages panel) ─────────────────────────────────
        private ModernButton btnMsgBroadcast;

        // ── Dashboard: Meeting Readiness board ───────────────────────────────
        private Panel           pnlMeetingBoard;
        private FlowLayoutPanel flpMeetRed, flpMeetYellow, flpMeetGreen;

        // ── Dashboard: Risk Alerts ────────────────────────────────────────────
        private Panel           pnlRiskAlerts;
        private FlowLayoutPanel flpRiskItems;

        // ── Schema panel (type selector + dual canvases) ───────────────────────
        private ComboBox cboSchemaType;
        private Label    lblSchemaHead, lblSchemaSub;
        private Panel    pnlErdCanvas, pnlStarCanvas;

        // ── AI Innovation Hub panel ────────────────────────────────────────────
        private Panel       pnlInnovationContent;
        private Button      btnNavInnovation;
        private RichTextBox rtbAiInsights;
        private ModernButton btnGetInsights;
        private Label       lblInsightsStatus;

        // ── Real-time polling timer ────────────────────────────────────────────
        private System.Windows.Forms.Timer _liveTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text        = "Candidate Management System";
            this.MinimumSize = new Size(1280, 800);
            this.BackColor   = AppTheme.ContentBg;
            this.Font        = AppTheme.FontBody;
            this.Load       += MainDashboardForm_Load;

            // ── Sidebar ───────────────────────────────────────────────────────
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = AppTheme.SidebarWidth, BackColor = AppTheme.SidebarBg };

            lblLogo = new Label
            {
                Text = "CMS", Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = false,
                Size = new Size(AppTheme.SidebarWidth, 48), Location = new Point(0, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblLogoSub = new Label
            {
                Text = "Candidate Management System", Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(71, 85, 105), AutoSize = false,
                Size = new Size(AppTheme.SidebarWidth, 20), Location = new Point(0, 66),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var pnlLogoDivider = new Panel
            {
                Location = new Point(20, 96),
                Size = new Size(AppTheme.SidebarWidth - 40, 1),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            var lblNavSection = new Label
            {
                Text = "MAIN MENU", Font = new Font("Segoe UI", 7f, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105), AutoSize = false,
                Size = new Size(AppTheme.SidebarWidth - 32, 20), Location = new Point(16, 112),
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnNavDashboard  = CreateNavButton("  Dashboard",    "D", 138, true);
            btnNavInterns    = CreateNavButton("  Candidates",   "C", 182, false);
            btnNavStaff      = CreateNavButton("  Managers",     "M", 226, false);
            btnNavDepts      = CreateNavButton("  Departments",  "H", 270, false);
            btnNavReports    = CreateNavButton("  Reports",      "R", 314, false);
            btnNavMessages   = CreateNavButton("  Messages",     "✉", 358, false);
            btnNavMyProjects = CreateNavButton("  My Projects",  "K", 402, false);
            btnNavApprovals  = CreateNavButton("  Approvals",    "✔", 446, false);
            btnNavAudit      = CreateNavButton("  Audit Trail",  "A", 490, false);
            btnNavInnovation = CreateNavButton("  AI Hub",       "✦", 534, false);
            btnNavSchema     = CreateNavButton("  DB Schema",    "E", 578, false);

            btnNavDashboard.Click  += btnNavDashboard_Click;
            btnNavInterns.Click    += btnNavInterns_Click;
            btnNavStaff.Click      += btnNavStaff_Click;
            btnNavDepts.Click      += btnNavDepts_Click;
            btnNavReports.Click    += btnNavReports_Click;
            btnNavMessages.Click   += btnNavMessages_Click;
            btnNavMyProjects.Click += btnNavMyProjects_Click;
            btnNavApprovals.Click  += btnNavApprovals_Click;
            btnNavAudit.Click      += btnNavAudit_Click;
            btnNavInnovation.Click += btnNavInnovation_Click;
            btnNavSchema.Click     += btnNavSchema_Click;

            var pnlBottomDivider = new Panel
            {
                Location = new Point(20, 626),
                Size = new Size(AppTheme.SidebarWidth - 40, 1),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            btnNavLogout = CreateNavButton("  Sign Out", "X", 636, false);
            btnNavLogout.Click += btnNavLogout_Click;

            pnlUserInfo = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(AppTheme.SidebarWidth, 84),
                BackColor = Color.FromArgb(8, 12, 22),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            lblUserName = new Label
            {
                Text = "Loading...", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = false,
                Size = new Size(AppTheme.SidebarWidth - 30, 22), Location = new Point(14, 8),
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblUserRole = new Label
            {
                Text = "", Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(100, 116, 139), AutoSize = false,
                Size = new Size(AppTheme.SidebarWidth - 30, 18), Location = new Point(14, 32),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblSidebarCopyright = new Label
            {
                Text = "© 2026 Thabang Maleka", Font = new Font("Segoe UI", 6.5f),
                ForeColor = Color.FromArgb(50, 65, 80), AutoSize = false,
                Size = new Size(AppTheme.SidebarWidth - 28, 14), Location = new Point(14, 56),
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlUserInfo.Controls.AddRange(new Control[] { lblUserName, lblUserRole, lblSidebarCopyright });
            pnlSidebar.Resize += (s, e) => pnlUserInfo.Location = new Point(0, pnlSidebar.Height - pnlUserInfo.Height);

            pnlSidebar.Controls.AddRange(new Control[]
            {
                lblLogo, lblLogoSub, pnlLogoDivider, lblNavSection,
                btnNavDashboard, btnNavInterns, btnNavStaff, btnNavDepts,
                btnNavReports, btnNavMessages, btnNavMyProjects,
                btnNavApprovals, btnNavAudit, btnNavInnovation, btnNavSchema,
                pnlBottomDivider, btnNavLogout, pnlUserInfo
            });

            // ── Header ────────────────────────────────────────────────────────
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = AppTheme.HeaderHeight, BackColor = Color.White };
            pnlHeader.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };

            lblPageTitle = new Label
            {
                Text = "Dashboard", Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary, AutoSize = true,
                Location = new Point(24, (AppTheme.HeaderHeight - 22) / 2)
            };

            pnlHeader.Controls.Add(lblPageTitle);

            // ── Content area ──────────────────────────────────────────────────
            pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.ContentBg, Padding = new Padding(24) };

            BuildDashboardPanel();
            BuildCandidatePanel();
            BuildManagerPanel();
            BuildDeptPanel();
            BuildReportsPanel();
            BuildSchemaPanel();
            BuildMessagesPanel();
            BuildMyProjectsPanel();
            BuildApprovalsPanel();
            BuildAuditTrailPanel();
            BuildInnovationPanel();

            foreach (Control p in new Control[]
            {
                pnlDashboardContent, pnlInternContent, pnlStaffContent,
                pnlDeptContent, pnlReportsContent, pnlSchemaContent,
                pnlMessagesContent, pnlMyProjectsContent,
                pnlApprovalsContent, pnlAuditContent, pnlInnovationContent
            })
            {
                p.Visible = false;
                pnlContent.Controls.Add(p);
            }

            this.Controls.AddRange(new Control[] { pnlContent, pnlHeader, pnlSidebar });
            this.ResumeLayout(false);
        }

        // ── Dashboard panel ───────────────────────────────────────────────────
        private void BuildDashboardPanel()
        {
            pnlDashboardContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, AutoScroll = true };

            // Unread message banner (shown when unread candidate messages exist)
            lblUnreadBanner = new Label
            {
                Location  = new Point(0, 0),
                Size      = new Size(900, 30),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = AppTheme.Primary,
                BackColor = AppTheme.PrimaryLight,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(8, 0, 0, 0),
                Visible   = false,
                Cursor    = Cursors.Hand
            };
            lblUnreadBanner.Click += (s, e) => { ShowPanel(pnlMessagesContent); SetActiveNav(btnNavMessages); LoadMessagesPanel(); };

            // Stat cards row
            var pnlCards = new Panel { Location = new Point(0, 36), Height = 130, BackColor = Color.Transparent };
            pnlCards.Width = 960;

            cardInterns = new StatCard
            {
                Title = "Active Candidates", Value = "—", SubText = "Loading...",
                AccentColor = AppTheme.Primary, IconText = "G",
                Location = new Point(0, 4), Size = new Size(230, 118)
            };
            cardStaff = new StatCard
            {
                Title = "Active Managers", Value = "—", SubText = "Loading...",
                AccentColor = AppTheme.Success, IconText = "P",
                Location = new Point(242, 4), Size = new Size(230, 118)
            };
            cardDepts = new StatCard
            {
                Title = "Departments", Value = "—", SubText = "Loading...",
                AccentColor = AppTheme.Warning, IconText = "B",
                Location = new Point(484, 4), Size = new Size(230, 118)
            };
            cardCompleted = new StatCard
            {
                Title = "Completed", Value = "—", SubText = "Loading...",
                AccentColor = AppTheme.Info, IconText = "C",
                Location = new Point(726, 4), Size = new Size(230, 118)
            };
            pnlCards.Controls.AddRange(new Control[] { cardInterns, cardStaff, cardDepts, cardCompleted });

            // Left pane: activity feed
            var lblActivityTitle = new Label
            {
                Text = "Recent Activity", Font = AppTheme.FontH3,
                ForeColor = AppTheme.TextPrimary, AutoSize = true,
                Location = new Point(0, 184)
            };

            lvActivity = new ListView
            {
                Location = new Point(0, 214),
                View = View.Details, FullRowSelect = true,
                GridLines = false, BackColor = Color.White,
                ForeColor = AppTheme.TextPrimary, Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle
            };
            lvActivity.Columns.Add("Time",    120);
            lvActivity.Columns.Add("Action",  200);
            lvActivity.Columns.Add("Details", 480);
            StyleListView(lvActivity);

            // Right pane: charts
            var lblChartDiv = new Label
            {
                Text = "Candidates by Division", Font = AppTheme.FontH3,
                ForeColor = AppTheme.TextPrimary, AutoSize = true
            };

            chartDivision = new Chart
            {
                BackColor = Color.White,
                BorderlineColor = AppTheme.BorderColor,
                BorderlineDashStyle = ChartDashStyle.Solid,
                BorderlineWidth = 1,
                Location = new Point(560, 214),
                Size = new Size(380, 200)
            };
            var divArea = new ChartArea("Main") { BackColor = Color.White };
            chartDivision.ChartAreas.Add(divArea);
            chartDivision.Legends.Add(new Legend("L")
            {
                Docking = Docking.Bottom,
                Font = new Font("Segoe UI", 7.5f),
                BackColor = Color.White
            });

            var lblChartDept = new Label
            {
                Text = "Candidates & Managers per Department", Font = AppTheme.FontH3,
                ForeColor = AppTheme.TextPrimary, AutoSize = true
            };

            chartDepts = new Chart
            {
                BackColor = Color.White,
                BorderlineColor = AppTheme.BorderColor,
                BorderlineDashStyle = ChartDashStyle.Solid,
                BorderlineWidth = 1,
                Location = new Point(560, 440),
                Size = new Size(380, 200)
            };
            var deptArea = new ChartArea("Main") { BackColor = Color.White };
            deptArea.AxisX.LabelStyle.Font = new Font("Segoe UI", 7.5f);
            deptArea.AxisY.LabelStyle.Font = new Font("Segoe UI", 7.5f);
            deptArea.AxisX.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            deptArea.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartDepts.ChartAreas.Add(deptArea);
            chartDepts.Legends.Add(new Legend("L")
            {
                Docking = Docking.Bottom,
                Font = new Font("Segoe UI", 7.5f),
                BackColor = Color.White
            });

            // Resize handler: left 57% activity, right 41% charts
            pnlDashboardContent.Resize += (s, e) =>
            {
                int w = pnlDashboardContent.Width;
                int h = pnlDashboardContent.Height;
                pnlCards.Width       = w;
                lblUnreadBanner.Width = w;

                if (w < 200 || h < 250) return;

                int leftW  = (int)(w * 0.57);
                int rightW = Math.Max(80, w - leftW - 12);
                int rightX = leftW + 12;
                int topY   = 184;
                int availH = h - topY - 4;
                int halfH  = Math.Max(80, availH / 2 - 22);

                lvActivity.SetBounds(0, 214, leftW, Math.Max(40, h - 218));

                lblChartDiv.Location = new Point(rightX, topY);
                chartDivision.SetBounds(rightX, topY + 24, rightW, halfH);

                lblChartDept.Location = new Point(rightX, topY + halfH + 32);
                chartDepts.SetBounds(rightX, topY + halfH + 56, rightW, halfH);
            };

            pnlDashboardContent.Controls.AddRange(new Control[]
            {
                lblUnreadBanner, pnlCards,
                lblActivityTitle, lvActivity,
                lblChartDiv, chartDivision,
                lblChartDept, chartDepts
            });

            // Meeting Readiness + Risk Alerts sit below the charts (scrolled into view)
            BuildMeetingReadinessSection(pnlDashboardContent, 660);
        }

        // ── Candidate panel ───────────────────────────────────────────────────
        private void BuildCandidatePanel()
        {
            pnlInternContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            var pnlToolbar = new Panel
            {
                Location = new Point(0, 0), Height = 60,
                BackColor = Color.White, Padding = new Padding(10, 8, 10, 8)
            };
            pnlInternContent.Resize += (s, e) => pnlToolbar.Width = pnlInternContent.Width;
            pnlToolbar.Width = 900;
            pnlToolbar.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
            };

            txtInternSearch = CreateSearchBox(10, 14, 200);
            txtInternSearch.TextChanged += txtInternSearch_TextChanged;

            var lblDept = new Label { Text = "Department:", AutoSize = true, Location = new Point(222, 18), ForeColor = AppTheme.TextSecondary, Font = AppTheme.FontBody };
            cboInternDept = new ComboBox
            {
                Location = new Point(300, 14), Size = new Size(160, 28),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody, FlatStyle = FlatStyle.Flat
            };
            cboInternDept.SelectedIndexChanged += cboInternDept_SelectedIndexChanged;

            btnAddIntern    = new ModernButton { Text = "+ Add Candidate", Location = new Point(650, 16), Size = new Size(94, 26),  Variant = ButtonVariant.Primary };
            btnEditIntern   = new ModernButton { Text = "Edit",            Location = new Point(750, 16), Size = new Size(50, 26),  Variant = ButtonVariant.Azure };
            btnDeleteIntern = new ModernButton { Text = "Delete",          Location = new Point(806, 16), Size = new Size(58, 26),  Variant = ButtonVariant.Danger };
            btnGrantCandidateAccess = new ModernButton { Text = "Grant Login", Location = new Point(870, 16), Size = new Size(82, 26), Variant = ButtonVariant.Success };
            btnChangeCredentials    = new ModernButton { Text = "🔑 Login",     Location = new Point(958, 16), Size = new Size(72, 26),  Variant = ButtonVariant.Azure };
            btnEditIntern.ForeColor      = Color.White;
            btnChangeCredentials.ForeColor = Color.White;

            btnAddIntern.Click            += btnAddIntern_Click;
            btnEditIntern.Click           += btnEditIntern_Click;
            btnDeleteIntern.Click         += btnDeleteIntern_Click;
            btnGrantCandidateAccess.Click += btnGrantCandidateAccess_Click;
            btnChangeCredentials.Click    += btnChangeCredentials_Click;

            pnlToolbar.Controls.AddRange(new Control[]
            {
                txtInternSearch, lblDept, cboInternDept,
                btnAddIntern, btnEditIntern, btnDeleteIntern, btnGrantCandidateAccess, btnChangeCredentials
            });

            lblInternCount = new Label
            {
                Text = "Showing 0 records", Font = AppTheme.FontBodySmall,
                ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(0, 68)
            };

            // 12 columns: 0=ID, 1=CandNo, 2=FullName, 3=Email, 4=Dept, 5=Division,
            //             6=University, 7=StartDate, 8=EndDate, 9=Status, 10=Supervisor, 11=SystemAccount
            dgvInterns = CreateDataGrid(new Point(0, 88));
            dgvInterns.Columns.AddRange(
                HiddenCol("ID"),
                Col("Cand. No",       90),
                Col("Full Name",     160),
                Col("Email",         170),
                Col("Department",    120),
                Col("Division",      110),
                Col("University",    150),
                Col("Start Date",     95),
                Col("End Date",       95),
                Col("Status",         85),
                Col("Supervisor",    140),
                Col("System Account", 110)
            );
            dgvInterns.CellDoubleClick += dgvInterns_CellDoubleClick;

            // Anchor the action buttons to the right edge of the toolbar
            // so they are always visible regardless of window width.
            Action reposInternBtns = () =>
            {
                int r = pnlToolbar.Width - 10;
                btnChangeCredentials.Left    = r - btnChangeCredentials.Width;
                btnGrantCandidateAccess.Left = btnChangeCredentials.Left - btnGrantCandidateAccess.Width - 6;
                btnDeleteIntern.Left         = btnGrantCandidateAccess.Left - btnDeleteIntern.Width - 6;
                btnEditIntern.Left           = btnDeleteIntern.Left - btnEditIntern.Width - 6;
                btnAddIntern.Left            = btnEditIntern.Left - btnAddIntern.Width - 6;
            };
            pnlToolbar.Resize += (s, e) => reposInternBtns();
            reposInternBtns(); // initial positioning

            pnlInternContent.Resize += (s, e) =>
            {
                pnlToolbar.Width  = pnlInternContent.Width;
                dgvInterns.Width  = pnlInternContent.Width;
                dgvInterns.Height = pnlInternContent.Height - 98;
            };

            pnlInternContent.Controls.AddRange(new Control[] { pnlToolbar, lblInternCount, dgvInterns });
        }

        // ── Manager (Staff) panel ─────────────────────────────────────────────
        private void BuildManagerPanel()
        {
            pnlStaffContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            var pnlToolbar = new Panel
            {
                Location = new Point(0, 0), Height = 60,
                BackColor = Color.White, Padding = new Padding(10, 8, 10, 8)
            };
            pnlStaffContent.Resize += (s, e) => pnlToolbar.Width = pnlStaffContent.Width;
            pnlToolbar.Width = 900;
            pnlToolbar.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
            };

            txtStaffSearch = CreateSearchBox(10, 14, 210);
            txtStaffSearch.TextChanged += txtStaffSearch_TextChanged;

            var lblDept = new Label { Text = "Department:", AutoSize = true, Location = new Point(232, 18), ForeColor = AppTheme.TextSecondary, Font = AppTheme.FontBody };
            cboStaffDept = new ComboBox
            {
                Location = new Point(310, 14), Size = new Size(155, 28),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody
            };
            cboStaffDept.SelectedIndexChanged += cboStaffDept_SelectedIndexChanged;

            btnAddStaff    = new ModernButton { Text = "+ Add Manager", Location = new Point(642, 16), Size = new Size(98, 28),  Variant = ButtonVariant.Primary };
            btnEditStaff   = new ModernButton { Text = "Edit",          Location = new Point(746, 16), Size = new Size(54, 28),  Variant = ButtonVariant.Azure };
            btnDeleteStaff = new ModernButton { Text = "Delete",        Location = new Point(806, 16), Size = new Size(62, 28),  Variant = ButtonVariant.Danger };
            btnGrantAccess         = new ModernButton { Text = "Grant Access",   Location = new Point(874, 16), Size = new Size(96,  28), Variant = ButtonVariant.Success };
            btnChangeCredentialsMgr = new ModernButton { Text = "🔑 Change Login", Location = new Point(976, 16), Size = new Size(110, 28), Variant = ButtonVariant.Azure };
            btnEditStaff.ForeColor           = Color.White;
            btnChangeCredentialsMgr.ForeColor = Color.White;

            btnAddStaff.Click               += btnAddStaff_Click;
            btnEditStaff.Click              += btnEditStaff_Click;
            btnDeleteStaff.Click            += btnDeleteStaff_Click;
            btnGrantAccess.Click            += btnGrantAccess_Click;
            btnChangeCredentialsMgr.Click   += btnChangeCredentialsMgr_Click;

            pnlToolbar.Controls.AddRange(new Control[]
            {
                txtStaffSearch, lblDept, cboStaffDept,
                btnAddStaff, btnEditStaff, btnDeleteStaff, btnGrantAccess, btnChangeCredentialsMgr
            });

            lblStaffCount = new Label
            {
                Text = "Showing 0 records", Font = AppTheme.FontBodySmall,
                ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(0, 68)
            };

            // 10 columns: 0=ID, 1=EmpNo, 2=FullName, 3=Email, 4=Phone,
            //             5=Position, 6=Dept, 7=StartDate, 8=Status, 9=SystemAccount
            dgvStaff = CreateDataGrid(new Point(0, 88));
            dgvStaff.Columns.AddRange(
                HiddenCol("ID"),
                Col("Emp. No",        88),
                Col("Full Name",     158),
                Col("Email",         170),
                Col("Phone",         110),
                Col("Position",      138),
                Col("Department",    125),
                Col("Start Date",     95),
                Col("Status",         82),
                Col("System Account", 110)
            );
            dgvStaff.CellDoubleClick += dgvStaff_CellDoubleClick;

            // Anchor manager panel action buttons to the right edge
            Action reposStaffBtns = () =>
            {
                int r = pnlToolbar.Width - 10;
                btnChangeCredentialsMgr.Left = r - btnChangeCredentialsMgr.Width;
                btnGrantAccess.Left          = btnChangeCredentialsMgr.Left - btnGrantAccess.Width - 6;
                btnDeleteStaff.Left          = btnGrantAccess.Left - btnDeleteStaff.Width - 6;
                btnEditStaff.Left            = btnDeleteStaff.Left - btnEditStaff.Width - 6;
                btnAddStaff.Left             = btnEditStaff.Left - btnAddStaff.Width - 6;
            };
            pnlToolbar.Resize += (s, e) => reposStaffBtns();
            reposStaffBtns();

            pnlStaffContent.Resize += (s, e) =>
            {
                pnlToolbar.Width = pnlStaffContent.Width;
                dgvStaff.Width   = pnlStaffContent.Width;
                dgvStaff.Height  = pnlStaffContent.Height - 98;
            };

            pnlStaffContent.Controls.AddRange(new Control[] { pnlToolbar, lblStaffCount, dgvStaff });
        }

        // ── Department panel ──────────────────────────────────────────────────
        private void BuildDeptPanel()
        {
            pnlDeptContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 247, 252) };

            // ── Toolbar ───────────────────────────────────────────────────────
            var pnlToolbar = new Panel
            {
                Location  = new Point(0, 0),
                Height    = 60,
                BackColor = Color.White,
                Padding   = new Padding(10, 8, 10, 8)
            };
            pnlToolbar.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
            };

            btnAddDept    = new ModernButton { Text = "+ Add Department", Location = new Point(10, 12),  Size = new Size(164, 36), Variant = ButtonVariant.Primary };
            btnEditDept   = new ModernButton { Text = "Edit",             Location = new Point(184, 12), Size = new Size(82, 36),  Variant = ButtonVariant.Azure  };
            btnDeleteDept = new ModernButton { Text = "Delete",           Location = new Point(276, 12), Size = new Size(90, 36),  Variant = ButtonVariant.Danger };
            btnEditDept.ForeColor = Color.White;

            btnAddDept.Click    += btnAddDept_Click;
            btnEditDept.Click   += btnEditDept_Click;
            btnDeleteDept.Click += btnDeleteDept_Click;

            pnlToolbar.Controls.AddRange(new Control[] { btnAddDept, btnEditDept, btnDeleteDept });

            lblDeptCount = new Label
            {
                Text      = "Showing 0 departments",
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.TextSecondary,
                AutoSize  = true,
                Location  = new Point(4, 68)
            };

            dgvDepts = CreateDataGrid(new Point(0, 88));
            dgvDepts.Height = 230;
            dgvDepts.Columns.AddRange(
                HiddenCol("ID"),
                Col("Name",        200),
                Col("Description", 360),
                Col("Managers",     80),
                Col("Candidates",   90),
                Col("Created",     120)
            );

            // ── Technology Toolbox header ─────────────────────────────────────
            var pnlToolsHead = new Panel
            {
                Location  = new Point(0, 328),
                Height    = 54,
                BackColor = Color.FromArgb(22, 33, 62)
            };
            pnlToolsHead.Paint += (s, ev) =>
            {
                // Bottom accent
                using (var p = new Pen(Color.FromArgb(59, 130, 246), 2f))
                    ev.Graphics.DrawLine(p, 0, ((Panel)s).Height - 2, ((Panel)s).Width, ((Panel)s).Height - 2);
            };

            lblToolsHeader = new Label
            {
                Text      = "🛠  Technology Toolbox  —  Tools by Role & Experience Level",
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = true,
                Location  = new Point(16, 8),
                BackColor = Color.Transparent
            };
            pnlToolsHead.Controls.Add(lblToolsHeader);

            // Level filter row
            var pnlToolsFilter = new Panel
            {
                Location  = new Point(0, 382),
                Height    = 46,
                BackColor = Color.White
            };
            pnlToolsFilter.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, pnlToolsFilter.Height - 1, pnlToolsFilter.Width, pnlToolsFilter.Height - 1);
            };

            pnlToolsFilter.Controls.Add(new Label
            {
                Text      = "Filter by Role Level:",
                Font      = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                AutoSize  = true,
                Location  = new Point(12, 12)
            });

            cboDeptToolLevel = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody,
                Location      = new Point(160, 8),
                Size          = new Size(260, 28),
                FlatStyle     = FlatStyle.Flat
            };
            cboDeptToolLevel.Items.AddRange(new object[]
            {
                "All Levels",
                "Junior  (Candidates / Interns)",
                "Intermediate  (Mid-Level Engineers)",
                "Senior  (Professor / Senior Engineer)",
                "Executive  (CEO · CTO · CIO)"
            });
            cboDeptToolLevel.SelectedIndex = 0;
            cboDeptToolLevel.SelectedIndexChanged += (s, e) => FilterToolsCatalog();
            pnlToolsFilter.Controls.Add(cboDeptToolLevel);

            // Tool count label
            pnlToolsFilter.Controls.Add(new Label
            {
                Name      = "lblToolCount",
                Text      = "",
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.TextMuted,
                AutoSize  = true,
                Location  = new Point(438, 13)
            });

            // ── Tools DataGrid ─────────────────────────────────────────────────
            dgvDeptTools = CreateDataGrid(new Point(0, 428));
            dgvDeptTools.Columns.AddRange(
                Col("Tool / Technology",    180),
                Col("Category",            130),
                Col("Level",                95),
                Col("Description",         390),
                Col("Licence",              75)
            );
            // Color-code Level column
            dgvDeptTools.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex != 2 || e.RowIndex < 0 || e.Value == null) return;
                string level = e.Value.ToString();
                e.CellStyle.ForeColor = level.StartsWith("Junior")      ? Color.FromArgb(5, 150, 105)
                                      : level.StartsWith("Intermediate") ? Color.FromArgb(37, 99, 235)
                                      : level.StartsWith("Senior")       ? Color.FromArgb(124, 58, 237)
                                      : level.StartsWith("Executive")    ? Color.FromArgb(185, 28, 28)
                                      : AppTheme.TextPrimary;
                e.CellStyle.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                e.FormattingApplied   = true;
            };

            // Resize handler: everything scales together
            pnlDeptContent.Resize += (s, e) =>
            {
                int w = pnlDeptContent.Width;
                pnlToolbar.Width      = w;
                dgvDepts.Width        = w;
                pnlToolsHead.Width    = w;
                pnlToolsFilter.Width  = w;
                dgvDeptTools.Width    = w;
                dgvDeptTools.Height   = pnlDeptContent.Height - 428;
                // Stretch Description column
                if (dgvDeptTools.Columns.Count >= 4)
                    dgvDeptTools.Columns[3].Width = Math.Max(200, w - 180 - 130 - 95 - 75 - 40);
            };

            pnlDeptContent.Controls.AddRange(new Control[]
            {
                pnlToolbar, lblDeptCount, dgvDepts,
                pnlToolsHead, pnlToolsFilter, dgvDeptTools
            });
        }

        // ── Reports panel (2 tabs) ────────────────────────────────────────────
        private void BuildReportsPanel()
        {
            pnlReportsContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            var tab = new TabControl { Dock = DockStyle.Fill, Font = AppTheme.FontBody };

            // ── Tab 1: Candidate Performance ──────────────────────────────────
            var tpPerf = new TabPage("  Candidate Performance  ")
            {
                BackColor = AppTheme.ContentBg, UseVisualStyleBackColor = false
            };

            var pnlPerfBar = new Panel
            {
                Dock = DockStyle.Top, Height = 48,
                BackColor = Color.White, Padding = new Padding(8)
            };
            pnlPerfBar.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, pnlPerfBar.Height - 1, pnlPerfBar.Width, pnlPerfBar.Height - 1);
            };

            var lblPerfTitle = new Label
            {
                Text = "Candidate performance summary — all candidates with project statistics",
                Font = AppTheme.FontBodySmall, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(8, 8)
            };
            lblPerfCount = new Label
            {
                Text = "0 candidates", Font = AppTheme.FontBodySmall,
                ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(8, 26)
            };
            pnlPerfBar.Controls.AddRange(new Control[] { lblPerfTitle, lblPerfCount });

            // 8 columns: 0=ID, 1=Name, 2=Dept, 3=Division, 4=Total, 5=Done, 6=AvgProg, 7=Status
            dgvPerformance = CreateDataGrid(Point.Empty);
            dgvPerformance.Dock = DockStyle.Fill;
            dgvPerformance.Columns.AddRange(
                HiddenCol("ID"),
                Col("Candidate Name",  200),
                Col("Department",      140),
                Col("Division",        130),
                Col("Total Projects",  110),
                Col("Completed",        90),
                Col("Avg Progress",    100),
                Col("Status",           90)
            );

            tpPerf.Controls.Add(dgvPerformance);
            tpPerf.Controls.Add(pnlPerfBar);

            // ── Tab 2: Project Tracking ───────────────────────────────────────
            var tpProj = new TabPage("  Project Tracking  ")
            {
                BackColor = AppTheme.ContentBg, UseVisualStyleBackColor = false
            };

            var pnlProjBar = new Panel
            {
                Dock = DockStyle.Top, Height = 54,
                BackColor = Color.White
            };
            pnlProjBar.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, pnlProjBar.Height - 1, pnlProjBar.Width, pnlProjBar.Height - 1);
            };

            btnAddProject     = new ModernButton { Text = "+ Assign Project", Location = new Point(8,  11), Size = new Size(130, 32), Variant = ButtonVariant.Primary };
            btnEditProject    = new ModernButton { Text = "Edit",             Location = new Point(146, 11), Size = new Size(66, 32),  Variant = ButtonVariant.Azure };
            btnDeleteProject  = new ModernButton { Text = "Delete",           Location = new Point(220, 11), Size = new Size(74, 32),  Variant = ButtonVariant.Danger };
            btnApproveProject = new ModernButton { Text = "Approve",          Location = new Point(302, 11), Size = new Size(96, 32),  Variant = ButtonVariant.Success };
            lblProjCount      = new Label
            {
                Text = "0 projects", Font = AppTheme.FontBodySmall,
                ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(410, 20)
            };
            btnEditProject.ForeColor = Color.White;

            btnAddProject.Click     += btnAddProject_Click;
            btnEditProject.Click    += btnEditProject_Click;
            btnDeleteProject.Click  += btnDeleteProject_Click;
            btnApproveProject.Click += btnApproveProject_Click;

            pnlProjBar.Controls.AddRange(new Control[]
            {
                btnAddProject, btnEditProject, btnDeleteProject, btnApproveProject, lblProjCount
            });

            // 11 columns: 0=ID, 1=Candidate, 2=Dept, 3=Title, 4=ProcessType,
            //             5=Duration, 6=Status, 7=Progress, 8=DueDate, 9=ApprovedBy, 10=Flag
            dgvProjects = CreateDataGrid(Point.Empty);
            dgvProjects.Dock = DockStyle.Fill;
            dgvProjects.CellDoubleClick += dgvProjects_CellDoubleClick;
            dgvProjects.Columns.AddRange(
                HiddenCol("ID"),
                Col("Candidate",     140),
                Col("Department",    110),
                Col("Project Title", 185),
                Col("Process Type",  105),
                Col("Duration",      110),
                Col("Status",         85),
                Col("Progress",       80),
                Col("Due Date",      100),
                Col("Approved By",   140),
                Col("Flag",           70)
            );

            tpProj.Controls.Add(dgvProjects);
            tpProj.Controls.Add(pnlProjBar);

            tab.TabPages.AddRange(new TabPage[] { tpPerf, tpProj });
            pnlReportsContent.Controls.Add(tab);
        }

        // ── Messages panel ────────────────────────────────────────────────────
        private void BuildMessagesPanel()
        {
            pnlMessagesContent = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.ContentBg };

            // ── Top toolbar ───────────────────────────────────────────────────
            var pnlMsgToolbar = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.White };
            pnlMsgToolbar.Paint += (s, e) =>
            {
                using (var pen = new Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 53, ((Panel)s).Width, 53);
            };

            btnMsgCompose   = new ModernButton { Text = "✏ Compose",   Location = new Point(10, 11), Size = new Size(115, 32), Variant = ButtonVariant.Primary };
            btnMsgBroadcast = new ModernButton { Text = "📢 Broadcast", Location = new Point(133, 11), Size = new Size(130, 32), Variant = ButtonVariant.Azure };
            lblMsgCount     = new Label
            {
                Text = "", Font = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Danger, AutoSize = true, Location = new Point(274, 20)
            };
            btnMsgCompose.Click   += btnMsgCompose_Click;
            btnMsgBroadcast.Click += btnMsgBroadcast_Click;
            pnlMsgToolbar.Controls.AddRange(new Control[] { btnMsgCompose, btnMsgBroadcast, lblMsgCount });

            // ── Left panel: conversation list (300px) ─────────────────────────
            pnlMsgLeft = new Panel
            {
                Dock = DockStyle.Left, Width = 310,
                BackColor = Color.White
            };
            pnlMsgLeft.Paint += (s, e) =>
            {
                using (var pen = new Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 309, 0, 309, ((Panel)s).Height);
            };

            var pnlConvHeader = new Panel
            {
                Dock = DockStyle.Top, Height = 42, BackColor = Color.White
            };
            pnlConvHeader.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(229, 231, 235)))
                    e.Graphics.DrawLine(pen, 0, 41, ((Panel)s).Width, 41);
                using (var brush = new SolidBrush(AppTheme.TextSecondary))
                using (var font  = new Font(AppTheme.FontBody.FontFamily, 8.5f, FontStyle.Bold))
                    e.Graphics.DrawString("CONVERSATIONS", font, brush, 14, 14);
            };

            flpConversations = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents  = false,
                AutoScroll    = true,
                BackColor     = Color.White
            };
            // Card widths: update on resize
            flpConversations.Resize += (s, e) =>
            {
                int cw = Math.Max(200, flpConversations.ClientSize.Width - 4);
                foreach (Control c in flpConversations.Controls)
                    c.Width = cw;
            };

            // Add Fill first, Top last (correct docking order)
            pnlMsgLeft.Controls.Add(flpConversations);    // index 0 → Fill
            pnlMsgLeft.Controls.Add(pnlConvHeader);       // index 1 → Top

            // ── Right panel: thread view ──────────────────────────────────────
            pnlMsgRight = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.ContentBg };

            // Thread header (shows partner info)
            pnlThreadHeader = new Panel
            {
                Dock = DockStyle.Top, Height = 70, BackColor = Color.White
            };
            pnlThreadHeader.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                // Bottom border
                using (var pen = new Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 69, ((Panel)s).Width, 69);

                var conv = pnlThreadHeader.Tag as InternManagementSystem.Models.Conversation;
                if (conv == null) return;

                // Avatar circle
                int cx = 32, cy = 35, r = 22;
                using (var brush = new SolidBrush(conv.AvatarColor))
                    g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);
                using (var f = new Font(AppTheme.FontBody.FontFamily, 11f, FontStyle.Bold))
                {
                    var sz = g.MeasureString(conv.Initials, f);
                    g.DrawString(conv.Initials, f, Brushes.White,
                        cx - sz.Width / 2, cy - sz.Height / 2);
                }

                // Name
                using (var f = new Font(AppTheme.FontBody.FontFamily, 10f, FontStyle.Bold))
                using (var b = new SolidBrush(AppTheme.TextPrimary))
                    g.DrawString(conv.OtherName, f, b, 68, 10);

                // Email
                using (var b = new SolidBrush(AppTheme.TextSecondary))
                    g.DrawString(conv.OtherEmail, AppTheme.FontBodySmall, b, 68, 32);

                // Role badge
                using (var b = new SolidBrush(AppTheme.Primary))
                    g.DrawString(conv.OtherRole, AppTheme.FontBodySmall, b, 68, 50);
            };

            // "No conversation selected" placeholder
            pnlNoConvSelected = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.ContentBg };
            var lblSelectHint = new Label
            {
                Text      = "Select a conversation\nor click ✏ Compose to start a new one",
                Font      = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlNoConvSelected.Controls.Add(lblSelectHint);

            // Thread view (shown when a conversation is selected)
            pnlThreadView = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.ContentBg, Visible = false };

            // Reply area at bottom of thread
            pnlReplyArea = new Panel { Dock = DockStyle.Bottom, Height = 74, BackColor = Color.White };
            pnlReplyArea.Paint += (s, e) =>
            {
                using (var pen = new Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, 0, ((Panel)s).Width, 0);
            };
            txtMsgReplyInput = new TextBox
            {
                Location      = new Point(12, 12),
                Size          = new Size(500, 50),
                Multiline     = true,
                ScrollBars    = ScrollBars.Vertical,
                BorderStyle   = BorderStyle.FixedSingle,
                Font          = AppTheme.FontBody,
                BackColor     = AppTheme.ContentBg,
                AcceptsReturn = true
            };
            btnMsgSendReply = new ModernButton
            {
                Text     = "Send ↑",
                Size     = new Size(88, 50),
                Variant  = ButtonVariant.Primary
            };
            btnMsgSendReply.Click += btnMsgSendReply_Click;
            pnlReplyArea.Controls.AddRange(new Control[] { txtMsgReplyInput, btnMsgSendReply });
            pnlReplyArea.Resize += (s, e) =>
            {
                txtMsgReplyInput.Width   = pnlReplyArea.ClientSize.Width - 116;
                btnMsgSendReply.Location = new Point(pnlReplyArea.ClientSize.Width - 100, 12);
            };

            // RTB thread (Dock=Fill, added before pnlReplyArea so it fills after bottom is claimed)
            rtbThread = new RichTextBox
            {
                Dock        = DockStyle.Fill,
                ReadOnly    = true,
                BackColor   = AppTheme.ContentBg,
                BorderStyle = BorderStyle.None,
                Font        = AppTheme.FontBody,
                ForeColor   = AppTheme.TextPrimary,
                ScrollBars  = RichTextBoxScrollBars.Vertical,
                WordWrap    = true,
                Padding     = new Padding(12)
            };

            // Fill first, Bottom second = correct docking
            pnlThreadView.Controls.Add(rtbThread);    // index 0 → Fill
            pnlThreadView.Controls.Add(pnlReplyArea); // index 1 → Bottom

            // Add to right panel: Fill panels first, Top last
            pnlMsgRight.Controls.Add(pnlThreadView);       // index 0 → Fill (hidden)
            pnlMsgRight.Controls.Add(pnlNoConvSelected);   // index 1 → Fill (visible)
            pnlMsgRight.Controls.Add(pnlThreadHeader);     // index 2 → Top

            // Assemble main panel: Fill first, Left second, Top last
            pnlMessagesContent.Controls.Add(pnlMsgRight);   // index 0 → Fill
            pnlMessagesContent.Controls.Add(pnlMsgLeft);    // index 1 → Left
            pnlMessagesContent.Controls.Add(pnlMsgToolbar); // index 2 → Top
        }

        // ── Kanban (My Projects) panel ────────────────────────────────────────
        private void BuildMyProjectsPanel()
        {
            pnlMyProjectsContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            var pnlToolbar = new Panel
            {
                Location  = new Point(0, 0), Height = 54,
                BackColor = Color.White
            };
            pnlToolbar.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, pnlToolbar.Height - 1, pnlToolbar.Width, pnlToolbar.Height - 1);
            };

            btnAddTask = new ModernButton
            {
                Text = "+ Add Task", Location = new Point(8, 11),
                Size = new Size(110, 32), Variant = ButtonVariant.Primary
            };
            btnAddTask.Click += btnAddTask_Click;

            var lblKanbanInfo = new Label
            {
                Text      = "Use the toggle buttons on each card to move tasks between Doing and Done.",
                Font      = AppTheme.FontBodySmall, ForeColor = AppTheme.TextSecondary,
                AutoSize  = true, Location = new Point(130, 20)
            };
            pnlToolbar.Controls.AddRange(new Control[] { btnAddTask, lblKanbanInfo });

            // ── Doing column ──────────────────────────────────────────────────
            var pnlDoingCol = new Panel
            {
                Location  = new Point(0, 62),
                BackColor = Color.FromArgb(245, 247, 250)
            };
            pnlDoingCol.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlDoingCol.Width - 1, pnlDoingCol.Height - 1);
            };

            lblDoingCount = new Label
            {
                Text      = "Doing (0)", Font = AppTheme.FontH3,
                ForeColor = AppTheme.Primary, AutoSize = true, Location = new Point(10, 10)
            };

            flpDoing = new FlowLayoutPanel
            {
                BackColor     = Color.Transparent,
                FlowDirection = FlowDirection.TopDown,
                WrapContents  = false,
                AutoScroll    = true,
                Padding       = new Padding(6)
            };
            pnlDoingCol.Controls.AddRange(new Control[] { lblDoingCount, flpDoing });

            // ── Done column ───────────────────────────────────────────────────
            var pnlDoneCol = new Panel
            {
                BackColor = Color.FromArgb(240, 253, 244)
            };
            pnlDoneCol.Paint += (s, e) =>
            {
                using (var pen = new Pen(AppTheme.Success, 1.5f))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlDoneCol.Width - 1, pnlDoneCol.Height - 1);
            };

            lblDoneCount = new Label
            {
                Text      = "Done (0)", Font = AppTheme.FontH3,
                ForeColor = AppTheme.Success, AutoSize = true, Location = new Point(10, 10)
            };

            flpDone = new FlowLayoutPanel
            {
                BackColor     = Color.Transparent,
                FlowDirection = FlowDirection.TopDown,
                WrapContents  = false,
                AutoScroll    = true,
                Padding       = new Padding(6)
            };
            pnlDoneCol.Controls.AddRange(new Control[] { lblDoneCount, flpDone });

            // ── Right: Project Status Flags sidebar ───────────────────────────
            pnlProjectFlags = new Panel
            {
                BackColor = Color.White
            };
            pnlProjectFlags.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlProjectFlags.Width - 1, pnlProjectFlags.Height - 1);
            };

            var lblFlagHeader = new Label
            {
                Text      = "Project Status",
                Font      = AppTheme.FontH3,
                ForeColor = AppTheme.TextPrimary,
                AutoSize  = true,
                Location  = new Point(10, 10)
            };

            var lblFlagSub = new Label
            {
                Text      = "Flags set by your Manager",
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.TextMuted,
                AutoSize  = true,
                Location  = new Point(10, 32)
            };

            flpProjectFlags = new FlowLayoutPanel
            {
                Location      = new Point(0, 56),
                BackColor     = Color.Transparent,
                FlowDirection = FlowDirection.TopDown,
                WrapContents  = false,
                AutoScroll    = true,
                Padding       = new Padding(6)
            };

            pnlProjectFlags.Controls.AddRange(new Control[] { lblFlagHeader, lblFlagSub, flpProjectFlags });

            // ── Resize: Doing 35% | Done 35% | Flags 30% ─────────────────────
            pnlMyProjectsContent.Resize += (s, e) =>
            {
                int totalW  = pnlMyProjectsContent.Width;
                int colH    = Math.Max(200, pnlMyProjectsContent.Height - 62);
                int flagW   = Math.Max(220, totalW * 30 / 100);
                int kanbanW = totalW - flagW - 10;
                int colW    = Math.Max(160, kanbanW / 2 - 4);

                pnlToolbar.Width = totalW;
                pnlDoingCol.SetBounds(0,            62, colW,  colH);
                pnlDoneCol.SetBounds(colW + 6,      62, colW,  colH);
                pnlProjectFlags.SetBounds(colW * 2 + 12, 62, flagW, colH);

                int innerH = Math.Max(40, colH - 42);
                flpDoing.SetBounds(0, 40, colW - 2, innerH);
                flpDone.SetBounds(0,  40, colW - 2, innerH);
                flpProjectFlags.SetBounds(0, 56, flagW - 2, Math.Max(40, colH - 58));
            };

            pnlMyProjectsContent.Controls.AddRange(new Control[]
            {
                pnlToolbar, pnlDoingCol, pnlDoneCol, pnlProjectFlags
            });
        }

        // ── Schema panel (ERD + Star Schema selector) ────────────────────────
        private void BuildSchemaPanel()
        {
            pnlSchemaContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, AutoScroll = true };

            lblSchemaHead = new Label
            {
                Text      = "Conceptual Database Schema  —  Entity Relationship Diagram",
                Font      = AppTheme.FontH2, ForeColor = AppTheme.TextPrimary,
                AutoSize  = true, Location = new Point(20, 16)
            };
            lblSchemaSub = new Label
            {
                Text      = "Displays all tables, primary keys (PK), foreign keys (FK), and their relationships.",
                Font      = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary,
                AutoSize  = true, Location = new Point(20, 48)
            };

            // ── Schema type selector ──────────────────────────────────────────
            var lblTypeLabel = new Label
            {
                Text      = "Schema Type:",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                AutoSize  = true, Location = new Point(20, 82)
            };

            cboSchemaType = new ComboBox
            {
                Location      = new Point(126, 78),
                Size          = new Size(310, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = AppTheme.FontBody,
                FlatStyle     = FlatStyle.Flat,
                BackColor     = AppTheme.ContentBg
            };
            cboSchemaType.Items.AddRange(new[]
            {
                "ER Diagram  (Relational / Conceptual)",
                "Star Schema  (Data Warehouse / OLAP)"
            });
            cboSchemaType.SelectedIndex = 0;

            // ── ERD canvas ────────────────────────────────────────────────────
            pnlErdCanvas = new Panel
            {
                Location  = new Point(20, 118),
                Size      = new Size(1060, 720),
                BackColor = Color.White
            };
            pnlErdCanvas.Paint += ErdCanvas_Paint;

            // ── Star Schema canvas ────────────────────────────────────────────
            pnlStarCanvas = new Panel
            {
                Location  = new Point(20, 118),
                Size      = new Size(1060, 800),
                BackColor = Color.White,
                Visible   = false
            };
            pnlStarCanvas.Paint += StarCanvas_Paint;

            // ── Toggle handler ────────────────────────────────────────────────
            cboSchemaType.SelectedIndexChanged += (s, e) =>
            {
                bool isStar = cboSchemaType.SelectedIndex == 1;
                pnlErdCanvas.Visible  = !isStar;
                pnlStarCanvas.Visible =  isStar;
                if (isStar)
                {
                    lblSchemaHead.Text = "Data Warehouse Schema  —  Star Schema (OLAP)";
                    lblSchemaSub.Text  = "Central fact table surrounded by dimension tables for analytical / reporting queries.";
                }
                else
                {
                    lblSchemaHead.Text = "Conceptual Database Schema  —  Entity Relationship Diagram";
                    lblSchemaSub.Text  = "Displays all tables, primary keys (PK), foreign keys (FK), and their relationships.";
                }
            };

            pnlSchemaContent.Controls.AddRange(new Control[]
            {
                lblSchemaHead, lblSchemaSub, lblTypeLabel, cboSchemaType,
                pnlErdCanvas, pnlStarCanvas
            });

            pnlSchemaContent.Resize += (s, e) =>
            {
                int w = Math.Max(900, pnlSchemaContent.Width - 44);
                pnlErdCanvas.Width  = w;
                pnlStarCanvas.Width = w;
            };
        }

        private void ErdCanvas_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (var gridPen = new Pen(Color.FromArgb(10, 0, 0, 128), 1f))
            {
                for (int x = 0; x < 1060; x += 40)
                    g.DrawLine(gridPen, x, 0, x, 720);
                for (int y = 0; y < 720; y += 40)
                    g.DrawLine(gridPen, 0, y, 1060, y);
            }

            DrawErdTable(g, "departments",   20,  20, new[]
            {
                "PK  id", "name  VARCHAR(100)", "description  TEXT",
                "manager_id  INT", "created_at  TIMESTAMP"
            });

            DrawErdTable(g, "users",  20, 210, new[]
            {
                "PK  id", "username  VARCHAR(50)", "password_hash  VARCHAR",
                "email  VARCHAR(100)", "role  VARCHAR(20)",
                "access_level  VARCHAR(20)", "is_active  BOOLEAN", "last_login  TIMESTAMP"
            });

            DrawErdTable(g, "staff",  360, 20, new[]
            {
                "PK  id", "FK  user_id  ->  users",
                "employee_number  VARCHAR(20)", "first_name  VARCHAR(50)",
                "last_name  VARCHAR(50)", "email  VARCHAR(100)",
                "FK  department_id  ->  departments",
                "position  VARCHAR(100)", "is_active  BOOLEAN"
            });

            DrawErdTable(g, "interns (candidates)",  360, 310, new[]
            {
                "PK  id", "FK  user_id  ->  users",
                "intern_number  VARCHAR(20)",
                "first_name  VARCHAR(50)", "last_name  VARCHAR(50)",
                "email  VARCHAR(100)",
                "FK  department_id  ->  departments",
                "FK  supervisor_id  ->  staff",
                "division  VARCHAR(100)", "status  VARCHAR(20)"
            });

            DrawErdTable(g, "projects",  700, 20, new[]
            {
                "PK  id", "FK  intern_id  ->  interns",
                "title  VARCHAR(200)", "description  TEXT",
                "process_type  VARCHAR(50)", "duration  VARCHAR(100)",
                "FK  dept_id  ->  departments",
                "status  VARCHAR(50)", "progress  INTEGER",
                "FK  approved_by_staff_id  ->  staff",
                "approved_at  TIMESTAMP"
            });

            DrawErdTable(g, "messages",  700, 420, new[]
            {
                "PK  id", "FK  sender_user_id  ->  users",
                "subject  VARCHAR(200)", "body  TEXT",
                "is_read  BOOLEAN",
                "FK  parent_id  ->  messages",
                "created_at  TIMESTAMP"
            });

            using (var fkPen = new Pen(Color.FromArgb(100, 80, 140, 220), 1.8f))
            {
                fkPen.DashStyle = DashStyle.Dash;

                DrawErdArrow(g, fkPen, 360, 68,  290, 270);   // staff.user_id → users
                DrawErdArrow(g, fkPen, 360, 148, 290, 68);    // staff.dept_id → departments
                DrawErdArrow(g, fkPen, 360, 378, 290, 88);    // interns.dept_id → departments
                DrawErdArrow(g, fkPen, 360, 358, 290, 270);   // interns.user_id → users
                DrawErdArrow(g, fkPen, 500, 310, 500, 248);   // interns.supervisor_id → staff
                DrawErdArrow(g, fkPen, 700, 68,  630, 350);   // projects.intern_id → interns
                DrawErdArrow(g, fkPen, 700, 228, 630, 120);   // projects.approved_by_staff_id → staff
                DrawErdArrow(g, fkPen, 700, 468, 290, 290);   // messages.sender_user_id → users
            }

            DrawErdLegend(g, 20, 600);
        }

        private static readonly Font _erdTitle = new Font("Segoe UI", 9f, FontStyle.Bold);
        private static readonly Font _erdCol   = new Font("Segoe UI", 8f);
        private const int E_W  = 300;
        private const int E_RH = 22;

        private static void DrawErdTable(Graphics g, string name, int x, int y, string[] cols)
        {
            int bodyH  = cols.Length * E_RH;
            int totalH = E_RH + 4 + bodyH + 4;

            using (var sh = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
                g.FillRectangle(sh, x + 4, y + 4, E_W, totalH);

            using (var hb = new LinearGradientBrush(
                new Rectangle(x, y, E_W, E_RH + 4),
                Color.FromArgb(30, 41, 59), Color.FromArgb(15, 25, 45),
                LinearGradientMode.Horizontal))
                g.FillRectangle(hb, x, y, E_W, E_RH + 4);

            using (var bb = new SolidBrush(Color.White))
                g.FillRectangle(bb, x, y + E_RH + 4, E_W, bodyH + 4);

            using (var bp = new Pen(Color.FromArgb(180, 190, 210), 1.2f))
                g.DrawRectangle(bp, x, y, E_W, totalH);

            g.DrawString(name, _erdTitle, Brushes.White, new PointF(x + 10, y + 5));

            using (var dp = new Pen(Color.FromArgb(60, 80, 100), 1f))
                g.DrawLine(dp, x, y + E_RH + 4, x + E_W, y + E_RH + 4);

            for (int i = 0; i < cols.Length; i++)
            {
                int cy = y + E_RH + 4 + i * E_RH;

                if (i % 2 == 1)
                    using (var alt = new SolidBrush(Color.FromArgb(248, 250, 253)))
                        g.FillRectangle(alt, x + 1, cy, E_W - 2, E_RH);

                bool isPk = cols[i].StartsWith("PK");
                bool isFk = cols[i].StartsWith("FK");

                if (isFk)
                {
                    using (var fkBg = new SolidBrush(Color.FromArgb(235, 240, 255)))
                        g.FillRectangle(fkBg, x + 1, cy, E_W - 2, E_RH);
                    using (var tag = new SolidBrush(Color.FromArgb(60, 100, 200)))
                    {
                        g.FillRectangle(tag, x + 6, cy + 5, 22, 12);
                        g.DrawString("FK", new Font("Segoe UI", 6.5f, FontStyle.Bold), Brushes.White, new PointF(x + 7, cy + 6));
                    }
                    g.DrawString(cols[i].Substring(3).Trim(), _erdCol, Brushes.DarkBlue, new PointF(x + 32, cy + 4));
                }
                else if (isPk)
                {
                    using (var tag = new SolidBrush(Color.FromArgb(200, 140, 20)))
                    {
                        g.FillRectangle(tag, x + 6, cy + 5, 22, 12);
                        g.DrawString("PK", new Font("Segoe UI", 6.5f, FontStyle.Bold), Brushes.White, new PointF(x + 7, cy + 6));
                    }
                    g.DrawString(cols[i].Substring(3).Trim(), _erdCol, new SolidBrush(Color.FromArgb(120, 80, 0)), new PointF(x + 32, cy + 4));
                }
                else
                {
                    g.DrawString(cols[i], _erdCol, new SolidBrush(Color.FromArgb(70, 80, 100)), new PointF(x + 10, cy + 4));
                }

                using (var rp = new Pen(Color.FromArgb(220, 225, 235), 0.8f))
                    g.DrawLine(rp, x + 1, cy + E_RH, x + E_W - 1, cy + E_RH);
            }
        }

        private static void DrawErdArrow(Graphics g, Pen pen, int x1, int y1, int x2, int y2)
        {
            g.DrawLine(pen, x1, y1, x2, y2);
            double angle = Math.Atan2(y2 - y1, x2 - x1);
            const int ah = 9;
            float ax1 = (float)(x2 - ah * Math.Cos(angle - 0.45));
            float ay1 = (float)(y2 - ah * Math.Sin(angle - 0.45));
            float ax2 = (float)(x2 - ah * Math.Cos(angle + 0.45));
            float ay2 = (float)(y2 - ah * Math.Sin(angle + 0.45));
            using (var solidPen = new Pen(pen.Color, 1.5f))
            {
                g.DrawLine(solidPen, x2, y2, ax1, ay1);
                g.DrawLine(solidPen, x2, y2, ax2, ay2);
            }
        }

        private static void DrawErdLegend(Graphics g, int x, int y)
        {
            using (var bg = new SolidBrush(Color.FromArgb(248, 250, 252)))
                g.FillRectangle(bg, x, y, 320, 80);
            using (var bp = new Pen(AppTheme.BorderColor, 1f))
                g.DrawRectangle(bp, x, y, 320, 80);

            var lf = new Font("Segoe UI", 8f);
            var lb = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            g.DrawString("Legend", lb, Brushes.DimGray, new PointF(x + 10, y + 8));

            using (var pk = new SolidBrush(Color.FromArgb(200, 140, 20)))
                g.FillRectangle(pk, x + 10, y + 32, 22, 12);
            g.DrawString("PK", new Font("Segoe UI", 6.5f, FontStyle.Bold), Brushes.White, new PointF(x + 11, y + 33));
            g.DrawString("Primary Key", lf, Brushes.DimGray, new PointF(x + 36, y + 30));

            using (var fk = new SolidBrush(Color.FromArgb(60, 100, 200)))
                g.FillRectangle(fk, x + 140, y + 32, 22, 12);
            g.DrawString("FK", new Font("Segoe UI", 6.5f, FontStyle.Bold), Brushes.White, new PointF(x + 141, y + 33));
            g.DrawString("Foreign Key Relationship", lf, Brushes.DimGray, new PointF(x + 166, y + 30));

            using (var ap = new Pen(Color.FromArgb(100, 80, 140, 220), 1.8f) { DashStyle = DashStyle.Dash })
                g.DrawLine(ap, x + 10, y + 60, x + 50, y + 60);
            g.DrawString("FK reference (dashed arrow)", lf, Brushes.DimGray, new PointF(x + 56, y + 54));

            lf.Dispose();
            lb.Dispose();
        }

        // ── Star Schema ───────────────────────────────────────────────────────

        private void StarCanvas_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Subtle dot-grid background
            using (var gridPen = new Pen(Color.FromArgb(12, 0, 0, 128), 1f))
            {
                for (int x = 0; x < 1060; x += 40)
                    g.DrawLine(gridPen, x, 0, x, 800);
                for (int y = 0; y < 800; y += 40)
                    g.DrawLine(gridPen, 0, y, 1060, y);
            }

            // Watermark "FACT" behind central table
            using (var wm = new SolidBrush(Color.FromArgb(7, 30, 41, 59)))
                g.DrawString("FACT", new Font("Segoe UI", 80f, FontStyle.Bold), wm, new PointF(360, 320));

            // ── Connection lines (drawn BEHIND the tables) ────────────────────
            using (var linePen = new Pen(Color.FromArgb(130, 60, 110, 210), 2f))
            {
                // dim_intern (top)   bottom-center → fact top-center
                DrawStarLine(g, linePen, 530, 184, 530, 270);
                // dim_department (NE) left-center → fact right-center
                DrawStarLine(g, linePen, 730,  79, 680, 340);
                // dim_staff (SE)      left-center → fact right-center
                DrawStarLine(g, linePen, 730, 510, 680, 440);
                // dim_date (W)        right-center → fact left-center
                DrawStarLine(g, linePen, 300, 364, 380, 390);
                // dim_project_status (S) top-center → fact bottom-center
                DrawStarLine(g, linePen, 530, 560, 530, 498);
            }

            // ── Dimension tables (teal headers) ───────────────────────────────
            Color dimHdr = Color.FromArgb(13, 110, 100);

            DrawStarTable(g, "dim_intern", 380, 20, dimHdr, "DIM", new[]
            {
                "PK  intern_key  INT (surrogate)",
                "intern_number  VARCHAR(20)",
                "full_name  VARCHAR(100)",
                "division  VARCHAR(100)",
                "cohort_year  INTEGER",
                "email  VARCHAR(100)"
            });

            DrawStarTable(g, "dim_department", 730, 20, dimHdr, "DIM", new[]
            {
                "PK  dept_key  INT (surrogate)",
                "dept_name  VARCHAR(100)",
                "description  TEXT",
                "dept_type  VARCHAR(50)"
            });

            DrawStarTable(g, "dim_staff", 730, 430, dimHdr, "DIM", new[]
            {
                "PK  staff_key  INT (surrogate)",
                "employee_number  VARCHAR(20)",
                "full_name  VARCHAR(100)",
                "position  VARCHAR(100)",
                "department  VARCHAR(100)"
            });

            DrawStarTable(g, "dim_date", 20, 270, dimHdr, "DIM", new[]
            {
                "PK  date_key  INT (YYYYMMDD)",
                "full_date  DATE",
                "year  INTEGER",
                "quarter  INTEGER",
                "month  INTEGER",
                "week_number  INTEGER",
                "day_of_week  VARCHAR(10)"
            });

            DrawStarTable(g, "dim_project_status", 380, 560, dimHdr, "DIM", new[]
            {
                "PK  status_key  INT (surrogate)",
                "status_label  VARCHAR(50)",
                "priority_flag  VARCHAR(10)",
                "process_type  VARCHAR(50)",
                "is_overdue  BOOLEAN"
            });

            // ── Fact table (dark navy header) ─────────────────────────────────
            Color factHdr = Color.FromArgb(22, 33, 62);

            DrawStarTable(g, "fact_projects", 380, 270, factHdr, "FACT", new[]
            {
                "PK  fact_key  BIGSERIAL",
                "FK  intern_key  →  dim_intern",
                "FK  department_key  →  dim_department",
                "FK  supervisor_key  →  dim_staff",
                "FK  status_key  →  dim_project_status",
                "FK  date_key  →  dim_date",
                "MEASURE  progress  INTEGER (0–100)",
                "MEASURE  task_count  INTEGER",
                "MEASURE  tasks_completed  INTEGER"
            });

            // ── Legend ────────────────────────────────────────────────────────
            DrawStarLegend(g, 20, 680);
        }

        // ── Star schema drawing helpers ───────────────────────────────────────

        private static readonly Font _starTitle = new Font("Segoe UI", 9f, FontStyle.Bold);
        private static readonly Font _starCol   = new Font("Segoe UI", 7.8f);
        private const int S_W  = 300;   // star table width
        private const int S_RH = 22;    // star row height

        private static void DrawStarTable(Graphics g, string name, int x, int y,
                                           Color headerColor, string badge, string[] cols)
        {
            int bodyH  = cols.Length * S_RH;
            int totalH = S_RH + 4 + bodyH + 4;

            // Drop shadow
            using (var sh = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
                g.FillRectangle(sh, x + 4, y + 4, S_W, totalH);

            // Header gradient
            Color hdrDark = Color.FromArgb(
                Math.Max(0, headerColor.R - 25),
                Math.Max(0, headerColor.G - 25),
                Math.Max(0, headerColor.B - 25));
            using (var hb = new LinearGradientBrush(
                new Rectangle(x, y, S_W, S_RH + 4),
                headerColor, hdrDark, LinearGradientMode.Horizontal))
                g.FillRectangle(hb, x, y, S_W, S_RH + 4);

            // Body white background
            using (var bb = new SolidBrush(Color.White))
                g.FillRectangle(bb, x, y + S_RH + 4, S_W, bodyH + 4);

            // Border
            using (var bp = new Pen(Color.FromArgb(170, 185, 210), 1.2f))
                g.DrawRectangle(bp, x, y, S_W, totalH);

            // Badge (FACT / DIM) + table name
            Color badgeColor = badge == "FACT"
                ? Color.FromArgb(200, 140, 20)
                : Color.FromArgb(13, 110, 100);
            int badgeW = badge == "FACT" ? 34 : 28;
            using (var badgeBrush = new SolidBrush(badgeColor))
                g.FillRectangle(badgeBrush, x + 6, y + 5, badgeW, 13);
            g.DrawString(badge, new Font("Segoe UI", 6f, FontStyle.Bold),
                Brushes.White, new PointF(x + 7, y + 6));
            g.DrawString(name, _starTitle, Brushes.White, new PointF(x + badgeW + 12, y + 5));

            // Divider
            using (var dp = new Pen(Color.FromArgb(60, 80, 100), 1f))
                g.DrawLine(dp, x, y + S_RH + 4, x + S_W, y + S_RH + 4);

            // Rows
            for (int i = 0; i < cols.Length; i++)
            {
                int cy = y + S_RH + 4 + i * S_RH;

                if (i % 2 == 1)
                    using (var alt = new SolidBrush(Color.FromArgb(248, 250, 253)))
                        g.FillRectangle(alt, x + 1, cy, S_W - 2, S_RH);

                bool isPk      = cols[i].StartsWith("PK");
                bool isFk      = cols[i].StartsWith("FK");
                bool isMeasure = cols[i].StartsWith("MEASURE");

                if (isMeasure)
                {
                    using (var mb = new SolidBrush(Color.FromArgb(230, 248, 235)))
                        g.FillRectangle(mb, x + 1, cy, S_W - 2, S_RH);
                    using (var tag = new SolidBrush(Color.FromArgb(20, 135, 60)))
                    {
                        g.FillRectangle(tag, x + 5, cy + 5, 54, 12);
                        g.DrawString("MEASURE", new Font("Segoe UI", 5.5f, FontStyle.Bold),
                            Brushes.White, new PointF(x + 6, cy + 6));
                    }
                    g.DrawString(cols[i].Substring(8).Trim(), _starCol,
                        new SolidBrush(Color.FromArgb(15, 100, 40)), new PointF(x + 64, cy + 4));
                }
                else if (isFk)
                {
                    using (var fkBg = new SolidBrush(Color.FromArgb(232, 240, 255)))
                        g.FillRectangle(fkBg, x + 1, cy, S_W - 2, S_RH);
                    using (var tag = new SolidBrush(Color.FromArgb(50, 100, 200)))
                    {
                        g.FillRectangle(tag, x + 5, cy + 5, 22, 12);
                        g.DrawString("FK", new Font("Segoe UI", 6.5f, FontStyle.Bold),
                            Brushes.White, new PointF(x + 6, cy + 6));
                    }
                    g.DrawString(cols[i].Substring(3).Trim(), _starCol,
                        Brushes.DarkBlue, new PointF(x + 32, cy + 4));
                }
                else if (isPk)
                {
                    using (var tag = new SolidBrush(Color.FromArgb(195, 135, 15)))
                    {
                        g.FillRectangle(tag, x + 5, cy + 5, 22, 12);
                        g.DrawString("PK", new Font("Segoe UI", 6.5f, FontStyle.Bold),
                            Brushes.White, new PointF(x + 6, cy + 6));
                    }
                    g.DrawString(cols[i].Substring(3).Trim(), _starCol,
                        new SolidBrush(Color.FromArgb(115, 75, 0)), new PointF(x + 32, cy + 4));
                }
                else
                {
                    g.DrawString(cols[i], _starCol,
                        new SolidBrush(Color.FromArgb(65, 75, 95)), new PointF(x + 10, cy + 4));
                }

                using (var rp = new Pen(Color.FromArgb(218, 224, 234), 0.8f))
                    g.DrawLine(rp, x + 1, cy + S_RH, x + S_W - 1, cy + S_RH);
            }
        }

        /// <summary>Draws a line with a hollow circle at the dimension (1) end
        /// and an arrowhead at the fact (many) end — 1:M notation.</summary>
        private static void DrawStarLine(Graphics g, Pen pen, int x1, int y1, int x2, int y2)
        {
            g.DrawLine(pen, x1, y1, x2, y2);

            // Circle at dimension (1) end
            int r = 5;
            using (var circleBrush = new SolidBrush(Color.White))
                g.FillEllipse(circleBrush, x1 - r, y1 - r, r * 2, r * 2);
            g.DrawEllipse(pen, x1 - r, y1 - r, r * 2, r * 2);

            // Arrow at fact (many) end
            double angle = Math.Atan2(y2 - y1, x2 - x1);
            const int ah = 11;
            float ax1 = (float)(x2 - ah * Math.Cos(angle - 0.42));
            float ay1 = (float)(y2 - ah * Math.Sin(angle - 0.42));
            float ax2 = (float)(x2 - ah * Math.Cos(angle + 0.42));
            float ay2 = (float)(y2 - ah * Math.Sin(angle + 0.42));
            using (var solidPen = new Pen(pen.Color, 1.8f))
            {
                g.DrawLine(solidPen, x2, y2, ax1, ay1);
                g.DrawLine(solidPen, x2, y2, ax2, ay2);
            }
        }

        private static void DrawStarLegend(Graphics g, int x, int y)
        {
            using (var bg = new SolidBrush(Color.FromArgb(246, 249, 252)))
                g.FillRectangle(bg, x, y, 580, 92);
            using (var bp = new Pen(AppTheme.BorderColor, 1f))
                g.DrawRectangle(bp, x, y, 580, 92);

            var lf = new Font("Segoe UI", 8f);
            var lb = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            g.DrawString("Legend", lb, Brushes.DimGray, new PointF(x + 10, y + 8));

            // FACT badge
            using (var b = new SolidBrush(Color.FromArgb(200, 140, 20)))
                g.FillRectangle(b, x + 10, y + 32, 34, 13);
            g.DrawString("FACT", new Font("Segoe UI", 6f, FontStyle.Bold), Brushes.White, new PointF(x + 11, y + 33));
            g.DrawString("Central Fact Table (quantitative measures)", lf, Brushes.DimGray, new PointF(x + 50, y + 29));

            // DIM badge
            using (var b = new SolidBrush(Color.FromArgb(13, 110, 100)))
                g.FillRectangle(b, x + 10, y + 52, 28, 13);
            g.DrawString("DIM", new Font("Segoe UI", 6f, FontStyle.Bold), Brushes.White, new PointF(x + 11, y + 53));
            g.DrawString("Dimension Table (descriptive attributes)", lf, Brushes.DimGray, new PointF(x + 44, y + 49));

            // PK badge
            using (var b = new SolidBrush(Color.FromArgb(195, 135, 15)))
                g.FillRectangle(b, x + 290, y + 32, 22, 12);
            g.DrawString("PK", new Font("Segoe UI", 6.5f, FontStyle.Bold), Brushes.White, new PointF(x + 291, y + 33));
            g.DrawString("Surrogate Primary Key", lf, Brushes.DimGray, new PointF(x + 318, y + 29));

            // FK badge
            using (var b = new SolidBrush(Color.FromArgb(50, 100, 200)))
                g.FillRectangle(b, x + 290, y + 52, 22, 12);
            g.DrawString("FK", new Font("Segoe UI", 6.5f, FontStyle.Bold), Brushes.White, new PointF(x + 291, y + 53));
            g.DrawString("Foreign Key (dimension reference)", lf, Brushes.DimGray, new PointF(x + 318, y + 49));

            // MEASURE badge
            using (var b = new SolidBrush(Color.FromArgb(20, 135, 60)))
                g.FillRectangle(b, x + 458, y + 32, 54, 12);
            g.DrawString("MEASURE", new Font("Segoe UI", 5.5f, FontStyle.Bold), Brushes.White, new PointF(x + 459, y + 33));
            g.DrawString("KPI / Metric", lf, Brushes.DimGray, new PointF(x + 459, y + 49));

            // Relationship notation
            using (var relPen = new Pen(Color.FromArgb(130, 60, 110, 210), 2f))
                g.DrawLine(relPen, x + 458, y + 62, x + 510, y + 62);
            g.DrawString("1:M  Dim → Fact relationship", lf, Brushes.DimGray, new PointF(x + 516, y + 57));

            lf.Dispose(); lb.Dispose();
        }

        // ── AI Innovation Hub panel ───────────────────────────────────────────
        private void BuildInnovationPanel()
        {
            // Outer shell: fills the content area
            pnlInnovationContent = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 252)
            };

            // ── Header bar (docked top) ────────────────────────────────────────
            var pnlHead = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 110,
                BackColor = Color.FromArgb(15, 23, 48)
            };
            pnlHead.Paint += (s, ev) =>
            {
                // Subtle gradient overlay
                var g = ev.Graphics;
                using (var br = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Rectangle(0, 0, ((Panel)s).Width, ((Panel)s).Height),
                    Color.FromArgb(30, 60, 120), Color.FromArgb(15, 23, 48),
                    System.Drawing.Drawing2D.LinearGradientMode.Horizontal))
                    g.FillRectangle(br, 0, 0, ((Panel)s).Width, ((Panel)s).Height);
                // Bottom accent line
                using (var pen = new Pen(Color.FromArgb(59, 130, 246), 2f))
                    g.DrawLine(pen, 0, ((Panel)s).Height - 2, ((Panel)s).Width, ((Panel)s).Height - 2);
            };
            pnlHead.Controls.Add(new Label
            {
                Text      = "✦  AI Innovation Hub",
                Font      = new Font("Segoe UI", 19f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = true,
                Location  = new Point(28, 16),
                BackColor = Color.Transparent
            });
            pnlHead.Controls.Add(new Label
            {
                Text      = "Six enterprise-grade AI & GenAI solutions for HR, workforce development and talent management  ·  Powered by Azure OpenAI gpt-4o-mini",
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(148, 194, 255),
                AutoSize  = true,
                Location  = new Point(28, 62),
                BackColor = Color.Transparent
            });
            // Badge
            var lblBadge = new Label
            {
                Text      = "  LIVE  ",
                Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(16, 185, 129),
                AutoSize  = true,
                Location  = new Point(28, 86),
                Padding   = new Padding(4, 2, 4, 2)
            };
            pnlHead.Controls.Add(lblBadge);

            // ── Scrollable body ────────────────────────────────────────────────
            var pnlBody = new Panel
            {
                Dock       = DockStyle.Fill,
                AutoScroll = true,
                BackColor  = Color.FromArgb(245, 247, 252)
            };

            // ── Use case cards grid ────────────────────────────────────────────
            var cardDefs = new[]
            {
                ( "🤖", "AI-Powered Candidate Matching",
                  "Semantic matching of candidate CVs, skills, and profiles to open project roles. Eliminates bias and surfaces top performers automatically using Azure OpenAI embeddings.",
                  Color.FromArgb(37, 99, 235),
                  "You are an AI recruitment expert at Gijima ICT. Demonstrate AI-powered candidate matching. " +
                  "Create a realistic mock scenario: show 3 candidate profiles (name, skills, experience) and 2 open intern project roles. " +
                  "For each candidate-role pair, provide a match score (0-100%), top 3 matching reasons, and a confidence rating. " +
                  "End with a ranked recommendation table. Format clearly with headers and bullets." ),

                ( "📰", "Daily GenAI Tech Brief",
                  "CMS-AI summarises the latest GenAI, LLM, and enterprise AI developments every morning, keeping your entire team ahead of the curve without manual research.",
                  Color.FromArgb(13, 148, 136),
                  "You are an AI technology analyst. Generate today's Daily GenAI Tech Brief for an HR & talent management team. " +
                  "Include: (1) Top 3 GenAI breakthroughs this week with real company examples, " +
                  "(2) 2 enterprise AI adoption stories relevant to HR, " +
                  "(3) 1 South African tech & AI spotlight, " +
                  "(4) 3 actionable takeaways for workforce leaders. " +
                  "Keep it concise, factual, and business-ready. Format with clear numbered sections." ),

                ( "💬", "Conversational HR Assistant",
                  "Natural-language HR policy Q&A for managers and candidates. Resolve HR queries instantly — leave requests, performance reviews, contract extensions — reducing support load by 70%.",
                  Color.FromArgb(124, 58, 237),
                  "You are a knowledgeable HR Assistant for Gijima ICT. Demonstrate a realistic HR Q&A session. " +
                  "Answer these 3 manager questions with accurate, empathetic, policy-aware responses: " +
                  "(1) How do I handle a candidate who missed 3 consecutive check-ins? " +
                  "(2) What is the process for extending an intern contract beyond 6 months? " +
                  "(3) A candidate has raised a workplace concern — what are my steps? " +
                  "Provide structured, professional answers with clear action steps." ),

                ( "📊", "Performance Prediction Engine",
                  "ML models analyse project progress, task completion, and red-flag patterns — predicting candidate success and identifying at-risk interns weeks before issues escalate.",
                  Color.FromArgb(217, 70, 239),
                  "You are an AI performance analyst. Analyse this intern risk profile and provide a predictive assessment: " +
                  "Candidate: 3 red-flagged tasks in past 14 days, 55% project completion rate, 2 missed supervisor check-ins, " +
                  "late submission on 4 of 6 deliverables, low engagement in team messages. " +
                  "Provide: (1) Overall Risk Score (0-100) with risk level label, " +
                  "(2) Top 5 risk factors with severity ratings, " +
                  "(3) Predicted outcome if no intervention (%), " +
                  "(4) Recommended interventions ranked by impact, " +
                  "(5) Predicted success probability after interventions. Format professionally." ),

                ( "📢", "AI Marketing Intelligence",
                  "GenAI crafts targeted, platform-optimised internship announcements and job postings — personalised for LinkedIn, Twitter/X, and internal portals to maximise applicant quality.",
                  Color.FromArgb(234, 88, 12),
                  "You are an expert AI copywriter for Gijima ICT. Generate 3 platform-optimised internship announcements for: " +
                  "Role: Junior Data Analyst Intern | Location: Johannesburg, Gauteng | Duration: 6 months | " +
                  "Skills: SQL, Python basics, Excel, analytical thinking | Start: Immediate. " +
                  "Create distinct versions for: (1) LinkedIn — professional, keyword-rich, 200 words max; " +
                  "(2) Twitter/X — punchy, hashtags, emoji-friendly, 280 chars max; " +
                  "(3) Internal Company Portal — detailed, inclusive, encouraging for all backgrounds. " +
                  "Each must be compelling, accurate, and ready-to-post." ),

                ( "🌐", "Global Candidate Reach",
                  "AI-powered multi-location talent sourcing across all 9 South African provinces and international markets — real-time, cloud-first, bias-free candidate discovery at scale.",
                  Color.FromArgb(5, 150, 105),
                  "You are a global talent acquisition strategist using AI at Gijima ICT. Create a comprehensive AI-sourcing plan to recruit 10 data science interns. " +
                  "Cover: (1) Province-by-province strategy for Gauteng, Western Cape, and KwaZulu-Natal with specific university and TVET partnerships; " +
                  "(2) 2 international markets to target and why; " +
                  "(3) AI tools and channels for each market (LinkedIn AI, HireVue, CV-screening models); " +
                  "(4) Screening criteria and AI-assisted shortlisting process; " +
                  "(5) 8-week timeline from launch to offer. Format as an executive action plan." ),
            };

            int cardW = 340, cardH = 260, cardPad = 20;
            int gridOffsetX = 20, gridOffsetY = 18;

            for (int i = 0; i < cardDefs.Length; i++)
            {
                int col = i % 3, row = i / 3;
                int cx  = col * (cardW + cardPad) + gridOffsetX;
                int cy  = row * (cardH + cardPad) + gridOffsetY;

                var (icon, title, desc, accent, demoPrompt) = cardDefs[i];
                string capturedTitle  = title;
                string capturedPrompt = demoPrompt;
                Color  capturedAccent = accent;

                var card = new Panel
                {
                    Location    = new Point(cx, cy),
                    Size        = new Size(cardW, cardH),
                    BackColor   = Color.White,
                    BorderStyle = BorderStyle.None,
                    Cursor      = Cursors.Default
                };

                card.Paint += (s, ev) =>
                {
                    var g  = ev.Graphics;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    // Shadow
                    using (var sh = new SolidBrush(Color.FromArgb(15, 0, 0, 0)))
                        g.FillRectangle(sh, 3, 3, cardW - 3, cardH - 3);
                    // Card face
                    using (var bb = new SolidBrush(Color.White))
                        g.FillRectangle(bb, 0, 0, cardW - 4, cardH - 4);
                    // Left accent bar
                    using (var ab = new SolidBrush(capturedAccent))
                        g.FillRectangle(ab, 0, 0, 5, cardH - 4);
                    // Top accent line
                    using (var tp = new Pen(Color.FromArgb(80, capturedAccent.R, capturedAccent.G, capturedAccent.B), 1f))
                        g.DrawLine(tp, 5, 0, cardW - 4, 0);
                    // Border
                    using (var bp = new Pen(Color.FromArgb(228, 233, 245), 1f))
                        g.DrawRectangle(bp, 0, 0, cardW - 4, cardH - 4);
                };

                // Icon background pill
                var pnlIconBg = new Panel
                {
                    Location  = new Point(10, 10),
                    Size      = new Size(46, 46),
                    BackColor = Color.FromArgb(22, capturedAccent.R, capturedAccent.G, capturedAccent.B)
                };
                pnlIconBg.Paint += (s2, ev2) =>
                {
                    var gp = new System.Drawing.Drawing2D.GraphicsPath();
                    gp.AddEllipse(0, 0, 46, 46);
                    ((Panel)s2).Region = new Region(gp);
                    ev2.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using (var br2 = new SolidBrush(Color.FromArgb(28, capturedAccent.R, capturedAccent.G, capturedAccent.B)))
                        ev2.Graphics.FillEllipse(br2, 0, 0, 46, 46);
                };
                // Emoji label centred in icon bg
                var lblIcon = new Label
                {
                    Text      = icon,
                    Font      = new Font("Segoe UI Emoji", 18f),
                    AutoSize  = false,
                    Size      = new Size(46, 46),
                    Location  = new Point(0, 0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent
                };
                pnlIconBg.Controls.Add(lblIcon);
                card.Controls.Add(pnlIconBg);

                card.Controls.Add(new Label
                {
                    Text      = title,
                    Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 48),
                    AutoSize  = false,
                    Size      = new Size(cardW - 28, 42),
                    Location  = new Point(12, 64),
                    TextAlign = ContentAlignment.TopLeft,
                    BackColor = Color.Transparent
                });

                card.Controls.Add(new Label
                {
                    Text      = desc,
                    Font      = new Font("Segoe UI", 7.8f),
                    ForeColor = Color.FromArgb(75, 90, 120),
                    AutoSize  = false,
                    Size      = new Size(cardW - 28, 92),
                    Location  = new Point(12, 108),
                    TextAlign = ContentAlignment.TopLeft,
                    BackColor = Color.Transparent
                });

                // ▶ Run Demo button
                var btnDemo = new Button
                {
                    Text      = "▶  Run Live Demo",
                    Size      = new Size(140, 30),
                    Location  = new Point(12, 210),
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                    ForeColor = capturedAccent,
                    BackColor = Color.White,
                    Cursor    = Cursors.Hand
                };
                btnDemo.FlatAppearance.BorderColor = capturedAccent;
                btnDemo.FlatAppearance.BorderSize  = 1;
                btnDemo.FlatAppearance.MouseOverBackColor = Color.FromArgb(22,
                    capturedAccent.R, capturedAccent.G, capturedAccent.B);
                string localTitle  = capturedTitle;
                string localPrompt = capturedPrompt;
                btnDemo.Click += (s, e) => RunCardDemo(localTitle, localPrompt);
                card.Controls.Add(btnDemo);

                // Tag label
                card.Controls.Add(new Label
                {
                    Text      = "Azure OpenAI",
                    Font      = new Font("Segoe UI", 7f),
                    ForeColor = Color.FromArgb(150, 160, 185),
                    AutoSize  = true,
                    Location  = new Point(165, 217),
                    BackColor = Color.Transparent
                });

                pnlBody.Controls.Add(card);
            }

            // ── Live AI Insights section ───────────────────────────────────────
            int insightsTop = 2 * (cardH + cardPad) + gridOffsetY + 20;
            var pnlInsights = new Panel
            {
                Location  = new Point(0, insightsTop),
                Size      = new Size(1060, 480),
                BackColor = Color.FromArgb(14, 18, 32)
            };
            pnlInsights.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Section header bar
            var pnlInsightHead = new Panel
            {
                Location  = new Point(0, 0),
                Size      = new Size(1060, 58),
                BackColor = Color.FromArgb(20, 26, 50)
            };
            pnlInsightHead.Controls.Add(new Label
            {
                Text      = "⚡  Live AI Insights",
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = true,
                Location  = new Point(20, 8),
                BackColor = Color.Transparent
            });
            pnlInsightHead.Controls.Add(new Label
            {
                Text      = "Powered by Azure OpenAI gpt-4o-mini  ·  Real-time enterprise AI intelligence",
                Font      = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(148, 180, 240),
                AutoSize  = true,
                Location  = new Point(20, 34),
                BackColor = Color.Transparent
            });
            pnlInsights.Controls.Add(pnlInsightHead);

            btnGetInsights = new ModernButton
            {
                Text     = "✦  Get Today's Full AI Report",
                Size     = new Size(230, 38),
                Location = new Point(20, 68),
                Variant  = ButtonVariant.Primary,
                Font     = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnGetInsights.Click += BtnGetInsights_Click;
            pnlInsights.Controls.Add(btnGetInsights);

            lblInsightsStatus = new Label
            {
                Text      = "Click a card's ▶ Run Live Demo or the button above to generate AI output.",
                Font      = new Font("Segoe UI", 8f, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 180, 255),
                AutoSize  = true,
                Location  = new Point(264, 78)
            };
            pnlInsights.Controls.Add(lblInsightsStatus);

            rtbAiInsights = new RichTextBox
            {
                Location    = new Point(20, 116),
                Size        = new Size(1020, 346),
                ReadOnly    = true,
                BackColor   = Color.FromArgb(18, 24, 42),
                ForeColor   = Color.FromArgb(210, 225, 255),
                BorderStyle = BorderStyle.None,
                Font        = new Font("Consolas", 9.5f),
                ScrollBars  = RichTextBoxScrollBars.Vertical,
                WordWrap    = true
            };
            rtbAiInsights.Text =
                "Welcome to the AI Innovation Hub.\r\n\r\n" +
                "Click  ▶ Run Live Demo  on any use-case card above to see a real LLM demonstration.\r\n" +
                "Click  ✦ Get Today's Full AI Report  for a comprehensive AI trends briefing.\r\n\r\n" +
                "─────────────────────────────────────────────────────────────────\r\n" +
                "Available demonstrations:\r\n\r\n" +
                "  🤖  AI-Powered Candidate Matching   — semantic CV-to-role matching with scores\r\n" +
                "  📰  Daily GenAI Tech Brief          — live tech news summary for your team\r\n" +
                "  💬  Conversational HR Assistant     — natural-language HR policy Q&A\r\n" +
                "  📊  Performance Prediction Engine   — risk scoring & intervention planning\r\n" +
                "  📢  AI Marketing Intelligence       — platform-optimised job announcement copy\r\n" +
                "  🌐  Global Candidate Reach          — multi-province & international sourcing plan\r\n\r\n" +
                "─────────────────────────────────────────────────────────────────\r\n" +
                "All outputs are generated in real-time by Azure OpenAI gpt-4o-mini.";

            pnlInsights.Controls.Add(rtbAiInsights);
            pnlInsights.Resize += (s, e) =>
            {
                int w = ((Panel)s).Width - 40;
                rtbAiInsights.Width  = w;
                pnlInsightHead.Width = ((Panel)s).Width;
            };

            pnlBody.Controls.Add(pnlInsights);

            // Fill must be added first; Top dock added last so it is processed first
            pnlInnovationContent.Controls.Add(pnlBody);
            pnlInnovationContent.Controls.Add(pnlHead);
        }

        // ── Widget factories ──────────────────────────────────────────────────

        private Button CreateNavButton(string text, string iconLetter, int top, bool isActive)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = new Point(0, top),
                Size      = new Size(AppTheme.SidebarWidth, 40),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font      = AppTheme.FontSidebar,
                ForeColor = AppTheme.TextSidebar,
                BackColor = isActive ? AppTheme.SidebarActive : Color.Transparent,
                Cursor    = Cursors.Hand,
                Padding   = new Padding(16, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = AppTheme.SidebarHover;
            return btn;
        }

        private DataGridView CreateDataGrid(Point location)
        {
            var dgv = new DataGridView
            {
                Location              = location,
                Size                  = new Size(900, 480),
                BackgroundColor       = Color.White,
                BorderStyle           = BorderStyle.FixedSingle,
                CellBorderStyle       = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor             = AppTheme.BorderColor,
                Font                  = AppTheme.FontBody,
                RowHeadersVisible     = false,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                ReadOnly              = true,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect           = false,
                AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars            = ScrollBars.Both,
                Anchor                = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.ContentBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.TextSecondary;
            dgv.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding   = new Padding(8, 0, 0, 0);
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.DefaultCellStyle.BackColor           = Color.White;
            dgv.DefaultCellStyle.ForeColor           = AppTheme.TextPrimary;
            dgv.DefaultCellStyle.Padding             = new Padding(8, 0, 0, 0);
            dgv.DefaultCellStyle.SelectionBackColor  = AppTheme.PrimaryLight;
            dgv.DefaultCellStyle.SelectionForeColor  = AppTheme.TextPrimary;
            dgv.RowTemplate.Height = 38;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private TextBox CreateSearchBox(int x, int y, int width)
        {
            var tb = new TextBox
            {
                Location    = new Point(x, y),
                Size        = new Size(width, 28),
                BorderStyle = BorderStyle.FixedSingle,
                Font        = AppTheme.FontBody,
                BackColor   = AppTheme.ContentBg,
                ForeColor   = AppTheme.TextPrimary,
                Text        = "Search..."
            };
            tb.GotFocus  += (s, e) => { if (tb.Text == "Search...") { tb.Text = ""; tb.ForeColor = AppTheme.TextPrimary; } };
            tb.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = "Search..."; tb.ForeColor = AppTheme.TextMuted; } };
            return tb;
        }

        private static DataGridViewTextBoxColumn HiddenCol(string name) =>
            new DataGridViewTextBoxColumn { Name = name, HeaderText = name, Visible = false };

        private static DataGridViewTextBoxColumn Col(string header, int width) =>
            new DataGridViewTextBoxColumn
            {
                HeaderText = header,
                Width      = width,
                SortMode   = DataGridViewColumnSortMode.Automatic
            };

        private static void StyleListView(ListView lv)
        {
            lv.OwnerDraw = true;
            lv.DrawColumnHeader += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(AppTheme.ContentBg), e.Bounds);
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                TextRenderer.DrawText(e.Graphics, e.Header.Text,
                    new Font("Segoe UI", 8.5f, FontStyle.Bold), e.Bounds,
                    AppTheme.TextSecondary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            };
            lv.DrawItem    += (s, e) => e.DrawDefault = true;
            lv.DrawSubItem += (s, e) => e.DrawDefault = true;
        }

        private static string GetTimeOfDay()
        {
            int h = DateTime.Now.Hour;
            return h < 12 ? "morning" : h < 17 ? "afternoon" : "evening";
        }

        // ── Approval Queue panel ──────────────────────────────────────────────
        private void BuildApprovalsPanel()
        {
            pnlApprovalsContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            // Header banner
            var pnlBanner = new Panel { Location = new Point(0, 0), Height = 60, BackColor = Color.White };
            pnlBanner.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, pnlBanner.Height - 1, pnlBanner.Width, pnlBanner.Height - 1);
            };
            pnlApprovalsContent.Resize += (s, e) => pnlBanner.Width = pnlApprovalsContent.Width;

            btnApproveUser   = new ModernButton { Text = "✔  Approve",            Location = new Point(8,   14), Size = new Size(120, 32), Variant = ButtonVariant.Success };
            btnRejectUser    = new ModernButton { Text = "✖  Reject",             Location = new Point(136, 14), Size = new Size(100, 32), Variant = ButtonVariant.Danger };
            btnReqCorrection = new ModernButton { Text = "✏  Request Correction", Location = new Point(244, 14), Size = new Size(170, 32), Variant = ButtonVariant.Azure };
            lblApprovalCount = new Label { Text = "0 pending", Font = AppTheme.FontBodySmall, ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(424, 22) };

            btnApproveUser.Click   += btnApproveUser_Click;
            btnRejectUser.Click    += btnRejectUser_Click;
            btnReqCorrection.Click += btnReqCorrection_Click;

            pnlBanner.Controls.AddRange(new Control[] { btnApproveUser, btnRejectUser, btnReqCorrection, lblApprovalCount });

            // Info label
            var lblInfo = new Label
            {
                Text      = "Accounts listed here have completed email verification and are awaiting admin approval to become active.",
                Font      = AppTheme.FontBodySmall,
                ForeColor = AppTheme.Info,
                AutoSize  = true,
                Location  = new Point(0, 68)
            };

            // Grid
            // Columns: 0=UserId, 1=Username, 2=Email, 3=Role, 4=AccessLevel, 5=EmailVerified, 6=Created, 7=Status
            dgvApprovals = CreateDataGrid(new Point(0, 90));
            dgvApprovals.Columns.AddRange(
                HiddenCol("UserID"),
                Col("Username",       120),
                Col("Email",          200),
                Col("Role",            80),
                Col("Access Level",   110),
                Col("Email Verified",  95),
                Col("Registered",     110),
                Col("Status",          90)
            );

            pnlApprovalsContent.Resize += (s, e) =>
            {
                dgvApprovals.Width  = pnlApprovalsContent.Width;
                dgvApprovals.Height = Math.Max(100, pnlApprovalsContent.Height - 94);
            };

            pnlApprovalsContent.Controls.AddRange(new Control[] { pnlBanner, lblInfo, dgvApprovals });
        }

        // ── Audit Trail panel ─────────────────────────────────────────────────
        private void BuildAuditTrailPanel()
        {
            pnlAuditContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            var pnlToolbar = new Panel { Location = new Point(0, 0), Height = 60, BackColor = Color.White };
            pnlToolbar.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(AppTheme.BorderColor))
                    e.Graphics.DrawLine(pen, 0, pnlToolbar.Height - 1, pnlToolbar.Width, pnlToolbar.Height - 1);
            };
            pnlAuditContent.Resize += (s, e) => pnlToolbar.Width = pnlAuditContent.Width;

            txtAuditSearch = new TextBox
            {
                Location = new Point(8, 16), Size = new Size(200, 28),
                BorderStyle = BorderStyle.FixedSingle, Font = AppTheme.FontBody,
                BackColor = AppTheme.ContentBg
            };

            dtpAuditFrom = new DateTimePicker { Location = new Point(216, 16), Size = new Size(130, 28), Format = DateTimePickerFormat.Short, Font = AppTheme.FontBody, Value = DateTime.Today.AddDays(-30) };
            dtpAuditTo   = new DateTimePicker { Location = new Point(354, 16), Size = new Size(130, 28), Format = DateTimePickerFormat.Short, Font = AppTheme.FontBody, Value = DateTime.Today };

            btnAuditFilter = new ModernButton { Text = "🔍 Search", Location = new Point(492, 13), Size = new Size(90, 32), Variant = ButtonVariant.Primary };
            lblAuditCount  = new Label { Text = "0 entries", Font = AppTheme.FontBodySmall, ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(592, 22) };

            btnAuditFilter.Click += btnAuditFilter_Click;

            pnlToolbar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Search:", AutoSize = true, Location = new Point(8, 0), ForeColor = AppTheme.TextSecondary, Font = AppTheme.FontBodySmall },
                txtAuditSearch,
                new Label { Text = "From:", AutoSize = true, Location = new Point(216, 0), ForeColor = AppTheme.TextSecondary, Font = AppTheme.FontBodySmall },
                dtpAuditFrom,
                new Label { Text = "To:", AutoSize = true, Location = new Point(354, 0), ForeColor = AppTheme.TextSecondary, Font = AppTheme.FontBodySmall },
                dtpAuditTo,
                btnAuditFilter, lblAuditCount
            });

            // Grid: 0=Username, 1=Action, 2=Details, 3=Timestamp
            dgvAuditLog = CreateDataGrid(new Point(0, 68));
            dgvAuditLog.Columns.AddRange(
                Col("User",      120),
                Col("Action",    180),
                Col("Details",   420),
                Col("Date/Time", 140)
            );

            pnlAuditContent.Resize += (s, e) =>
            {
                pnlToolbar.Width = pnlAuditContent.Width;
                dgvAuditLog.Width  = pnlAuditContent.Width;
                dgvAuditLog.Height = Math.Max(100, pnlAuditContent.Height - 72);
            };

            pnlAuditContent.Controls.AddRange(new Control[] { pnlToolbar, dgvAuditLog });
        }

        // ── Meeting Readiness section (added to dashboard) ────────────────────
        private void BuildMeetingReadinessSection(Panel parent, int y)
        {
            // Section title
            parent.Controls.Add(new Label
            {
                Text      = "Meeting Readiness Board",
                Font      = AppTheme.FontH3,
                ForeColor = AppTheme.TextPrimary,
                AutoSize  = true,
                Location  = new Point(0, y)
            });

            // Three columns: Red | Yellow | Green
            pnlMeetingBoard = new Panel
            {
                Location  = new Point(0, y + 28),
                Size      = new Size(960, 200),
                BackColor = Color.Transparent
            };

            // Red column
            var pnlRed = new Panel { Location = new Point(0, 0), Size = new Size(310, 200), BackColor = Color.FromArgb(255, 243, 244) };
            pnlRed.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(220, 53, 69), 1.5f))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlRed.Width - 1, pnlRed.Height - 1);
            };
            pnlRed.Controls.Add(new Label { Text = "🔴  Overdue — Extra 2 Days", Font = AppTheme.FontH3, ForeColor = Color.FromArgb(220, 53, 69), AutoSize = true, Location = new Point(8, 8) });
            flpMeetRed = new FlowLayoutPanel { Location = new Point(0, 34), Size = new Size(310, 162), FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(6) };
            pnlRed.Controls.Add(flpMeetRed);

            // Yellow column
            var pnlYellow = new Panel { Location = new Point(320, 0), Size = new Size(310, 200), BackColor = Color.FromArgb(255, 252, 235) };
            pnlYellow.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(200, 150, 0), 1.5f))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlYellow.Width - 1, pnlYellow.Height - 1);
            };
            pnlYellow.Controls.Add(new Label { Text = "🟡  Present at Next Meeting", Font = AppTheme.FontH3, ForeColor = Color.FromArgb(140, 100, 0), AutoSize = true, Location = new Point(8, 8) });
            flpMeetYellow = new FlowLayoutPanel { Location = new Point(0, 34), Size = new Size(310, 162), FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(6) };
            pnlYellow.Controls.Add(flpMeetYellow);

            // Green column
            var pnlGreen = new Panel { Location = new Point(640, 0), Size = new Size(310, 200), BackColor = Color.FromArgb(236, 253, 245) };
            pnlGreen.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(40, 167, 69), 1.5f))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlGreen.Width - 1, pnlGreen.Height - 1);
            };
            pnlGreen.Controls.Add(new Label { Text = "🟢  Completed — Celebrate!", Font = AppTheme.FontH3, ForeColor = Color.FromArgb(21, 128, 61), AutoSize = true, Location = new Point(8, 8) });
            flpMeetGreen = new FlowLayoutPanel { Location = new Point(0, 34), Size = new Size(310, 162), FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(6) };
            pnlGreen.Controls.Add(flpMeetGreen);

            pnlMeetingBoard.Controls.AddRange(new Control[] { pnlRed, pnlYellow, pnlGreen });

            // Risk Alerts
            parent.Controls.Add(new Label
            {
                Text      = "⚠  Risk Alerts",
                Font      = AppTheme.FontH3,
                ForeColor = AppTheme.Danger,
                AutoSize  = true,
                Location  = new Point(0, y + 242)
            });

            pnlRiskAlerts = new Panel
            {
                Location    = new Point(0, y + 268),
                Size        = new Size(960, 130),
                BackColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            flpRiskItems = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents  = false,
                AutoScroll    = true,
                Padding       = new Padding(8)
            };
            pnlRiskAlerts.Controls.Add(flpRiskItems);

            parent.Controls.AddRange(new Control[] { pnlMeetingBoard, pnlRiskAlerts });
        }

    }
}
