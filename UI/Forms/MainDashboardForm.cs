using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using InternManagementSystem.Data;
using InternManagementSystem.Models;
using InternManagementSystem.Services;
using InternManagementSystem.UI.Controls;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Forms
{
    public partial class MainDashboardForm : Form
    {
        private Panel  _currentPanel;
        private Button _activeNavButton;

        private readonly InternRepository       _internRepo   = new InternRepository();
        private readonly StaffRepository        _staffRepo    = new StaffRepository();
        private readonly DepartmentRepository   _deptRepo     = new DepartmentRepository();
        private readonly UserRepository         _userRepo     = new UserRepository();
        private readonly ProjectRepository      _projRepo     = new ProjectRepository();
        private readonly MessageRepository      _msgRepo      = new MessageRepository();
        private readonly ProjectTaskRepository  _taskRepo     = new ProjectTaskRepository();

        private StatCard cardInterns, cardStaff, cardDepts, cardCompleted;

        // Messaging state
        private int    _selectedOtherUserId;
        private string _selectedOtherName;

        // Singleton chatbot — one instance per application session
        private static FloatingChatbotForm _chatbotInstance;

        public MainDashboardForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            ConfigureForRole();
            if (!AppSession.IsCandidate)
            {
                ApplyAccessLevelRestrictions();
                LoadDashboard();
            }
            else
            {
                LoadCandidateDefault();
            }
        }

        // ── Role-based nav / panel visibility ────────────────────────────────
        private void ConfigureForRole()
        {
            if (AppSession.IsCandidate)
            {
                // Candidates: Dashboard, My Profile, Managers, My Projects, Messages, AI Hub
                btnNavDashboard.Visible  = true;
                btnNavInterns.Visible    = true;   // own profile
                btnNavStaff.Visible      = true;   // candidates can view managers (read-only)
                btnNavDepts.Visible      = false;
                btnNavReports.Visible    = false;
                btnNavSchema.Visible     = false;
                btnNavApprovals.Visible  = false;
                btnNavAudit.Visible      = false;
                btnNavInnovation.Visible = true;
                btnNavMessages.Visible   = true;
                btnNavMyProjects.Visible = true;

                // Hide all action buttons — candidates are read-only viewers
                btnAddIntern.Visible            = false;
                btnEditIntern.Visible           = false;
                btnDeleteIntern.Visible         = false;
                btnGrantCandidateAccess.Visible = false;
                btnChangeCredentials.Visible    = false;

                btnAddStaff.Visible             = false;
                btnEditStaff.Visible            = false;
                btnDeleteStaff.Visible          = false;
                btnGrantAccess.Visible          = false;
                btnChangeCredentialsMgr.Visible = false;
            }
            else
            {
                // Staff / Admin
                btnNavMessages.Visible   = true;
                btnNavMyProjects.Visible = false;
                btnNavApprovals.Visible  = true;   // Admin + Manager (not candidates)
                btnNavAudit.Visible      = AppSession.IsAdmin;
                btnNavInnovation.Visible = true;   // Admin + Manager
                btnGrantCandidateAccess.Visible = AppSession.IsAdmin || AppSession.CurrentUser?.HasFullControl == true;
            }
        }

        // ── Access level UI enforcement ───────────────────────────────────────
        private void ApplyAccessLevelRestrictions()
        {
            bool canWrite  = AppSession.CanWrite;
            bool canDelete = AppSession.CanDelete;
            bool isAdmin   = AppSession.IsAdmin;

            // Candidate toolbar — any manager/admin can add, edit & initiate access requests
            bool isManagerOrAdmin = !AppSession.IsCandidate;
            btnAddIntern.Visible             = isManagerOrAdmin;
            btnEditIntern.Visible            = isManagerOrAdmin;
            btnDeleteIntern.Visible          = canDelete || isAdmin;
            btnGrantCandidateAccess.Visible  = isManagerOrAdmin;  // managers can initiate; admin approves
            btnChangeCredentials.Visible     = isAdmin;

            // Manager toolbar — add/edit needs WriteModify+; delete & grant & change-login need Admin
            btnAddStaff.Visible             = canWrite || isAdmin;
            btnEditStaff.Visible            = canWrite || isAdmin;
            btnDeleteStaff.Visible          = isAdmin;
            btnGrantAccess.Visible          = isAdmin;
            btnChangeCredentialsMgr.Visible = isAdmin;

            // Dept toolbar
            btnAddDept.Visible    = isAdmin;
            btnEditDept.Visible   = isAdmin;
            btnDeleteDept.Visible = isAdmin;

            // Project panel — all non-candidates can assign; delete requires FullControl
            bool isStaffOrAdmin = !AppSession.IsCandidate;
            btnAddProject.Visible     = isStaffOrAdmin;
            btnEditProject.Visible    = isStaffOrAdmin;
            btnDeleteProject.Visible  = canDelete || isAdmin;
            btnApproveProject.Visible = AppSession.CanApprove || isAdmin;
        }

        // ── Dashboard ─────────────────────────────────────────────────────────
        private void LoadDashboard()
        {
            ShowPanel(pnlDashboardContent);
            SetActiveNav(btnNavDashboard);
            SetPageTitle("Dashboard");
            RefreshStats();
            LoadRecentActivity();
            LoadDashboardCharts();
            CheckUnreadMessages();
            LoadMeetingReadiness();
            LoadRiskAlerts();
            // Update approval badge on nav button
            try { btnNavApprovals.Text = $"  Approvals ({_userRepo.GetPendingCount()})"; } catch { }
        }

        private void RefreshStats()
        {
            try
            {
                cardInterns.Value   = _internRepo.GetTotalCount("Active").ToString();
                cardInterns.SubText = $"{_internRepo.GetTotalCount("All")} total";
                cardStaff.Value     = _staffRepo.GetTotalCount(true).ToString();
                cardStaff.SubText   = "Active managers";
                cardDepts.Value     = _deptRepo.GetAll().Count.ToString();
                cardDepts.SubText   = "All departments";
                cardCompleted.Value   = _projRepo.GetTotalCount("Completed").ToString();
                cardCompleted.SubText = "Projects approved";
                pnlDashboardContent.Invalidate(true);
            }
            catch { }
        }

        private void LoadRecentActivity()
        {
            try
            {
                lvActivity.Items.Clear();
                foreach (var (action, details, ts) in _userRepo.GetRecentActivity(12))
                {
                    var item = new ListViewItem(ts.ToString("dd MMM HH:mm"));
                    item.SubItems.Add(action);
                    item.SubItems.Add(details);
                    lvActivity.Items.Add(item);
                }
            }
            catch { }
        }

        private void LoadDashboardCharts()
        {
            try
            {
                chartDivision.Series.Clear();
                var pie = new Series("Divisions") { ChartType = SeriesChartType.Pie };
                pie["PieLabelStyle"] = "Outside";
                pie["PieLineColor"]  = "Black";
                pie.IsValueShownAsLabel = true;
                pie.LabelFormat = "{0}";
                var divData = _internRepo.GetDivisionDistribution();
                if (divData.Count == 0)
                    pie.Points.AddXY("No Active Candidates", 1);
                else
                    foreach (var (div, cnt) in divData)
                        pie.Points.AddXY(div, cnt);
                chartDivision.Series.Add(pie);
                chartDivision.Invalidate();

                chartDepts.Series.Clear();
                var barInterns = new Series("Candidates") { ChartType = SeriesChartType.Column, Color = AppTheme.Primary };
                var barStaff   = new Series("Managers")   { ChartType = SeriesChartType.Column, Color = AppTheme.Success };
                barInterns.IsValueShownAsLabel = true;
                barStaff.IsValueShownAsLabel   = true;

                foreach (var (name, ic, sc) in _deptRepo.GetDeptCounts())
                {
                    string shortName = name.Length > 12 ? name.Substring(0, 11) + "…" : name;
                    barInterns.Points.AddXY(shortName, ic);
                    barStaff.Points.AddXY(shortName, sc);
                }
                chartDepts.Series.Add(barInterns);
                chartDepts.Series.Add(barStaff);
                chartDepts.Invalidate();
            }
            catch { }
        }

        private void CheckUnreadMessages()
        {
            try
            {
                int unread = _msgRepo.GetUnreadCountForUser(AppSession.CurrentUser.Id);
                if (unread > 0)
                    lblUnreadBanner.Text = $"  📬  You have {unread} unread message{(unread > 1 ? "s" : "")}.   Click Messages to view.";
                lblUnreadBanner.Visible = unread > 0;
            }
            catch { lblUnreadBanner.Visible = false; }
        }

        // ── Navigation ────────────────────────────────────────────────────────
        private void btnNavDashboard_Click(object s, EventArgs e)
        {
            ShowPanel(pnlDashboardContent); SetActiveNav((Button)s); SetPageTitle("Dashboard");
            RefreshStats(); LoadRecentActivity(); LoadDashboardCharts(); CheckUnreadMessages();
            LoadMeetingReadiness(); LoadRiskAlerts();
        }

        private void btnNavInterns_Click(object s, EventArgs e)
        {
            if (AppSession.IsCandidate)
            {
                LoadCandidateProfile();
                SetPageTitle("Candidate");
            }
            else
            {
                LoadCandidatePanel();
                SetPageTitle("Candidates");
            }
            ShowPanel(pnlInternContent); SetActiveNav((Button)s);
        }

        private void btnNavStaff_Click(object s, EventArgs e)
        {
            ShowPanel(pnlStaffContent); SetActiveNav((Button)s);
            SetPageTitle("Managers"); LoadManagerPanel();
        }

        private void btnNavDepts_Click(object s, EventArgs e)
        {
            ShowPanel(pnlDeptContent); SetActiveNav((Button)s);
            SetPageTitle("Departments"); LoadDeptPanel();
        }

        private void btnNavReports_Click(object s, EventArgs e)
        {
            ShowPanel(pnlReportsContent); SetActiveNav((Button)s);
            SetPageTitle("Reports"); LoadReportsPanel();
        }

        private void btnNavSchema_Click(object s, EventArgs e)
        {
            ShowPanel(pnlSchemaContent); SetActiveNav((Button)s);
            SetPageTitle("DB Schema"); pnlSchemaContent.Invalidate();
        }

        private void btnNavInnovation_Click(object s, EventArgs e)
        {
            ShowPanel(pnlInnovationContent); SetActiveNav((Button)s);
            SetPageTitle("AI Hub");
        }

        private void btnNavMessages_Click(object s, EventArgs e)
        {
            ShowPanel(pnlMessagesContent); SetActiveNav((Button)s);
            SetPageTitle("Messages"); LoadMessagesPanel();
        }

        private void btnNavMyProjects_Click(object s, EventArgs e)
        {
            ShowPanel(pnlMyProjectsContent); SetActiveNav((Button)s);
            SetPageTitle("My Projects"); LoadKanbanPanel();
        }

        private void btnNavLogout_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Sign Out",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new AuthService().Logout();
                this.Close();
            }
        }

        private void ShowPanel(Panel panel)
        {
            foreach (Control c in pnlContent.Controls) c.Visible = false;
            panel.Visible = true;
            _currentPanel = panel;
        }

        private void SetPageTitle(string title)
        {
            if (lblPageTitle != null) lblPageTitle.Text = title;
        }

        private void SetActiveNav(Button btn)
        {
            if (_activeNavButton != null)
            {
                _activeNavButton.BackColor = Color.Transparent;
                _activeNavButton.ForeColor = AppTheme.TextSidebar;
            }
            btn.BackColor    = AppTheme.SidebarActive;
            btn.ForeColor    = Color.White;
            _activeNavButton = btn;
        }

        // ── Candidate default view ────────────────────────────────────────────
        private void LoadCandidateDefault()
        {
            LoadCandidateProfile();
            ShowPanel(pnlInternContent);
            SetActiveNav(btnNavInterns);
            SetPageTitle("Candidate");
        }

        private void LoadCandidateProfile()
        {
            if (!AppSession.LinkedInternId.HasValue) return;
            try
            {
                var intern  = _internRepo.GetById(AppSession.LinkedInternId.Value);
                var interns = intern != null ? new List<Intern> { intern } : new List<Intern>();
                PopulateCandidateGrid(interns);
                lblInternCount.Text = "Showing your profile";
            }
            catch (Exception ex) { ShowErr("Error loading your profile: " + ex.Message); }
        }

        // ── Candidate panel (admin/staff view = all; candidate = self) ────────
        private void LoadCandidatePanel()
        {
            try
            {
                var interns = _internRepo.GetAll();
                PopulateCandidateGrid(interns);
                lblInternCount.Text = $"Showing {interns.Count} records";
            }
            catch (Exception ex) { ShowErr("Error loading candidates: " + ex.Message); }
        }

        private void PopulateCandidateGrid(List<Intern> interns)
        {
            dgvInterns.Rows.Clear();
            foreach (var i in interns)
            {
                bool hasAccount = i.UserId.HasValue;
                int row = dgvInterns.Rows.Add(
                    i.Id, i.InternNumber, i.FullName, i.Email,
                    i.DepartmentName, i.Division, i.University,
                    i.StartDate?.ToString("dd MMM yyyy") ?? "—",
                    i.EndDate?.ToString("dd MMM yyyy") ?? "—",
                    i.Status, i.SupervisorName,
                    hasAccount ? "✓ Linked" : "— None");
                StyleStatusCell(dgvInterns.Rows[row].Cells[9], i.Status);
                // Style System Account cell (col 11)
                var acctCell = dgvInterns.Rows[row].Cells[11];
                acctCell.Style.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                acctCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (hasAccount)
                {
                    acctCell.Style.ForeColor = Color.FromArgb(22, 135, 90);   // green
                    acctCell.Style.BackColor = Color.FromArgb(209, 246, 230);  // light green
                }
                else
                {
                    acctCell.Style.ForeColor = Color.FromArgb(108, 117, 125); // grey
                    acctCell.Style.BackColor = Color.FromArgb(241, 243, 245); // light grey
                }
            }
        }

        private void txtInternSearch_TextChanged(object s, EventArgs e) => FilterCandidates();
        private void cboInternDept_SelectedIndexChanged(object s, EventArgs e) => FilterCandidates();

        private void FilterCandidates()
        {
            if (AppSession.IsCandidate) return; // Candidates always see only themselves
            try
            {
                int? deptId = null;
                if (cboInternDept.SelectedItem is Department d && d.Id > 0) deptId = d.Id;
                var interns = _internRepo.Search(txtInternSearch.Text, deptId, null);
                PopulateCandidateGrid(interns);
                lblInternCount.Text = $"Showing {interns.Count} records";
            }
            catch { }
        }

        private void btnAddIntern_Click(object s, EventArgs e)
        {
            using (var dlg = new AddEditInternDialog())
                if (dlg.ShowDialog() == DialogResult.OK) { LoadCandidatePanel(); RefreshStats(); }
        }

        private void btnEditIntern_Click(object s, EventArgs e)
        {
            if (dgvInterns.SelectedRows.Count == 0) return;
            var intern = _internRepo.GetById((int)dgvInterns.SelectedRows[0].Cells[0].Value);
            if (intern == null) return;
            using (var dlg = new AddEditInternDialog(intern))
                if (dlg.ShowDialog() == DialogResult.OK) { LoadCandidatePanel(); RefreshStats(); }
        }

        private void btnDeleteIntern_Click(object s, EventArgs e)
        {
            if (dgvInterns.SelectedRows.Count == 0) return;
            int    id   = (int)dgvInterns.SelectedRows[0].Cells[0].Value;
            string name = dgvInterns.SelectedRows[0].Cells[2].Value?.ToString() ?? "";
            if (MessageBox.Show($"Delete candidate '{name}'? This action cannot be undone.", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _internRepo.Delete(id);
                _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Delete Candidate", $"Deleted candidate ID {id}: {name}");
                LoadCandidatePanel(); RefreshStats();
            }
        }

        private void btnGrantCandidateAccess_Click(object s, EventArgs e)
        {
            using (var dlg = new GrantCandidateAccessDialog())
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    LoadCandidatePanel();
                    RefreshPendingBadge();
                }
        }

        private void btnChangeCredentials_Click(object s, EventArgs e)
        {
            if (dgvInterns.SelectedRows.Count == 0) return;
            var intern = _internRepo.GetById((int)dgvInterns.SelectedRows[0].Cells[0].Value);
            if (intern == null) return;
            if (!intern.UserId.HasValue)
            {
                MessageBox.Show(
                    "This candidate does not have a login account yet.\nUse 'Grant Login' to create one first.",
                    "No Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var user = _userRepo.GetById(intern.UserId.Value);
            if (user == null) return;
            using (var dlg = new ChangeCredentialsDialog(user))
                if (dlg.ShowDialog() == DialogResult.OK) LoadCandidatePanel();
        }

        private void dgvInterns_CellDoubleClick(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && AppSession.CanWrite && !AppSession.IsCandidate)
                btnEditIntern_Click(s, e);
        }

        // ── Manager (Staff) panel ─────────────────────────────────────────────
        private void LoadManagerPanel()
        {
            try
            {
                var staff = _staffRepo.GetAll();
                PopulateManagerGrid(staff);
                lblStaffCount.Text = $"Showing {staff.Count} records";
            }
            catch (Exception ex) { ShowErr("Error loading managers: " + ex.Message); }
        }

        private void PopulateManagerGrid(List<Staff> staff)
        {
            dgvStaff.Rows.Clear();
            foreach (var s in staff)
            {
                bool hasAccount = s.UserId.HasValue;
                int row = dgvStaff.Rows.Add(
                    s.Id, s.EmployeeNumber, s.FullName, s.Email,
                    s.Phone, s.Position, s.DepartmentName,
                    s.StartDate?.ToString("dd MMM yyyy") ?? "—",
                    s.IsActive ? "Active" : "Inactive",
                    hasAccount ? "✓ Linked" : "— None");
                StyleStatusCell(dgvStaff.Rows[row].Cells[8], s.IsActive ? "Active" : "Inactive");
                // Style System Account cell (col 9)
                var acctCell = dgvStaff.Rows[row].Cells[9];
                acctCell.Style.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                acctCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (hasAccount)
                {
                    acctCell.Style.ForeColor = Color.FromArgb(22, 135, 90);
                    acctCell.Style.BackColor = Color.FromArgb(209, 246, 230);
                }
                else
                {
                    acctCell.Style.ForeColor = Color.FromArgb(108, 117, 125);
                    acctCell.Style.BackColor = Color.FromArgb(241, 243, 245);
                }
            }
        }

        private void txtStaffSearch_TextChanged(object s, EventArgs e) => FilterManagers();
        private void cboStaffDept_SelectedIndexChanged(object s, EventArgs e) => FilterManagers();

        private void FilterManagers()
        {
            try
            {
                int? deptId = null;
                if (cboStaffDept.SelectedItem is Department d && d.Id > 0) deptId = d.Id;
                var staff = _staffRepo.Search(txtStaffSearch.Text, deptId, null);
                PopulateManagerGrid(staff);
                lblStaffCount.Text = $"Showing {staff.Count} records";
            }
            catch { }
        }

        private void btnAddStaff_Click(object s, EventArgs e)
        {
            using (var dlg = new AddEditStaffDialog())
                if (dlg.ShowDialog() == DialogResult.OK) { LoadManagerPanel(); RefreshStats(); }
        }

        private void btnEditStaff_Click(object s, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0) return;
            var staff = _staffRepo.GetById((int)dgvStaff.SelectedRows[0].Cells[0].Value);
            if (staff == null) return;
            using (var dlg = new AddEditStaffDialog(staff))
                if (dlg.ShowDialog() == DialogResult.OK) { LoadManagerPanel(); RefreshStats(); }
        }

        private void btnDeleteStaff_Click(object s, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0) return;
            int    id   = (int)dgvStaff.SelectedRows[0].Cells[0].Value;
            string name = dgvStaff.SelectedRows[0].Cells[2].Value?.ToString() ?? "";
            if (MessageBox.Show($"Delete manager '{name}'?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _staffRepo.Delete(id);
                _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Delete Manager", $"Deleted manager ID {id}: {name}");
                LoadManagerPanel(); RefreshStats();
            }
        }

        private void btnGrantAccess_Click(object s, EventArgs e)
        {
            using (var dlg = new GrantAccessDialog())
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    LoadManagerPanel();
                    RefreshPendingBadge();
                }
        }

        private void btnChangeCredentialsMgr_Click(object s, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0) return;
            var staff = _staffRepo.GetById((int)dgvStaff.SelectedRows[0].Cells[0].Value);
            if (staff == null) return;
            if (!staff.UserId.HasValue)
            {
                MessageBox.Show(
                    "This manager does not have a login account yet.\nUse 'Grant Access' to create one first.",
                    "No Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var user = _userRepo.GetById(staff.UserId.Value);
            if (user == null) return;
            using (var dlg = new ChangeCredentialsDialog(user))
                if (dlg.ShowDialog() == DialogResult.OK) LoadManagerPanel();
        }

        private void dgvStaff_CellDoubleClick(object s, DataGridViewCellEventArgs e)
        { if (e.RowIndex >= 0 && AppSession.CanWrite) btnEditStaff_Click(s, e); }

        // ── Technology Toolbox catalog (static reference data) ───────────────
        private static readonly (string Tool, string Category, string Level, string Description, string Licence)[] _toolsCatalog =
        {
            // ── Junior / Candidates / Interns ─────────────────────────────────
            ("Git + GitHub",              "Version Control",  "Junior",       "Track code changes, collaborate via pull requests, manage feature branches",                                     "Free"      ),
            ("Visual Studio Code",        "IDE",              "Junior",       "Lightweight, extensible code editor with IntelliSense, debugging, and 40k+ extensions",                          "Free"      ),
            ("Python 3",                  "Programming",      "Junior",       "Primary language for data analysis, scripting, automation, and ML entry points",                                  "Free"      ),
            ("SQL (PostgreSQL basics)",   "Database",         "Junior",       "Structured query language: SELECT, INSERT, UPDATE, DELETE, JOINs and basic aggregation",                         "Free"      ),
            ("Jupyter Notebook",          "Data Science",     "Junior",       "Interactive Python notebooks for analysis, visualisation, and exploratory data science",                          "Free"      ),
            ("HTML / CSS / JavaScript",   "Web Front-End",    "Junior",       "Core web development trio: structure, styling, and interactivity for browser applications",                       "Free"      ),
            ("Postman",                   "API Testing",      "Junior",       "Visual tool to send HTTP requests, test REST APIs, and generate documentation",                                   "Free / Paid"),
            ("Trello",                    "Project Mgmt",     "Junior",       "Kanban-style board for personal and team task and sprint tracking",                                               "Free / Paid"),
            ("Docker (basics)",           "DevOps",           "Junior",       "Build and run containers locally; understand images, volumes, and docker-compose",                                "Free"      ),
            ("Azure DevOps (basics)",     "CI/CD",            "Junior",       "Hosted repos, sprint boards, and simple YAML pipelines for build and test automation",                           "Free / Paid"),
            ("Markdown",                  "Documentation",    "Junior",       "Lightweight markup for README files, wikis, and technical documentation",                                         "Free"      ),
            ("Microsoft 365 (Office)",    "Productivity",     "Junior",       "Word, Excel, PowerPoint, Teams — workplace collaboration and document creation",                                  "Paid"      ),
            ("Canva",                     "Design",           "Junior",       "Simple drag-and-drop design tool for presentations, posters, and social posts",                                   "Free / Paid"),
            ("ChatGPT / Copilot",         "GenAI Tools",      "Junior",       "AI writing, coding, and Q&A assistants for learning and productivity boosts",                                     "Free / Paid"),
            ("Slack / Teams",             "Communication",    "Junior",       "Team messaging, video calls, channel organisation, and file sharing",                                             "Free / Paid"),

            // ── Intermediate ─────────────────────────────────────────────────
            ("React / Next.js",           "Front-End",        "Intermediate", "Component-based UI library + SSR framework for production-grade web applications",                                "Free"      ),
            ("Node.js / FastAPI",         "Back-End",         "Intermediate", "Server-side JavaScript runtime and Python async API framework for REST services",                                 "Free"      ),
            ("Docker + Kubernetes",       "DevOps",           "Intermediate", "Container orchestration: deployments, services, ingress controllers, and autoscaling",                            "Free"      ),
            ("MongoDB / Redis",           "Database",         "Intermediate", "NoSQL document store for unstructured data; Redis for caching and pub/sub messaging",                             "Free"      ),
            ("Power BI",                  "Analytics",        "Intermediate", "Self-service BI dashboards: connect to SQL, Excel, APIs; build interactive reports and KPIs",                    "Free / Paid"),
            ("REST API Design (Swagger)", "Architecture",     "Intermediate", "Design and document RESTful APIs using OpenAPI 3.0 specifications and Swagger UI",                                "Free"      ),
            ("GitHub Actions",            "CI/CD",            "Intermediate", "Event-driven workflow automation: lint, test, build, deploy on every pull request",                               "Free"      ),
            ("Jest / NUnit / PyTest",     "Testing",          "Intermediate", "Unit, integration, and E2E testing frameworks for JavaScript, .NET, and Python stacks",                           "Free"      ),
            ("Figma",                     "UI/UX Design",     "Intermediate", "Collaborative interface design, prototyping, and developer handoff in the browser",                               "Free / Paid"),
            ("Azure Blob / AWS S3",       "Cloud Storage",    "Intermediate", "Object storage for files, logs, media assets; versioning, policies, and CDN integration",                        "Paid"      ),
            ("TypeScript",               "Programming",      "Intermediate", "Typed superset of JavaScript that catches bugs at compile time, essential for large codebases",                   "Free"      ),
            ("GraphQL",                   "API",              "Intermediate", "Query language for APIs: request exactly the data you need, reduce over-fetching",                                "Free"      ),
            ("Linux / Bash scripting",    "Systems",          "Intermediate", "Shell automation, cron jobs, SSH, file management, and process control on Unix systems",                          "Free"      ),
            ("Agile / Scrum (Jira)",      "Project Mgmt",     "Intermediate", "Sprint planning, backlog grooming, velocity tracking, and retrospectives in Jira",                                "Free / Paid"),
            ("Firebase / Supabase",       "Backend-as-a-Svc", "Intermediate", "Real-time databases, authentication, and serverless functions without managing infrastructure",                   "Free / Paid"),

            // ── Senior / Professor ───────────────────────────────────────────
            ("TensorFlow / PyTorch",      "Machine Learning", "Senior",       "Deep learning frameworks: CNN, RNN, Transformer models for vision, NLP, and tabular data",                       "Free"      ),
            ("Azure OpenAI Service",      "GenAI Platform",   "Senior",       "Enterprise LLM API: GPT-4o, embeddings, function calling, RAG pipelines, fine-tuning",                           "Paid"      ),
            ("Kubernetes + Helm",         "DevOps",           "Senior",       "Production orchestration: Helm charts, operators, RBAC, autoscaling, and multi-cluster management",              "Free"      ),
            ("Apache Kafka",              "Data Streaming",   "Senior",       "High-throughput distributed event streaming: topics, consumer groups, Kafka Streams",                             "Free"      ),
            ("Terraform / Ansible",       "IaC",              "Senior",       "Infrastructure-as-code (cloud provisioning) and configuration management at enterprise scale",                   "Free / Paid"),
            ("MLflow / MLOps",            "ML Engineering",   "Senior",       "Track experiments, register models, deploy to production, monitor drift and performance",                         "Free"      ),
            ("scikit-learn / XGBoost",    "Machine Learning", "Senior",       "Classical ML: classification, regression, clustering, ensembles, and feature engineering",                        "Free"      ),
            ("Elastic Stack (ELK)",       "Observability",    "Senior",       "Centralised logging (Elasticsearch + Logstash + Kibana): search, alerting, APM",                                  "Free / Paid"),
            ("OWASP ZAP",                 "Security",         "Senior",       "Open-source web penetration testing: automated scanning, injection testing, ZAP CLI",                             "Free"      ),
            ("LangChain / LlamaIndex",    "GenAI Dev",        "Senior",       "Build RAG pipelines, AI agents, memory chains, and tool-augmented LLM applications",                             "Free"      ),
            ("Apache Spark",              "Big Data",         "Senior",       "Distributed data processing: DataFrames, Spark SQL, Streaming, and ML pipelines at petabyte scale",               "Free"      ),
            ("Prometheus + Grafana",      "Observability",    "Senior",       "Metrics collection, alerting, and beautiful real-time dashboards for services and infrastructure",                "Free"      ),
            ("System Design patterns",    "Architecture",     "Senior",       "Microservices, event-driven, CQRS, saga, circuit breaker, and distributed system design",                         "Free"      ),
            ("Azure Machine Learning",    "MLOps",            "Senior",       "End-to-end ML platform: data labelling, training clusters, model registry, and endpoint deployment",              "Paid"      ),
            ("dbt (data build tool)",     "Data Eng",         "Senior",       "Transform data in your warehouse using SQL; version control analytics engineering workflows",                      "Free / Paid"),

            // ── Executive / CEO · CTO · CIO ──────────────────────────────────
            ("Microsoft 365 Copilot",     "GenAI Productivity","Executive",   "AI embedded in Word, Excel, PowerPoint, Teams, Outlook — drafting, summarising, insights",                       "Paid"      ),
            ("GitHub Copilot Enterprise", "GenAI Dev",        "Executive",    "AI pair programmer for the whole engineering org; code completion, PR summaries, security scans",                 "Paid"      ),
            ("Azure Enterprise",          "Cloud Platform",   "Executive",    "Full Microsoft cloud: compute, AI, security, compliance, governance for global enterprises",                      "Paid"      ),
            ("Power Platform",            "Low-Code AI",      "Executive",    "Power BI + Power Automate + Power Apps — no-code/low-code automation and analytics at scale",                    "Paid"      ),
            ("Salesforce / SAP",          "ERP / CRM",        "Executive",    "Customer relationship management and enterprise resource planning for global operations",                          "Paid"      ),
            ("COBIT / ITIL 4",            "IT Governance",    "Executive",    "Frameworks for IT governance, audit readiness, service management, and regulatory compliance",                    "Paid"      ),
            ("ServiceNow",                "ITSM",             "Executive",    "Enterprise IT service management, workflow automation, HR operations, and IT asset management",                   "Paid"      ),
            ("Tableau",                   "Analytics",        "Executive",    "Enterprise visual analytics and BI: drag-and-drop dashboards, real-time data for C-suite decisions",              "Paid"      ),
            ("TOGAF / ArchiMate",         "Enterprise Arch",  "Executive",    "Govern enterprise IT architecture strategy, capability modelling, and technology roadmaps",                       "Paid"      ),
            ("Microsoft Sentinel",        "Security",         "Executive",    "Cloud-native SIEM: AI-driven threat detection, incident response, and compliance reporting",                      "Paid"      ),
            ("Snowflake",                 "Data Platform",    "Executive",    "Cloud data warehouse: near-unlimited scale, data sharing, Marketplace, and Snowpark for AI",                      "Paid"      ),
            ("Workday",                   "HR Platform",      "Executive",    "Cloud HR and finance management: workforce planning, payroll, performance, and talent acquisition",               "Paid"      ),
            ("Gartner / Forrester",       "Research & Intel", "Executive",    "Analyst reports, Magic Quadrant, technology radars, and vendor benchmarking for strategic decisions",              "Paid"      ),
            ("OKR Platforms (Lattice)",   "Strategy",         "Executive",    "Objectives and Key Results tracking, performance management, and employee engagement at scale",                   "Paid"      ),
        };

        private void LoadToolsCatalog()
        {
            FilterToolsCatalog();
        }

        private void FilterToolsCatalog()
        {
            dgvDeptTools.Rows.Clear();

            string filter = cboDeptToolLevel.SelectedItem?.ToString() ?? "All Levels";

            int count = 0;
            foreach (var (tool, cat, level, desc, lic) in _toolsCatalog)
            {
                bool show = filter.StartsWith("All") ||
                            (filter.StartsWith("Junior")        && level == "Junior")       ||
                            (filter.StartsWith("Intermediate")  && level == "Intermediate") ||
                            (filter.StartsWith("Senior")        && level == "Senior")       ||
                            (filter.StartsWith("Executive")     && level == "Executive");
                if (!show) continue;

                int row = dgvDeptTools.Rows.Add(tool, cat, level, desc, lic);
                count++;

                // Colour-code Licence column
                var licCell = dgvDeptTools.Rows[row].Cells[4];
                if (lic == "Free")
                    licCell.Style.ForeColor = Color.FromArgb(5, 150, 105);
                else if (lic == "Paid")
                    licCell.Style.ForeColor = Color.FromArgb(185, 28, 28);
                else
                    licCell.Style.ForeColor = Color.FromArgb(180, 120, 0);
                licCell.Style.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            }

            // Update tool count label
            var lbl = pnlDeptContent?.Controls.Find("lblToolCount", true);
            if (lbl != null && lbl.Length > 0)
                lbl[0].Text = $"{count} tool{(count == 1 ? "" : "s")} shown";
        }

        // ── Department panel ──────────────────────────────────────────────────
        private void LoadDeptPanel()
        {
            try
            {
                var depts = _deptRepo.GetAll();
                dgvDepts.Rows.Clear();
                foreach (var d in depts)
                    dgvDepts.Rows.Add(d.Id, d.Name, d.Description, d.StaffCount, d.InternCount, d.CreatedAt.ToString("dd MMM yyyy"));
                lblDeptCount.Text = $"Showing {depts.Count} departments";
            }
            catch (Exception ex) { ShowErr("Error loading departments: " + ex.Message); }

            // Load technology toolbox below departments grid
            try { LoadToolsCatalog(); } catch { }
        }

        private void btnAddDept_Click(object s, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter department name:", "New Department", "");
            if (string.IsNullOrWhiteSpace(name)) return;
            string desc = Microsoft.VisualBasic.Interaction.InputBox("Enter description (optional):", "Department Description", "");
            _deptRepo.Create(new Department { Name = name.Trim(), Description = desc });
            _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Create Department", name);
            LoadDeptPanel(); ReloadDeptDropdowns();
        }

        private void btnEditDept_Click(object s, EventArgs e)
        {
            if (dgvDepts.SelectedRows.Count == 0) return;
            int    id   = (int)dgvDepts.SelectedRows[0].Cells[0].Value;
            string name = Microsoft.VisualBasic.Interaction.InputBox("Department name:", "Edit Department",
                dgvDepts.SelectedRows[0].Cells[1].Value?.ToString() ?? "");
            if (string.IsNullOrWhiteSpace(name)) return;
            string desc = Microsoft.VisualBasic.Interaction.InputBox("Description:", "Edit Department",
                dgvDepts.SelectedRows[0].Cells[2].Value?.ToString() ?? "");
            _deptRepo.Update(new Department { Id = id, Name = name, Description = desc });
            LoadDeptPanel(); ReloadDeptDropdowns();
        }

        private void btnDeleteDept_Click(object s, EventArgs e)
        {
            if (dgvDepts.SelectedRows.Count == 0) return;
            int    id   = (int)dgvDepts.SelectedRows[0].Cells[0].Value;
            string name = dgvDepts.SelectedRows[0].Cells[1].Value?.ToString() ?? "";
            int    used = Convert.ToInt32(dgvDepts.SelectedRows[0].Cells[3].Value) +
                          Convert.ToInt32(dgvDepts.SelectedRows[0].Cells[4].Value);
            if (used > 0)
            {
                MessageBox.Show("Cannot delete a department that has managers or candidates assigned to it.",
                    "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Delete department '{name}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _deptRepo.Delete(id); LoadDeptPanel(); ReloadDeptDropdowns();
            }
        }

        private void ReloadDeptDropdowns()
        {
            var depts = _deptRepo.GetAll();
            var all   = new Department { Id = 0, Name = "All Departments" };

            var iList = new List<Department> { all };
            iList.AddRange(depts);
            cboInternDept.DataSource    = iList;
            cboInternDept.DisplayMember = "Name";

            var sList = new List<Department> { all };
            sList.AddRange(depts);
            cboStaffDept.DataSource    = sList;
            cboStaffDept.DisplayMember = "Name";
        }

        // ── Reports panel ─────────────────────────────────────────────────────
        private void LoadReportsPanel()
        {
            LoadCandidatePerformance();
            LoadProjectsGrid();
        }

        private void LoadCandidatePerformance()
        {
            try
            {
                dgvPerformance.Rows.Clear();
                var interns = _internRepo.GetAll();
                foreach (var i in interns)
                {
                    var projects = _projRepo.GetByInternId(i.Id);
                    int total    = projects.Count;
                    int done     = projects.FindAll(p => p.Status == "Completed").Count;
                    int avgProg  = total > 0 ? (int)projects.Average(p => p.Progress) : 0;

                    int row = dgvPerformance.Rows.Add(
                        i.Id, i.FullName, i.DepartmentName, i.Division,
                        total, done, $"{avgProg}%", i.Status);
                    StyleStatusCell(dgvPerformance.Rows[row].Cells[7], i.Status);
                }
                lblPerfCount.Text = $"Showing {interns.Count} candidates";
            }
            catch { }
        }

        private void LoadProjectsGrid()
        {
            try
            {
                dgvProjects.Rows.Clear();
                var projects = _projRepo.GetAll();
                foreach (var p in projects)
                {
                    int row = dgvProjects.Rows.Add(
                        p.Id, p.InternName, p.InternDept, p.Title,
                        p.ProcessType ?? "—", p.Duration ?? "—",
                        p.Status, p.ProgressDisplay,
                        p.DueDate?.ToString("dd MMM yyyy") ?? "—",
                        p.IsApproved ? $"✔ {p.ApprovedByName}" : "Pending",
                        p.FlagEmoji);
                    dgvProjects.Rows[row].Cells[6].Style.ForeColor = p.IsOverdue
                        ? AppTheme.Danger : AppTheme.StatusColor(MapProjectStatus(p.Status));
                    if (p.IsOverdue) dgvProjects.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 244);
                    // Color-code the flag cell
                    if (p.PriorityFlag == "Red")
                        dgvProjects.Rows[row].Cells[10].Style.BackColor = Color.FromArgb(255, 220, 220);
                    else if (p.PriorityFlag == "Yellow")
                        dgvProjects.Rows[row].Cells[10].Style.BackColor = Color.FromArgb(255, 248, 195);
                    else if (p.PriorityFlag == "Green")
                        dgvProjects.Rows[row].Cells[10].Style.BackColor = Color.FromArgb(210, 245, 220);
                }
                lblProjCount.Text = $"Showing {projects.Count} projects";
            }
            catch { }
        }

        private static string MapProjectStatus(string s) =>
            s == "Completed" ? "completed" : s == "Cancelled" ? "terminated" : "active";

        private void btnAddProject_Click(object s, EventArgs e)
        {
            using (var dlg = new AddEditProjectDialog())
                if (dlg.ShowDialog() == DialogResult.OK) { LoadProjectsGrid(); LoadCandidatePerformance(); }
        }

        private void btnEditProject_Click(object s, EventArgs e)
        {
            if (dgvProjects.SelectedRows.Count == 0) return;
            int id = (int)dgvProjects.SelectedRows[0].Cells[0].Value;
            var proj = _projRepo.GetById(id);
            if (proj == null) return;
            using (var dlg = new AddEditProjectDialog(proj))
                if (dlg.ShowDialog() == DialogResult.OK) { LoadProjectsGrid(); LoadCandidatePerformance(); }
        }

        private void btnDeleteProject_Click(object s, EventArgs e)
        {
            if (dgvProjects.SelectedRows.Count == 0) return;
            int    id    = (int)dgvProjects.SelectedRows[0].Cells[0].Value;
            string title = dgvProjects.SelectedRows[0].Cells[3].Value?.ToString() ?? "";
            if (MessageBox.Show($"Delete project '{title}'?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _projRepo.Delete(id);
                _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Delete Project", $"Deleted project ID {id}: {title}");
                LoadProjectsGrid(); LoadCandidatePerformance();
            }
        }

        private void btnApproveProject_Click(object s, EventArgs e)
        {
            if (dgvProjects.SelectedRows.Count == 0) return;
            int id = (int)dgvProjects.SelectedRows[0].Cells[0].Value;
            var proj = _projRepo.GetById(id);
            if (proj == null) return;
            if (proj.IsApproved) { MessageBox.Show("This project is already approved."); return; }
            using (var dlg = new AddEditProjectDialog(proj))
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    LoadProjectsGrid();
                    LoadCandidatePerformance();
                    RefreshStats();   // update Completed dashboard card immediately
                }
        }

        private void dgvProjects_CellDoubleClick(object s, DataGridViewCellEventArgs e)
        { if (e.RowIndex >= 0) btnEditProject_Click(s, e); }

        // ── Messaging panel ───────────────────────────────────────────────────

        /// <summary>
        /// Entry point — called whenever the Messages nav is clicked or data should refresh.
        /// Loads the conversation list; if a conversation was selected, reloads its thread.
        /// </summary>
        private void LoadMessagesPanel()
        {
            LoadConversations();
            if (_selectedOtherUserId > 0)
                LoadThread();
            if (!AppSession.IsCandidate)
                CheckUnreadMessages();
        }

        /// <summary>Populates the left-panel conversation card list.</summary>
        private void LoadConversations()
        {
            try
            {
                flpConversations.SuspendLayout();
                flpConversations.Controls.Clear();

                var conversations = _msgRepo.GetConversations(AppSession.CurrentUser.Id);
                int cardWidth = Math.Max(200, flpConversations.ClientSize.Width - 4);

                foreach (var conv in conversations)
                {
                    var card = BuildConversationCard(conv, cardWidth);
                    flpConversations.Controls.Add(card);
                }

                if (conversations.Count == 0)
                {
                    var lblEmpty = new Label
                    {
                        Text      = "No conversations yet.\nClick ✏ Compose to start.",
                        Font      = AppTheme.FontBodySmall,
                        ForeColor = AppTheme.TextSecondary,
                        AutoSize  = false,
                        Width     = cardWidth,
                        Height    = 80,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    flpConversations.Controls.Add(lblEmpty);
                }

                // Update unread badge in toolbar
                int totalUnread = 0;
                foreach (var conv in conversations) totalUnread += conv.UnreadCount;
                lblMsgCount.Text = totalUnread > 0 ? $"  {totalUnread} unread" : "";
            }
            catch (Exception ex) { ShowErr("Error loading conversations: " + ex.Message); }
            finally { flpConversations.ResumeLayout(); }
        }

        /// <summary>Builds a clickable conversation card panel with owner-drawn content.</summary>
        private Panel BuildConversationCard(InternManagementSystem.Models.Conversation conv, int width)
        {
            var card = new Panel
            {
                Width     = width,
                Height    = 86,
                Cursor    = Cursors.Hand,
                BackColor = Color.White,
                Tag       = conv
            };

            card.Paint += (s, e) =>
            {
                var g  = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var p  = (Panel)s;
                bool selected = (_selectedOtherUserId == conv.OtherUserId);

                // Background highlight for selected card
                if (selected)
                    g.FillRectangle(new SolidBrush(Color.FromArgb(239, 246, 255)), 0, 0, p.Width, p.Height);

                // Bottom separator
                g.DrawLine(new Pen(Color.FromArgb(229, 231, 235)), 0, p.Height - 1, p.Width, p.Height - 1);

                // Left accent bar for selected
                if (selected)
                    g.FillRectangle(new SolidBrush(AppTheme.Primary), 0, 0, 4, p.Height);

                // Avatar circle
                int cx = 30, cy = p.Height / 2, r = 20;
                using (var brush = new SolidBrush(conv.AvatarColor))
                    g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);

                using (var f = new Font(AppTheme.FontBody.FontFamily, 9.5f, FontStyle.Bold))
                {
                    var sz = g.MeasureString(conv.Initials, f);
                    g.DrawString(conv.Initials, f, Brushes.White, cx - sz.Width / 2, cy - sz.Height / 2);
                }

                int tx = 60;

                // Name (bold when unread)
                var nameStyle = conv.UnreadCount > 0 ? FontStyle.Bold : FontStyle.Regular;
                using (var f = new Font(AppTheme.FontBody.FontFamily, 9f, nameStyle))
                using (var b = new SolidBrush(AppTheme.TextPrimary))
                    g.DrawString(TruncStr(conv.OtherName, 26), f, b, tx, 8);

                // Email
                using (var b = new SolidBrush(AppTheme.TextSecondary))
                    g.DrawString(TruncStr(conv.OtherEmail, 32), AppTheme.FontBodySmall, b, tx, 28);

                // Preview
                string preview = TruncStr(conv.LastBody ?? "", 42);
                using (var b = new SolidBrush(Color.FromArgb(107, 114, 128)))
                    g.DrawString(preview, AppTheme.FontBodySmall, b, tx, 48);

                // Time (top right)
                var timeSz = g.MeasureString(conv.TimeAgo, AppTheme.FontBodySmall);
                using (var b = new SolidBrush(AppTheme.TextSecondary))
                    g.DrawString(conv.TimeAgo, AppTheme.FontBodySmall, b, p.Width - timeSz.Width - 8, 8);

                // Unread badge (bottom right)
                if (conv.UnreadCount > 0)
                {
                    string badge = conv.UnreadCount > 9 ? "9+" : conv.UnreadCount.ToString();
                    using (var f = new Font(AppTheme.FontBody.FontFamily, 7f, FontStyle.Bold))
                    {
                        var bsz = g.MeasureString(badge, f);
                        int bw = Math.Max(18, (int)bsz.Width + 8), bh = 18;
                        int bx = p.Width - bw - 8, by = p.Height - bh - 10;
                        g.FillEllipse(new SolidBrush(Color.FromArgb(239, 68, 68)), bx, by, bw, bh);
                        g.DrawString(badge, f, Brushes.White,
                            bx + (bw - bsz.Width) / 2, by + (bh - bsz.Height) / 2);
                    }
                }
            };

            card.MouseEnter += (s, e) =>
            {
                if (_selectedOtherUserId != conv.OtherUserId) card.BackColor = Color.FromArgb(249, 250, 251);
            };
            card.MouseLeave += (s, e) =>
            {
                if (_selectedOtherUserId != conv.OtherUserId) card.BackColor = Color.White;
            };
            card.Click += (s, e) => SelectConversation(conv);

            return card;
        }

        private static string TruncStr(string s, int maxLen)
            => s != null && s.Length > maxLen ? s.Substring(0, maxLen - 1) + "…" : (s ?? "");

        /// <summary>
        /// Selects a conversation: marks it as read, shows the thread panel,
        /// updates the header, and loads messages.
        /// </summary>
        private void SelectConversation(InternManagementSystem.Models.Conversation conv)
        {
            _selectedOtherUserId = conv.OtherUserId;
            _selectedOtherName   = conv.OtherName;

            // Auto-mark as read
            try { _msgRepo.MarkConversationRead(AppSession.CurrentUser.Id, conv.OtherUserId); } catch { }

            // Update thread header
            pnlThreadHeader.Tag = conv;
            pnlThreadHeader.Invalidate();

            // Switch panel visibility
            pnlNoConvSelected.Visible = false;
            pnlThreadView.Visible     = true;

            // Load messages and refresh card unread counts
            LoadThread();
            LoadConversations();
        }

        /// <summary>Renders the full conversation thread into rtbThread.</summary>
        private void LoadThread()
        {
            if (_selectedOtherUserId <= 0) return;
            try
            {
                rtbThread.SuspendLayout();
                rtbThread.Clear();

                var messages = _msgRepo.GetThread(AppSession.CurrentUser.Id, _selectedOtherUserId);
                int myId     = AppSession.CurrentUser.Id;

                if (messages.Count == 0)
                {
                    rtbThread.SelectionAlignment = HorizontalAlignment.Center;
                    rtbThread.SelectionColor     = AppTheme.TextSecondary;
                    rtbThread.SelectionFont      = AppTheme.FontBodySmall;
                    rtbThread.AppendText("\n\nNo messages yet.\nType a message below to start the conversation.\n");
                    return;
                }

                // Date-group separator tracking
                DateTime? lastDate = null;

                foreach (var msg in messages)
                {
                    bool isMe = (msg.SenderUserId == myId);

                    // ── Day separator ─────────────────────────────────────────
                    string msgDate = msg.CreatedAt.Date == DateTime.Today
                        ? "Today"
                        : msg.CreatedAt.Date == DateTime.Today.AddDays(-1)
                            ? "Yesterday"
                            : msg.CreatedAt.ToString("dddd, dd MMM yyyy");

                    if (lastDate == null || lastDate.Value.Date != msg.CreatedAt.Date)
                    {
                        rtbThread.SelectionAlignment = HorizontalAlignment.Center;
                        rtbThread.SelectionColor     = Color.FromArgb(156, 163, 175);
                        rtbThread.SelectionFont      = new Font(AppTheme.FontBody.FontFamily, 7.5f, FontStyle.Regular);
                        rtbThread.AppendText($"\n── {msgDate} ──\n\n");
                        lastDate = msg.CreatedAt.Date;
                    }

                    // ── Sender + time header ──────────────────────────────────
                    rtbThread.SelectionAlignment = isMe ? HorizontalAlignment.Right : HorizontalAlignment.Left;
                    rtbThread.SelectionFont      = new Font(AppTheme.FontBody.FontFamily, 8.5f, FontStyle.Bold);
                    rtbThread.SelectionColor     = isMe ? AppTheme.Primary : Color.FromArgb(6, 162, 180);

                    string senderHeader = isMe ? "You" : msg.SenderName;
                    if (!isMe && !string.IsNullOrEmpty(msg.SenderEmail))
                        senderHeader += $"  ·  {msg.SenderEmail}";
                    if (!string.IsNullOrEmpty(msg.RecipientType))
                        senderHeader = "📢 " + senderHeader + " (Notification)";

                    rtbThread.AppendText($"{senderHeader}   {msg.TimeAgo}\n");

                    // ── Message body ──────────────────────────────────────────
                    rtbThread.SelectionAlignment = isMe ? HorizontalAlignment.Right : HorizontalAlignment.Left;
                    rtbThread.SelectionFont      = AppTheme.FontBody;
                    rtbThread.SelectionColor     = AppTheme.TextPrimary;
                    rtbThread.AppendText(msg.Body + "\n\n");
                }

                // Scroll to bottom
                rtbThread.SelectionStart = rtbThread.TextLength;
                rtbThread.ScrollToCaret();
            }
            catch (Exception ex) { ShowErr("Error loading thread: " + ex.Message); }
            finally { rtbThread.ResumeLayout(); }
        }

        /// <summary>Sends a direct reply in the currently-open conversation.</summary>
        private void btnMsgSendReply_Click(object s, EventArgs e)
        {
            if (_selectedOtherUserId <= 0)
            {
                MessageBox.Show("Please select a conversation first.", "Send",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string body = txtMsgReplyInput.Text.Trim();
            if (string.IsNullOrEmpty(body))
            {
                MessageBox.Show("Please type a message before sending.", "Send",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _msgRepo.SendDirect(AppSession.CurrentUser.Id, "Direct Message", body, _selectedOtherUserId);
                txtMsgReplyInput.Clear();
                _userRepo.LogActivity(AppSession.CurrentUser.Id, "Send Message",
                    $"Direct message to user {_selectedOtherUserId} ({_selectedOtherName})");
                LoadThread();
                LoadConversations(); // Refresh preview + unread counts
            }
            catch (Exception ex) { ShowErr("Failed to send: " + ex.Message); }
        }

        /// <summary>Opens the compose-new-message dialog.</summary>
        private void btnMsgCompose_Click(object s, EventArgs e)
        {
            using (var dlg = new ComposeMessageDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                    LoadConversations();
            }
        }

        // ── Kanban panel (My Projects — candidate only) ───────────────────────
        private void LoadKanbanPanel()
        {
            if (!AppSession.LinkedInternId.HasValue) return;
            try
            {
                var tasks = _taskRepo.GetByInternId(AppSession.LinkedInternId.Value);

                flpDoing.Controls.Clear();
                flpDone.Controls.Clear();

                foreach (var t in tasks)
                {
                    var card = BuildTaskCard(t);
                    if (t.IsDone) flpDone.Controls.Add(card);
                    else          flpDoing.Controls.Add(card);
                }

                lblDoingCount.Text = $"Doing ({tasks.Count(t => !t.IsDone)})";
                lblDoneCount.Text  = $"Done ({tasks.Count(t => t.IsDone)})";

                // Also refresh the right-side project flags panel
                LoadProjectFlagsPanel();
            }
            catch (Exception ex) { ShowErr("Error loading Kanban: " + ex.Message); }
        }

        private void LoadProjectFlagsPanel()
        {
            if (!AppSession.LinkedInternId.HasValue || flpProjectFlags == null) return;
            flpProjectFlags.Controls.Clear();
            try
            {
                var projects = _projRepo.GetByInternId(AppSession.LinkedInternId.Value);
                foreach (var proj in projects)
                {
                    var card = BuildFlagCard(proj);
                    flpProjectFlags.Controls.Add(card);
                }

                if (projects.Count == 0)
                {
                    flpProjectFlags.Controls.Add(new Label
                    {
                        Text      = "No projects assigned yet.",
                        Font      = AppTheme.FontBodySmall,
                        ForeColor = AppTheme.TextMuted,
                        AutoSize  = true,
                        Margin    = new Padding(8, 12, 0, 0)
                    });
                }
            }
            catch (Exception ex) { ShowErr("Error loading project flags: " + ex.Message); }
        }

        private Panel BuildFlagCard(Project proj)
        {
            Color flagColor = proj.PriorityFlag == "Red"    ? Color.FromArgb(220, 53, 69)
                            : proj.PriorityFlag == "Yellow" ? Color.FromArgb(255, 193, 7)
                            : proj.PriorityFlag == "Green"  ? Color.FromArgb(40, 167, 69)
                            : Color.FromArgb(180, 180, 180);

            string flagMsg  = proj.PriorityFlag == "Red"    ? "Urgent — prioritise now (+2 days)"
                            : proj.PriorityFlag == "Yellow" ? "Due at next meeting — prepare!"
                            : proj.PriorityFlag == "Green"  ? "Completed — well done!"
                            : "No flag set";

            var card = new Panel
            {
                Width     = flpProjectFlags.Width - 20,
                Height    = 80,
                BackColor = Color.White,
                Margin    = new Padding(4, 4, 4, 0)
            };
            card.Paint += (s, e) =>
            {
                // Left color bar
                e.Graphics.FillRectangle(new SolidBrush(flagColor), 0, 0, 6, card.Height);
                using (var pen = new Pen(Color.FromArgb(220, 220, 220)))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var lblTitle = new Label
            {
                Text         = proj.Title,
                Font         = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor    = AppTheme.TextPrimary,
                Location     = new Point(14, 8),
                Size         = new Size(card.Width - 20, 22),
                AutoEllipsis = true
            };

            var lblEmoji = new Label
            {
                Text      = proj.FlagEmoji,
                Font      = new Font("Segoe UI", 16f),
                Location  = new Point(14, 30),
                AutoSize  = true
            };

            var lblMsg = new Label
            {
                Text         = flagMsg,
                Font         = AppTheme.FontBodySmall,
                ForeColor    = flagColor,
                Location     = new Point(40, 36),
                Size         = new Size(card.Width - 48, 36),
                AutoEllipsis = true
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblEmoji, lblMsg });
            return card;
        }

        private Panel BuildTaskCard(ProjectTask task)
        {
            var card = new Panel
            {
                Width     = 220,
                Height    = 100,
                BackColor = task.IsDone ? AppTheme.SuccessLight : Color.White,
                Margin    = new Padding(6),
                Cursor    = Cursors.Hand
            };
            card.Paint += (s, e) =>
            {
                var r = card.ClientRectangle;
                r.Width--; r.Height--;
                using (var pen = new Pen(task.IsDone ? AppTheme.Success : AppTheme.BorderColor, 1))
                    e.Graphics.DrawRectangle(pen, r);
            };

            var lblTitle = new Label
            {
                Text      = task.Title,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                Location  = new Point(10, 8),
                Size      = new Size(200, 36),
                AutoEllipsis = true
            };

            var lblProj = new Label
            {
                Text      = task.ProjectTitle ?? "",
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = AppTheme.TextMuted,
                Location  = new Point(10, 44),
                Size      = new Size(200, 18),
                AutoEllipsis = true
            };

            var btnToggle = new Button
            {
                Text      = task.IsDone ? "↩ Move to Doing" : "✔ Mark Done",
                Location  = new Point(8, 68),
                Size      = new Size(110, 24),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 7.5f),
                BackColor = task.IsDone ? AppTheme.Warning : AppTheme.Success,
                ForeColor = Color.White,
                Cursor    = Cursors.Hand
            };
            btnToggle.FlatAppearance.BorderSize = 0;
            var capturedTask = task;
            btnToggle.Click += (s, e) =>
            {
                try
                {
                    _taskRepo.UpdateStatus(capturedTask.Id, capturedTask.IsDone ? "Doing" : "Done");
                    LoadKanbanPanel();
                }
                catch (Exception ex) { ShowErr("Failed: " + ex.Message); }
            };

            var btnDel = new Button
            {
                Text      = "🗑",
                Location  = new Point(188, 4),
                Size      = new Size(28, 24),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f),
                BackColor = Color.Transparent,
                ForeColor = AppTheme.Danger,
                Cursor    = Cursors.Hand
            };
            btnDel.FlatAppearance.BorderSize = 0;
            btnDel.Click += (s, e) =>
            {
                if (MessageBox.Show("Delete this task?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try { _taskRepo.Delete(capturedTask.Id); LoadKanbanPanel(); }
                    catch (Exception ex) { ShowErr("Failed: " + ex.Message); }
                }
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblProj, btnToggle, btnDel });
            return card;
        }

        private void btnAddTask_Click(object s, EventArgs e)
        {
            if (!AppSession.LinkedInternId.HasValue) return;

            // Get candidate's projects to pick from
            var myProjects = _projRepo.GetByInternId(AppSession.LinkedInternId.Value);
            if (myProjects.Count == 0)
            {
                MessageBox.Show("No projects assigned to you yet. Ask your manager to assign a project first.",
                    "No Projects", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string title = Microsoft.VisualBasic.Interaction.InputBox("Enter task title:", "New Task", "");
            if (string.IsNullOrWhiteSpace(title)) return;

            // If multiple projects, ask which one
            int projectId = myProjects[0].Id;
            if (myProjects.Count > 1)
            {
                using (var pick = new Form
                {
                    Text = "Select Project", Size = new Size(360, 180),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false, BackColor = Color.White
                })
                {
                    var cbo = new ComboBox
                    {
                        Location = new Point(20, 20), Size = new Size(300, 32),
                        DropDownStyle = ComboBoxStyle.DropDownList
                    };
                    foreach (var p in myProjects) cbo.Items.Add(p);
                    cbo.DisplayMember = "Title";
                    cbo.SelectedIndex = 0;
                    var ok = new Button { Text = "OK", Location = new Point(20, 70), Size = new Size(80, 32), DialogResult = DialogResult.OK };
                    pick.Controls.AddRange(new Control[] { cbo, ok });
                    pick.AcceptButton = ok;
                    if (pick.ShowDialog() == DialogResult.OK && cbo.SelectedItem is Project sp)
                        projectId = sp.Id;
                }
            }

            try
            {
                _taskRepo.Create(new ProjectTask
                {
                    ProjectId         = projectId,
                    Title             = title,
                    Status            = "Doing",
                    CreatedByUserId   = AppSession.CurrentUser?.Id
                });
                LoadKanbanPanel();
            }
            catch (Exception ex) { ShowErr("Failed to add task: " + ex.Message); }
        }

        // ── Broadcast messaging ───────────────────────────────────────────────
        private void btnMsgBroadcast_Click(object s, EventArgs e)
        {
            if (!AppSession.IsAdmin)
            {
                MessageBox.Show("Only Administrators can send broadcast messages.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var dlg = new BroadcastMessageDialog())
                if (dlg.ShowDialog() == DialogResult.OK) LoadMessagesPanel();
        }

        // ── Approval Queue ────────────────────────────────────────────────────
        private void btnNavApprovals_Click(object s, EventArgs e)
        {
            ShowPanel(pnlApprovalsContent);
            SetActiveNav((Button)s);
            SetPageTitle("Approvals");
            LoadApprovalsPanel();
        }

        private void LoadApprovalsPanel()
        {
            try
            {
                dgvApprovals.Rows.Clear();
                var pending = _userRepo.GetPendingApprovals();
                foreach (var u in pending)
                {
                    int row = dgvApprovals.Rows.Add(
                        u.Id, u.Username, u.Email,
                        u.Role, u.AccessLevelDisplay,
                        u.EmailVerified ? "✔ Yes" : "✖ No",
                        u.CreatedAt.ToString("dd MMM yyyy HH:mm"),
                        u.ApprovalStatus);
                    // Colour the status cell
                    var statusCell = dgvApprovals.Rows[row].Cells[7];
                    statusCell.Style.ForeColor  = u.ApprovalStatus == "Pending" ? AppTheme.Warning
                                                : u.ApprovalStatus == "Approved" ? AppTheme.Success
                                                : AppTheme.Danger;
                    statusCell.Style.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
                }
                lblApprovalCount.Text = $"{pending.Count} pending approval{(pending.Count == 1 ? "" : "s")}";
                // Update pending badge on nav button text
                btnNavApprovals.Text = pending.Count > 0
                    ? $"  Approvals ({pending.Count})"
                    : "  Approvals";
            }
            catch (Exception ex) { ShowErr("Error loading approvals: " + ex.Message); }
        }

        private void btnApproveUser_Click(object s, EventArgs e)
        {
            if (dgvApprovals.SelectedRows.Count == 0) return;
            int    uid  = (int)dgvApprovals.SelectedRows[0].Cells[0].Value;
            string name = dgvApprovals.SelectedRows[0].Cells[1].Value?.ToString() ?? "";
            if (MessageBox.Show($"Approve account for '{name}'? This will activate their login.",
                    "Confirm Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _userRepo.ApproveUser(uid, AppSession.CurrentUser.Id);
                _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Approve Account",
                    $"Approved login for '{name}' (UserID={uid})");
                LoadApprovalsPanel();
            }
        }

        private void btnRejectUser_Click(object s, EventArgs e)
        {
            if (dgvApprovals.SelectedRows.Count == 0) return;
            int    uid  = (int)dgvApprovals.SelectedRows[0].Cells[0].Value;
            string name = dgvApprovals.SelectedRows[0].Cells[1].Value?.ToString() ?? "";
            string reason = Microsoft.VisualBasic.Interaction.InputBox(
                $"Reason for rejecting '{name}'s registration:", "Reject Reason", "");
            if (string.IsNullOrWhiteSpace(reason)) return;
            _userRepo.RejectUser(uid, reason);
            _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Reject Account",
                $"Rejected login for '{name}': {reason}");
            LoadApprovalsPanel();
        }

        private void btnReqCorrection_Click(object s, EventArgs e)
        {
            if (dgvApprovals.SelectedRows.Count == 0) return;
            int    uid  = (int)dgvApprovals.SelectedRows[0].Cells[0].Value;
            string name = dgvApprovals.SelectedRows[0].Cells[1].Value?.ToString() ?? "";
            string reason = Microsoft.VisualBasic.Interaction.InputBox(
                $"What corrections are required for '{name}'?", "Request Correction", "");
            if (string.IsNullOrWhiteSpace(reason)) return;
            _userRepo.RequestCorrection(uid, reason);
            _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Request Correction",
                $"Requested correction from '{name}': {reason}");
            MessageBox.Show($"Correction request recorded for '{name}'.", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadApprovalsPanel();
        }

        // ── Audit Trail ───────────────────────────────────────────────────────
        private void btnNavAudit_Click(object s, EventArgs e)
        {
            ShowPanel(pnlAuditContent);
            SetActiveNav((Button)s);
            SetPageTitle("Audit Trail");
            LoadAuditTrail();
        }

        private void LoadAuditTrail(string search = null, System.DateTime? from = null, System.DateTime? to = null)
        {
            try
            {
                dgvAuditLog.Rows.Clear();
                var logs = _userRepo.GetAuditLog(500, search, from, to);
                foreach (var (username, action, details, ts) in logs)
                    dgvAuditLog.Rows.Add(username, action, details, ts.ToString("dd MMM yyyy HH:mm:ss"));
                lblAuditCount.Text = $"{logs.Count} entries";
            }
            catch (Exception ex) { ShowErr("Error loading audit trail: " + ex.Message); }
        }

        private void btnAuditFilter_Click(object s, EventArgs e)
        {
            LoadAuditTrail(
                string.IsNullOrWhiteSpace(txtAuditSearch.Text) ? null : txtAuditSearch.Text,
                dtpAuditFrom.Value.Date,
                dtpAuditTo.Value.Date);
        }

        // ── Meeting Readiness board ───────────────────────────────────────────
        private void LoadMeetingReadiness()
        {
            try
            {
                flpMeetRed.Controls.Clear();
                flpMeetYellow.Controls.Clear();
                flpMeetGreen.Controls.Clear();

                var all = _projRepo.GetAll();
                foreach (var p in all)
                {
                    if (string.IsNullOrEmpty(p.PriorityFlag)) continue;
                    var chip = new Label
                    {
                        Text         = $"  {p.InternName}  •  {p.Title}",
                        Font         = AppTheme.FontBodySmall,
                        ForeColor    = AppTheme.TextPrimary,
                        AutoSize     = false,
                        Size         = new System.Drawing.Size(290, 24),
                        BackColor    = System.Drawing.Color.FromArgb(p.PriorityFlag == "Red" ? 255 : p.PriorityFlag == "Yellow" ? 255 : 210,
                                                                      p.PriorityFlag == "Red" ? 220 : p.PriorityFlag == "Yellow" ? 248 : 245,
                                                                      p.PriorityFlag == "Red" ? 220 : p.PriorityFlag == "Yellow" ? 195 : 220),
                        Padding      = new System.Windows.Forms.Padding(4, 0, 0, 0),
                        AutoEllipsis = true
                    };
                    if (p.PriorityFlag == "Red")        flpMeetRed.Controls.Add(chip);
                    else if (p.PriorityFlag == "Yellow") flpMeetYellow.Controls.Add(chip);
                    else if (p.PriorityFlag == "Green")  flpMeetGreen.Controls.Add(chip);
                }

                // Empty placeholders
                if (flpMeetRed.Controls.Count    == 0) flpMeetRed.Controls.Add(EmptyChip("No urgent projects"));
                if (flpMeetYellow.Controls.Count == 0) flpMeetYellow.Controls.Add(EmptyChip("No projects due next meeting"));
                if (flpMeetGreen.Controls.Count  == 0) flpMeetGreen.Controls.Add(EmptyChip("No completed projects yet"));
            }
            catch { }
        }

        private static Label EmptyChip(string msg) => new Label
        {
            Text = msg, Font = AppTheme.FontBodySmall, ForeColor = AppTheme.TextMuted,
            AutoSize = true, Margin = new System.Windows.Forms.Padding(4)
        };

        // ── Risk Alerts ───────────────────────────────────────────────────────
        private void LoadRiskAlerts()
        {
            try
            {
                flpRiskItems.Controls.Clear();
                var risks = _userRepo.GetRedFlagRisks(14);

                if (risks.Count == 0)
                {
                    flpRiskItems.Controls.Add(new Label
                    {
                        Text = "✔  No risk alerts at this time. All teams are performing well.",
                        Font = AppTheme.FontBodySmall, ForeColor = AppTheme.Success, AutoSize = true,
                        Margin = new System.Windows.Forms.Padding(4)
                    });
                    return;
                }

                foreach (var (intern, proj, redCount, lastFlagged) in risks)
                {
                    string when = lastFlagged.HasValue ? $"(last: {lastFlagged.Value:dd MMM})" : "";
                    var chip = new Label
                    {
                        Text         = $"  ⚠  {intern}  •  {proj}  —  {redCount} Red flag{(redCount > 1 ? "s" : "")} in 14 days {when}  →  Schedule follow-up",
                        Font         = AppTheme.FontBodySmall,
                        ForeColor    = AppTheme.Danger,
                        AutoSize     = false,
                        Size         = new System.Drawing.Size(900, 22),
                        BackColor    = System.Drawing.Color.FromArgb(255, 240, 240),
                        AutoEllipsis = true,
                        Padding      = new System.Windows.Forms.Padding(4, 0, 0, 0)
                    };
                    flpRiskItems.Controls.Add(chip);
                }
            }
            catch { }
        }

        // ── Shared helpers ────────────────────────────────────────────────────
        private void StyleStatusCell(DataGridViewCell cell, string status)
        {
            cell.Style.ForeColor  = AppTheme.StatusColor(status);
            cell.Style.BackColor  = AppTheme.StatusBg(status);
            cell.Style.Font       = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            cell.Style.Alignment  = DataGridViewContentAlignment.MiddleCenter;
        }

        private void RefreshPendingBadge()
        {
            try { btnNavApprovals.Text = $"  Approvals ({_userRepo.GetPendingCount()})"; } catch { }
        }

        private static void ShowErr(string msg) =>
            MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        // ── Form load ─────────────────────────────────────────────────────────
        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            lblUserName.Text = AppSession.CurrentUser?.Username ?? "Guest";
            lblUserRole.Text = AppSession.IsCandidate ? "Candidate"
                             : AppSession.CurrentUser?.Role ?? "";

            if (!AppSession.IsCandidate)
            {
                ReloadDeptDropdowns();
            }

            // ── Launch floating CMS-AI chatbot (singleton — one per app session) ──
            try
            {
                if (_chatbotInstance == null || _chatbotInstance.IsDisposed)
                {
                    _chatbotInstance = new FloatingChatbotForm();
                    _chatbotInstance.Show();
                }
                else
                {
                    _chatbotInstance.BringToFront();
                }
            }
            catch { /* Chatbot is non-critical; don't crash the dashboard */ }

            // ── Real-time polling: refresh dashboard data every 30 seconds ────
            _liveTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            _liveTimer.Tick += LiveTimer_Tick;
            _liveTimer.Start();

            // ── Update last_seen and log session start ─────────────────────────
            try
            {
                _userRepo.UpdateLastLogin(AppSession.CurrentUser.Id);
                _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Session Start",
                    $"User '{AppSession.CurrentUser?.Username}' logged in from {Environment.MachineName}");
            }
            catch { }
        }

        // ── Real-time live timer ───────────────────────────────────────────────
        private void LiveTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                // Keep last_seen fresh for this user
                _userRepo.UpdateLastLogin(AppSession.CurrentUser.Id);

                // Refresh approval badge for admin and managers
                if (!AppSession.IsCandidate)
                {
                    try { btnNavApprovals.Text = $"  Approvals ({_userRepo.GetPendingCount()})"; } catch { }
                }

                // If the dashboard panel is active, silently refresh stats
                if (_currentPanel == pnlDashboardContent)
                {
                    try { RefreshStats(); } catch { }
                    try { CheckUnreadMessages(); } catch { }
                }
            }
            catch { }
        }

        // ── AI Innovation Hub: Live Demo per card ────────────────────────────
        private void RunCardDemo(string cardTitle, string demoPrompt)
        {
            btnGetInsights.Enabled = false;
            lblInsightsStatus.Text = $"⏳  Running demo: {cardTitle}…";
            rtbAiInsights.Text     = $"Generating live demonstration for:\r\n\"{cardTitle}\"\r\n\r\nConnecting to Azure OpenAI gpt-4o-mini…";

            string sysPrompt = AppSession.IsAdmin
                ? "You are CMS-AI, an expert AI innovation assistant for Gijima ICT. " +
                  "You provide accurate, detailed, professional demonstrations of AI capabilities " +
                  "for enterprise HR and talent management. Your output is used by senior decision makers. " +
                  "Always be specific, use realistic data examples, and structure responses with clear headings."
                : "You are CMS-AI, an AI assistant for HR managers at Gijima ICT. " +
                  "Provide practical, team-focused AI demonstrations that help managers improve candidate outcomes. " +
                  "Use realistic scenarios, clear structure, and actionable insights.";

            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                string result = Services.AzureOpenAIService.Ask(demoPrompt, sysPrompt);
                Invoke(new Action(() =>
                {
                    lblInsightsStatus.Text = $"✅  Demo complete: {cardTitle}  ·  {DateTime.Now:HH:mm:ss}  ·  gpt-4o-mini";
                    rtbAiInsights.Text     = $"── {cardTitle} ──\r\n\r\n{result}";
                    rtbAiInsights.SelectionStart = 0;
                    rtbAiInsights.ScrollToCaret();
                    btnGetInsights.Enabled = true;
                }));
            });
        }

        // ── AI Innovation Hub: Full AI Report button ──────────────────────────
        private void BtnGetInsights_Click(object sender, EventArgs e)
        {
            btnGetInsights.Enabled = false;
            lblInsightsStatus.Text = "⏳  Connecting to Azure OpenAI — generating full AI report…";
            rtbAiInsights.Text     = "Generating comprehensive AI Insights Report from Azure OpenAI gpt-4o-mini…\r\nPlease wait.";

            string roleCtx = AppSession.IsAdmin
                ? "The audience is a senior admin overseeing intern and talent management at an enterprise ICT company (Gijima). Include strategic workforce AI insights, operational efficiencies, and executive-level recommendations."
                : "The audience is a team manager responsible for intern performance, project assignments, and team communication at Gijima ICT. Focus on practical, team-level AI tools and coaching applications.";

            string sysPrompt =
                "You are an elite AI and GenAI industry analyst with deep expertise in HR technology, " +
                "LLMs, enterprise AI adoption, and South African tech markets. " +
                "You produce accurate, structured, and insightful reports for business leaders. " +
                "Always cite realistic examples (real companies, tools, and trends). " +
                "Format your response with clear numbered sections and sub-bullets for readability.";

            string userMsg =
                $"Generate today's comprehensive AI Innovation Report for an HR & Talent Management team. {roleCtx}\r\n\r\n" +
                "Structure the report as follows:\r\n" +
                "1. TOP 3 GenAI Breakthroughs This Week — include company names, what changed, and impact on HR\r\n" +
                "2. AI Tools You Can Use Today — 4 free or enterprise tools with use cases for intern management\r\n" +
                "3. LLM Landscape Update — brief status on GPT-4o, Gemini 2.0, Claude 3.5, Llama 3 in enterprise\r\n" +
                "4. South African AI & Tech Spotlight — 2 local innovations or adoption stories\r\n" +
                "5. Predictive HR & People Analytics — latest trends in performance prediction and talent retention AI\r\n" +
                "6. Key Takeaways for Decision Makers — 5 concise bullet points\r\n\r\n" +
                "Keep total response under 900 words. Be specific, accurate, and immediately actionable.";

            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                string result = Services.AzureOpenAIService.Ask(userMsg, sysPrompt);
                Invoke(new Action(() =>
                {
                    lblInsightsStatus.Text = $"✅  Full AI Report generated  ·  {DateTime.Now:HH:mm:ss}  ·  Azure OpenAI gpt-4o-mini";
                    rtbAiInsights.Text     = $"── Today's AI Innovation Report  [{DateTime.Now:dd MMM yyyy HH:mm}] ──\r\n\r\n{result}";
                    rtbAiInsights.SelectionStart = 0;
                    rtbAiInsights.ScrollToCaret();
                    btnGetInsights.Enabled = true;
                }));
            });
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _liveTimer?.Stop();
            _liveTimer?.Dispose();
            try { _userRepo.LogActivity(AppSession.CurrentUser?.Id, "Session End",
                $"User '{AppSession.CurrentUser?.Username}' signed out"); } catch { }
            base.OnFormClosed(e);
        }
    }
}
