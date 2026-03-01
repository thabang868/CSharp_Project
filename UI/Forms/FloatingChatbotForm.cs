using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;
using InternManagementSystem.Services;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Forms
{
    /// <summary>
    /// Movable floating AI assistant (CMS-AI) powered by Azure OpenAI.
    /// Collapsed state: a 62×62 coloured circle icon.
    /// Expanded state: a 390×560 chat panel.
    /// Role-aware: system prompt adapts to Admin / Manager / Candidate.
    /// </summary>
    public class FloatingChatbotForm : Form
    {
        // ── States ────────────────────────────────────────────────────────────
        private bool _expanded = false;

        // ── Sizes ─────────────────────────────────────────────────────────────
        private static readonly Size CollapsedSize = new Size(74, 74);
        private static readonly Size ExpandedSize  = new Size(400, 580);

        // ── Drag support ──────────────────────────────────────────────────────
        private Point _dragStart;
        private Point _mouseDownScreen;   // screen coords at mousedown (for drag detection)
        private bool  _dragging;
        private bool  _hasDragged;        // true only if mouse actually moved while held

        // ── Chat state ────────────────────────────────────────────────────────
        private readonly List<(string role, string content)> _history
            = new List<(string, string)>();
        private readonly string _systemPrompt;
        private readonly Color  _accentColor;
        private readonly string _roleLabel;     // future: displayed in header tooltip

        // ── UI controls (expanded) ────────────────────────────────────────────
        private Panel      pnlChat;
        private RichTextBox rtbMessages;
        private TextBox    txtInput;
        private Button     btnSend, btnCollapse;
        private Label      lblHeader, lblModel;
        private Panel      pnlHeader, pnlInputArea;
        private Label      lblThinking;

        public FloatingChatbotForm()
        {
            // ── Determine role ────────────────────────────────────────────────
            if (AppSession.IsAdmin)
            {
                _accentColor = Color.FromArgb(22, 33, 62);
                _roleLabel   = "Admin  ·  CMS-AI";
                _systemPrompt =
                    "You are CMS-AI, the intelligent assistant for the Candidate Management System (CMS) " +
                    "at Gijima ICT. You have expert knowledge of all system capabilities including: " +
                    "candidate registration, approval workflows, project assignments, department management, " +
                    "broadcast messaging, audit trails, meeting readiness boards, risk alerts, " +
                    "the ER and Star Schema views, and role-based access control. " +
                    "Provide data-driven insights, answer admin questions precisely, " +
                    "and suggest evidence-based improvements to the system. " +
                    "Respond in a professional, concise, PhD-level manner.";
            }
            else if (AppSession.IsCandidate)
            {
                _accentColor = Color.FromArgb(37, 99, 235);
                _roleLabel   = "Candidate  ·  CMS-AI";
                _systemPrompt =
                    "You are CMS-AI, a friendly AI assistant for candidates (interns) in the " +
                    "Candidate Management System (CMS) at Gijima ICT. " +
                    "Guide candidates through: viewing their profile, navigating the My Projects " +
                    "Kanban board (Doing/Done columns), tracking their tasks, " +
                    "communicating with supervisors via Messages, and understanding their internship journey. " +
                    "Only answer questions relevant to what candidates can access — " +
                    "they cannot view the admin dashboard, audit trails, or other candidates' data. " +
                    "Be encouraging, supportive, and clear in your responses.";
            }
            else
            {
                _accentColor = Color.FromArgb(13, 110, 100);
                _roleLabel   = "Manager  ·  CMS-AI";
                _systemPrompt =
                    "You are CMS-AI, an intelligent AI assistant for managers in the " +
                    "Candidate Management System (CMS) at Gijima ICT. " +
                    "Help managers: monitor candidate performance, assign and track projects, " +
                    "send broadcast messages, review the meeting readiness board (Red/Yellow/Green flags), " +
                    "identify at-risk candidates, grant system access, and improve team outcomes. " +
                    "Provide professional coaching suggestions, performance insights, " +
                    "and answer questions about managing candidates effectively. " +
                    "Respond with managerial authority and actionable recommendations.";
            }

            InitForm();
        }

        private void InitForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            BackColor       = _accentColor;
            Size            = CollapsedSize;
            TopMost         = true;
            ShowInTaskbar   = false;
            StartPosition   = FormStartPosition.Manual;

            // Position: bottom-right corner
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(wa.Right - CollapsedSize.Width - 20,
                                 wa.Bottom - CollapsedSize.Height - 20);

            // ── Collapsed: round icon with drag + click ────────────────────────
            SetRoundRegion(CollapsedSize.Width, CollapsedSize.Height);

            MouseDown += OnIconMouseDown;
            MouseMove += OnIconMouseMove;
            MouseUp   += (s, e) =>
            {
                bool wasClick = !_hasDragged;   // click = held down but didn't drag
                _dragging   = false;
                _hasDragged = false;
                if (e.Button == MouseButtons.Left && wasClick)
                    Expand();
            };
            // Paint is handled entirely by OnPaint override below (no duplicate handler)

            // Tooltip
            var tip = new ToolTip { InitialDelay = 400, ReshowDelay = 200 };
            tip.SetToolTip(this, $"CMS-AI  ·  {_roleLabel}\nClick to open · Drag to move");

            BuildExpandedPanel();
        }

        // ── Round region helper ────────────────────────────────────────────────
        private void SetRoundRegion(int w, int h)
        {
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, w, h);
                Region = new Region(path);
            }
        }

        // ── Icon painting ─────────────────────────────────────────────────────
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!_expanded) OnIconPaint(this, e);
        }

        private void OnIconPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode         = SmoothingMode.AntiAlias;
            g.InterpolationMode     = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint     = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            int w = Width, h = Height;

            // ── Outer glow ring ───────────────────────────────────────────────
            using (var glowBr = new SolidBrush(Color.FromArgb(45, _accentColor.R, _accentColor.G, _accentColor.B)))
                g.FillEllipse(glowBr, 0, 0, w, h);

            // ── Main circle (gradient) ────────────────────────────────────────
            using (var grad = new LinearGradientBrush(
                new Rectangle(2, 2, w - 4, h - 4),
                ControlPaint.Light(_accentColor, 0.35f),
                ControlPaint.Dark(_accentColor, 0.15f),
                LinearGradientMode.ForwardDiagonal))
                g.FillEllipse(grad, 3, 3, w - 6, h - 6);

            // ── Inner shine ring ──────────────────────────────────────────────
            using (var shinePen = new Pen(Color.FromArgb(55, 255, 255, 255), 2f))
                g.DrawEllipse(shinePen, 7, 7, w - 15, h - 15);

            // ── Chat bubble icon (white, centred) ─────────────────────────────
            int cx = w / 2, cy = h / 2 - 2;
            using (var wb = new SolidBrush(Color.FromArgb(245, 255, 255, 255)))
            {
                // Main bubble body
                var bRect = new Rectangle(cx - 15, cy - 11, 30, 20);
                using (var path = new GraphicsPath())
                {
                    int r = 5;
                    path.AddArc(bRect.X,              bRect.Y,               r * 2, r * 2, 180, 90);
                    path.AddArc(bRect.Right - r * 2,  bRect.Y,               r * 2, r * 2, 270, 90);
                    path.AddArc(bRect.Right - r * 2,  bRect.Bottom - r * 2,  r * 2, r * 2,   0, 90);
                    path.AddArc(bRect.X,              bRect.Bottom - r * 2,  r * 2, r * 2,  90, 90);
                    path.CloseFigure();
                    g.FillPath(wb, path);
                }
                // Tail triangle
                g.FillPolygon(wb, new[] {
                    new Point(cx - 6, cy + 9),
                    new Point(cx - 14, cy + 18),
                    new Point(cx,     cy + 9)
                });
            }

            // ── Three dots inside bubble (typing indicator style) ─────────────
            using (var dotBr = new SolidBrush(_accentColor))
            {
                int dotY = cy - 4;
                g.FillEllipse(dotBr, cx - 9,  dotY, 5, 5);
                g.FillEllipse(dotBr, cx - 3,  dotY, 5, 5);
                g.FillEllipse(dotBr, cx + 3,  dotY, 5, 5);
            }

            // ── Sparkle ✦ top-right corner of bubble ─────────────────────────
            using (var sf = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                g.DrawString("✦", sf, Brushes.White,
                    new PointF(cx + 9, cy - 13));
        }

        // ── Drag ──────────────────────────────────────────────────────────────
        private void OnIconMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragging       = true;
                _hasDragged     = false;
                _dragStart      = e.Location;
                _mouseDownScreen = PointToScreen(e.Location);
            }
        }

        private void OnIconMouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragging) return;
            // Only register as a drag if moved more than 5px from mousedown
            Point now = PointToScreen(e.Location);
            if (!_hasDragged &&
                Math.Abs(now.X - _mouseDownScreen.X) < 5 &&
                Math.Abs(now.Y - _mouseDownScreen.Y) < 5)
                return;
            _hasDragged = true;
            Left += e.X - _dragStart.X;
            Top  += e.Y - _dragStart.Y;
        }

        // ── Build expanded panel ──────────────────────────────────────────────
        private void BuildExpandedPanel()
        {
            pnlChat = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.White,
                Visible   = false
            };

            // ── Header ────────────────────────────────────────────────────────
            pnlHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 56,
                BackColor = _accentColor
            };

            lblHeader = new Label
            {
                Text      = "CMS-AI  Assistant",
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = false,
                Location  = new Point(14, 6),
                Size      = new Size(260, 24)
            };

            lblModel = new Label
            {
                Text      = "Powered by Azure OpenAI  ·  " + EnvConfig.DeploymentName,
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                AutoSize  = false,
                Location  = new Point(14, 31),
                Size      = new Size(260, 18)
            };

            lblThinking = new Label
            {
                Text      = "Thinking…",
                Font      = new Font("Segoe UI", 8f, FontStyle.Italic),
                ForeColor = Color.FromArgb(200, 255, 220, 100),
                AutoSize  = true,
                Location  = new Point(14, 38),
                Visible   = false
            };

            btnCollapse = new Button
            {
                Text      = "✕",
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Size      = new Size(36, 36),
                Cursor    = Cursors.Hand
            };
            btnCollapse.FlatAppearance.BorderSize = 0;
            btnCollapse.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 255, 255, 255);
            btnCollapse.Click += (s, e) => Collapse();

            pnlHeader.Controls.AddRange(new Control[] { lblHeader, lblModel, lblThinking, btnCollapse });
            pnlHeader.Resize += (s, e) =>
            {
                btnCollapse.Location = new Point(pnlHeader.Width - 42, 10);
            };

            // ── Messages ──────────────────────────────────────────────────────
            rtbMessages = new RichTextBox
            {
                Dock       = DockStyle.Fill,
                ReadOnly   = true,
                BackColor  = Color.FromArgb(250, 251, 253),
                BorderStyle= BorderStyle.None,
                Font       = new Font("Segoe UI", 9f),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap   = true,
                Padding    = new Padding(8)
            };

            AppendMessage("assistant",
                $"Hello{(AppSession.CurrentUser != null ? " " + AppSession.CurrentUser.Username : "")}! " +
                "I'm CMS-AI, your intelligent assistant. How can I help you today?");

            // ── Input area ────────────────────────────────────────────────────
            pnlInputArea = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 80,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding   = new Padding(8)
            };
            pnlInputArea.Paint += (s, ev) =>
            {
                using (var p = new Pen(Color.FromArgb(220, 224, 230), 1f))
                    ev.Graphics.DrawLine(p, 0, 0, pnlInputArea.Width, 0);
            };

            txtInput = new TextBox
            {
                Multiline   = true,
                ScrollBars  = ScrollBars.None,
                Font        = new Font("Segoe UI", 9.5f),
                BackColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location    = new Point(8, 8),
                Size        = new Size(286, 62)
            };
            txtInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    e.SuppressKeyPress = true;
                    SendMessage();
                }
            };

            btnSend = new Button
            {
                Text      = "Send",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                BackColor = _accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Location  = new Point(300, 8),
                Size      = new Size(74, 62)
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += (s, e) => SendMessage();

            pnlInputArea.Controls.AddRange(new Control[] { txtInput, btnSend });

            // ── Assemble ──────────────────────────────────────────────────────
            pnlChat.Controls.AddRange(new Control[] { rtbMessages, pnlHeader, pnlInputArea });
            Controls.Add(pnlChat);
        }

        // ── Expand / Collapse ─────────────────────────────────────────────────
        private void Expand()
        {
            _expanded = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Size     = ExpandedSize;
            Region   = null;
            BackColor = Color.White;
            pnlChat.Visible = true;
            pnlChat.BringToFront();

            // Reposition so it doesn't go off-screen
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            if (Left + Width  > wa.Right)  Left = wa.Right  - Width  - 10;
            if (Top  + Height > wa.Bottom) Top  = wa.Bottom - Height - 10;
            if (Left < wa.Left)  Left = wa.Left  + 10;
            if (Top  < wa.Top)   Top  = wa.Top   + 10;

            txtInput.Focus();
        }

        private void Collapse()
        {
            _expanded = false;
            FormBorderStyle = FormBorderStyle.None;
            pnlChat.Visible = false;
            Size            = CollapsedSize;
            BackColor       = _accentColor;
            SetRoundRegion(CollapsedSize.Width, CollapsedSize.Height);
            Invalidate();
        }

        // ── Messaging ─────────────────────────────────────────────────────────
        private void SendMessage()
        {
            string msg = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            AppendMessage("user", msg);
            _history.Add(("user", msg));
            txtInput.Clear();

            btnSend.Enabled      = false;
            lblThinking.Visible  = true;

            // Snapshot history for background thread
            var historyCopy = new List<(string, string)>(_history);
            string prompt   = _systemPrompt;

            ThreadPool.QueueUserWorkItem(_ =>
            {
                string reply = AzureOpenAIService.Ask(msg, prompt, historyCopy);

                Invoke(new Action(() =>
                {
                    lblThinking.Visible = false;
                    btnSend.Enabled     = true;
                    AppendMessage("assistant", reply);
                    _history.Add(("assistant", reply));
                }));
            });
        }

        private void AppendMessage(string role, string text)
        {
            bool isUser = role == "user";

            rtbMessages.SuspendLayout();

            // Separator
            if (rtbMessages.TextLength > 0)
                rtbMessages.AppendText("\n");

            // Timestamp + sender label
            string prefix = isUser
                ? $"[{DateTime.Now:HH:mm}]  You\n"
                : $"[{DateTime.Now:HH:mm}]  CMS-AI\n";

            AppendRun(prefix,
                new Font("Segoe UI", 8f, FontStyle.Bold),
                isUser ? Color.FromArgb(30, 64, 175) : Color.FromArgb(13, 110, 100));

            // Message body — parse **bold** markers
            var bodyFont  = new Font("Segoe UI", 9f);
            var bodyColor = Color.FromArgb(30, 41, 59);
            AppendMarkdown(text + "\n", bodyFont, bodyColor);

            rtbMessages.ResumeLayout();
            rtbMessages.ScrollToCaret();
        }

        /// <summary>
        /// Appends text to the RichTextBox, rendering **bold** spans as bold
        /// and stripping the surrounding ** markers.
        /// </summary>
        private void AppendMarkdown(string text, Font baseFont, Color color)
        {
            var boldFont = new Font(baseFont.FontFamily, baseFont.Size, FontStyle.Bold);
            int pos = 0;

            while (pos < text.Length)
            {
                int markerStart = text.IndexOf("**", pos, StringComparison.Ordinal);
                if (markerStart < 0)
                {
                    // No more bold markers — append remainder as normal
                    AppendRun(text.Substring(pos), baseFont, color);
                    break;
                }

                // Append normal text before the opening **
                if (markerStart > pos)
                    AppendRun(text.Substring(pos, markerStart - pos), baseFont, color);

                // Find closing **
                int markerEnd = text.IndexOf("**", markerStart + 2, StringComparison.Ordinal);
                if (markerEnd < 0)
                {
                    // No closing ** — treat the rest as normal (drop the stray **)
                    AppendRun(text.Substring(markerStart + 2), baseFont, color);
                    break;
                }

                // Append the bold content (without the ** markers)
                string boldText = text.Substring(markerStart + 2, markerEnd - markerStart - 2);
                if (boldText.Length > 0)
                    AppendRun(boldText, boldFont, color);

                pos = markerEnd + 2;
            }
        }

        /// <summary>Appends a styled run to the RichTextBox.</summary>
        private void AppendRun(string text, Font font, Color color)
        {
            rtbMessages.SelectionStart  = rtbMessages.TextLength;
            rtbMessages.SelectionLength = 0;
            rtbMessages.SelectionColor  = color;
            rtbMessages.SelectionFont   = font;
            rtbMessages.AppendText(text);
        }

        // ── Override drag for expanded state (header drag) ────────────────────
        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST   = 0x0084;
            const int HTCAPTION      = 2;

            if (m.Msg == WM_NCHITTEST && _expanded)
            {
                base.WndProc(ref m);
                // Allow dragging via the header panel
                Point pt = PointToClient(new Point(m.LParam.ToInt32() & 0xFFFF,
                                                    m.LParam.ToInt32() >> 16));
                if (pt.Y < 56) m.Result = (IntPtr)HTCAPTION;
                return;
            }
            base.WndProc(ref m);
        }

        protected override bool ShowWithoutActivation => true;

        // ── Intercept close — always collapse to icon, never close ────────────
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;   // do NOT close the form
                if (_expanded) Collapse();
                return;
            }
            base.OnFormClosing(e);
        }
    }
}
