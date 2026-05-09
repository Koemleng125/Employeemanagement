using System;
using System.Drawing;
using System.Windows.Forms;
using EmployeeMNM.BLL;
using EmployeeMNM.Forms;
using EmployeeMNM.Models;
using EmployeeMNM.Observers;
using EmployeeMNM.Utils;

namespace EmployeeMNM.Forms
{
    // ============================================================
    // Dashboard Form  –  implements IDataObserver (Observer Pattern)
    // Auto-refreshes stat cards whenever any data changes.
    // ============================================================
    public class DashboardForm : Form, IDataObserver
    {
        // ── Stat value labels (updated by LoadStats) ──────────────
        private Label lblTotalEmployees;
        private Label lblTotalDepts;
        private Label lblPresentToday;
        private Label lblAbsentToday;
        private Label lblLateToday;
        private Label lblTotalPositions;

        private Label lblStatusBar;

        private readonly AttendanceService _attendanceService = new AttendanceService();

        public DashboardForm()
        {
            InitializeComponent();
            DataChangeNotifier.Instance.RegisterObserver(this);
            LoadStats();
        }

        // ── Observer callback ─────────────────────────────────────
        public void OnDataChanged(object sender, DataChangeEventArgs e)
        {
            if (this.InvokeRequired)
                this.Invoke(new Action(() => OnDataChanged(sender, e)));
            else
            {
                LoadStats();
                lblStatusBar.Text = $"Last updated: {e.Message}  [{e.Timestamp:HH:mm:ss}]";
            }
        }

        private void LoadStats()
        {
            try
            {
                DashboardStats s = _attendanceService.GetDashboardStats();
                lblTotalEmployees.Text = s.TotalEmployees.ToString();
                lblTotalDepts.Text = s.TotalDepartments.ToString();
                lblTotalPositions.Text = s.TotalPositions.ToString();
                lblPresentToday.Text = s.PresentToday.ToString();
                lblAbsentToday.Text = s.AbsentToday.ToString();
                lblLateToday.Text = s.LateToday.ToString();
            }
            catch (Exception ex)
            {
                lblStatusBar.Text = "Could not load stats: " + ex.Message;
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Employee Management System - Dashboard";
            this.Size = new Size(1080, 750);
            this.MinimumSize = new Size(950, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(243, 244, 246);
            this.Font = new Font("Segoe UI", 9.5f);
            this.FormBorderStyle = FormBorderStyle.Sizable;

            // ── Top header bar ────────────────────────────────────
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(37, 99, 235)
            };

            var lblAppTitle = new Label
            {
                Text = "Employee Management System",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(220, 17)
            };

            var lblUserInfo = new Label
            {
                Text = $"  {SessionManager.CurrentUser?.Username}  |  {SessionManager.CurrentUser?.Role}",
                ForeColor = Color.FromArgb(186, 213, 255),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(820, 21)
            };

            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Controls.Add(lblUserInfo);

            // ── Left sidebar ──────────────────────────────────────
            var pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 210,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            // Sidebar title
            var lblSideTitle = new Label
            {
                Text = "MAIN MENU",
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 18)
            };
            pnlSidebar.Controls.Add(lblSideTitle);

            // Nav items: text, accent color, Y position
            var navItems = new[]
            {
                new { Label = " 👥 Employees",   Color = Color.FromArgb(37, 99, 235),   Y = 48  },
                new { Label = " 🏢 Departments", Color = Color.FromArgb(5, 150, 105),   Y = 98  },
                new { Label = " 💼 Positions",   Color = Color.FromArgb(124, 58, 237),  Y = 148 },
                new { Label = " 💰 Salary",      Color = Color.FromArgb(5, 150, 105),   Y = 198 },
                new { Label = " 📅 Attendance",  Color = Color.FromArgb(245, 158, 11),  Y = 248 },
            };

            var navButtons = new Button[navItems.Length];
            for (int i = 0; i < navItems.Length; i++)
            {
                int idx = i;
                var item = navItems[i];
                var btn = new Button
                {
                    Text = item.Label,
                    Location = new Point(8, item.Y),
                    Size = new Size(194, 42),
                    BackColor = Color.Transparent,
                    ForeColor = Color.FromArgb(203, 213, 225),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI Emoji", 9.5f),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);

                // Left colour stripe drawn via Paint
                Color accent = item.Color;
                btn.Paint += (s, e) =>
                {
                    using (var brush = new SolidBrush(accent))
                        e.Graphics.FillRectangle(brush, 0, 0, 3, btn.Height);
                };

                btn.Click += (s, e) =>
                {
                    Form f = idx == 0 ? (Form)new EmployeeForm() :
                             idx == 1 ? (Form)new DepartmentForm() :
                             idx == 2 ? (Form)new PositionForm() :
                             idx == 3 ? (Form)new SalaryForm() :
                                        (Form)new AttendanceForm();
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.Show();
                };

                navButtons[i] = btn;
                pnlSidebar.Controls.Add(btn);
            }

            // Logout button at bottom
            var btnLogout = new Button
            {
                Text = "🚪 Logout",
                Location = new Point(6, 560),
                Size = new Size(194, 42),
                BackColor = Color.FromArgb(127, 29, 29),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI Emoji", 9.5f),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;
            pnlSidebar.Controls.Add(btnLogout);

            // ── Main content area ─────────────────────────────────
            var pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(243, 244, 246),
                Padding = new Padding(28, 20, 28, 20)
            };

            // Section heading
            var lblHeading = new Label
            {
                Text = "Dashboard Overview",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(28, 18),
                ForeColor = Color.FromArgb(17, 24, 39)
            };
            pnlContent.Controls.Add(lblHeading);

            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, MMMM dd yyyy"),
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(107, 114, 128),
                AutoSize = true,
                Location = new Point(28, 48)
            };
            pnlContent.Controls.Add(lblDate);

            // ── Stat Cards ────────────────────────────────────────
            var cardDefs = new[]
            {
                new { Title = "Total Employees",   Accent = Color.FromArgb(37,  99,  235), Icon = "👥" },
                new { Title = "Total Departments", Accent = Color.FromArgb(5,   150, 105), Icon = "🏢" },
                new { Title = "Total Positions",   Accent = Color.FromArgb(124, 58,  237), Icon = "💼" },
                new { Title = "Present Today",     Accent = Color.FromArgb(16,  185, 129), Icon = "✅" },
                new { Title = "Absent Today",      Accent = Color.FromArgb(239, 68,  68),  Icon = "❌" },
                new { Title = "Late Today",        Accent = Color.FromArgb(245, 158, 11),  Icon = "⏰" },
            };

            // Initialise the 6 stat labels in correct order
            lblTotalEmployees = new Label();
            lblTotalDepts = new Label();
            lblTotalPositions = new Label();
            lblPresentToday = new Label();
            lblAbsentToday = new Label();
            lblLateToday = new Label();

            Label[] statLabels = {
                lblTotalEmployees, lblTotalDepts, lblTotalPositions,
                lblPresentToday,   lblAbsentToday, lblLateToday
            };

            const int cardW = 255;
            const int cardH = 118;
            const int cardGap = 22;
            const int startX = 28;
            const int startY = 76;
            const int cols = 3;

            for (int i = 0; i < cardDefs.Length; i++)
            {
                int col = i % cols;
                int row = i / cols;
                int x = startX + col * (cardW + cardGap);
                int y = startY + row * (cardH + cardGap);

                var card = BuildStatCard(
                    cardDefs[i].Title,
                    cardDefs[i].Accent,
                    cardDefs[i].Icon,
                    statLabels[i],
                    new Point(x, y),
                    new Size(cardW, cardH));

                pnlContent.Controls.Add(card);
            }

            // ── Quick Actions ─────────────────────────────────────
            int qaY = startY + 2 * (cardH + cardGap) + 14;

            var lblQuick = new Label
            {
                Text = "Quick Actions",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(startX, qaY),
                ForeColor = Color.FromArgb(17, 24, 39)
            };
            pnlContent.Controls.Add(lblQuick);

            var qaItems = new[]
            {
                new { Text = "Add Employee",       Color = Color.FromArgb(37, 99, 235)  },
                new { Text = "Record Attendance",  Color = Color.FromArgb(16, 185, 129) },
                new { Text = "Add Salary Record",  Color = Color.FromArgb(245, 158, 11) },
                new { Text = "Manage Departments", Color = Color.FromArgb(124, 58, 237) },
            };

            for (int i = 0; i < qaItems.Length; i++)
            {
                int idx = i;
                var qa = new Button
                {
                    Text = qaItems[i].Text,
                    Location = new Point(startX + i * 198, qaY + 32),
                    Size = new Size(185, 40),
                    BackColor = qaItems[i].Color,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                qa.FlatAppearance.BorderSize = 0;
                qa.Click += (s, e) =>
                {
                    Form f = idx == 0 ? (Form)new EmployeeForm() :
                             idx == 1 ? (Form)new AttendanceForm() :
                             idx == 2 ? (Form)new SalaryForm() :
                                        (Form)new DepartmentForm();
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.Show();
                };
                pnlContent.Controls.Add(qa);
            }

            // ── Status bar ────────────────────────────────────────
            var pnlStatus = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                BackColor = Color.FromArgb(226, 232, 240)
            };
            lblStatusBar = new Label
            {
                Text = "Dashboard loaded.",
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 8.5f),
                AutoSize = true,
                Location = new Point(12, 6)
            };
            pnlStatus.Controls.Add(lblStatusBar);

            // Add controls — order matters for z-order with DockStyle
            this.Controls.Add(pnlContent);   // Fill — must be added before Left/Top
            this.Controls.Add(pnlSidebar);   // Left
            this.Controls.Add(pnlHeader);    // Top
            this.Controls.Add(pnlStatus);    // Bottom
        }

        // ── Card builder ──────────────────────────────────────────
        /// <summary>
        /// Builds a stat card with a coloured icon box on the left showing
        /// the emoji via "Segoe UI Emoji" font, and title + number on the right.
        /// </summary>
        private Panel BuildStatCard(string title, Color accent, string iconText,
                                     Label statLabel, Point location, Size size)
        {
            var card = new Panel
            {
                Location = location,
                Size = size,
                BackColor = Color.White
            };

            // Border + bottom accent stripe via Paint
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1))
                    g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                using (var brush = new SolidBrush(accent))
                    g.FillRectangle(brush, 0, card.Height - 4, card.Width, 4);
            };

            // ── Coloured icon box ──────────────────────────────────
            const int iconBoxW = 56;
            const int iconBoxH = 56;
            int iconBoxX = 16;
            int iconBoxY = (size.Height - 4 - iconBoxH) / 2;

            var pnlIcon = new Panel
            {
                Location = new Point(iconBoxX, iconBoxY),
                Size = new Size(iconBoxW, iconBoxH),
                BackColor = Color.FromArgb(
                    Math.Min(255, accent.R + 180),
                    Math.Min(255, accent.G + 180),
                    Math.Min(255, accent.B + 180))
            };

            Color accentCopy = accent;
            string iconCopy = iconText;

            // ── FIX: Use "Segoe UI Emoji" at 22pt so glyphs render correctly ──
            pnlIcon.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Resolve emoji-capable font with fallback
                Font emojiFont;
                try { emojiFont = new Font("Segoe UI Emoji", 22f); }
                catch { emojiFont = new Font("Segoe UI Symbol", 22f); }

                using (emojiFont)
                using (var brush = new SolidBrush(accentCopy))
                {
                    var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(iconCopy, emojiFont, brush,
                        new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
                }
            };

            // ── Text area (title + number) to the right of icon ───
            int textX = iconBoxX + iconBoxW + 14;
            int textW = size.Width - textX - 12;

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(textX, 18),
                Size = new Size(textW, 22),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(107, 114, 128),
                TextAlign = ContentAlignment.MiddleLeft
            };

            statLabel.Text = "0";
            statLabel.Location = new Point(textX, 44);
            statLabel.Size = new Size(textW, 48);
            statLabel.Font = new Font("Segoe UI", 26f, FontStyle.Bold);
            statLabel.ForeColor = accent;
            statLabel.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(pnlIcon);
            card.Controls.Add(lblTitle);
            card.Controls.Add(statLabel);
            return card;
        }

        // ── Logout ────────────────────────────────────────────────
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataChangeNotifier.Instance.RemoveObserver(this);
                SessionManager.Logout();
                if (Application.OpenForms.Count > 0)
                    Application.OpenForms[0].Show();
                this.Close();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DataChangeNotifier.Instance.RemoveObserver(this);
            base.OnFormClosing(e);
        }
    }
}