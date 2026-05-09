using System;
using System.Drawing;
using System.Windows.Forms;
using EmployeeMNM.BLL;
using EmployeeMNM.Forms;
using EmployeeMNM.Models;
using EmployeeMNM.Utils;

namespace EmployeeManagementSystem.Forms
{
    // ============================================================
    // MVC View – Login Form
    // ============================================================
    public class LoginForm : Form
    {
        // ── Controls ─────────────────────────────────────────────
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlCard;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Label lblError;
        private Label lblVersion;

        private readonly UserService _userService = new UserService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // ── Form ──────────────────────────────────────────────
            this.Text = "Employee Management System – Login";
            this.Size = new Size(480, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // ── Header panel ─────────────────────────────────────
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 160,
                BackColor = Color.FromArgb(37, 99, 235)   // Blue-600
            };

            lblTitle = new Label
            {
                Text = "Employee Management",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(40, 40)
            };

            lblSubtitle = new Label
            {
                Text = "Please sign in to continue",
                ForeColor = Color.FromArgb(186, 213, 255),
                Font = new Font("Segoe UI", 10f),
                AutoSize = true,
                Location = new Point(40, 75)
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);

            // ── Card panel ────────────────────────────────────────
            pnlCard = new Panel
            {
                Size = new Size(380, 320),
                Location = new Point(50, 180),
                BackColor = Color.White,
                Padding = new Padding(30)
            };
            pnlCard.Paint += (s, e) =>
            {
                var g = e.Graphics;
                var rect = new Rectangle(0, 0, pnlCard.Width - 1, pnlCard.Height - 1);
                using (var pen = new Pen(Color.FromArgb(226, 232, 240), 1))
                    g.DrawRectangle(pen, rect);
            };

            // ── Username ─────────────────────────────────────────
            lblUsername = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(30, 52),
                Size = new Size(320, 30),
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "admin"   // default for convenience
            };

            // ── Password ─────────────────────────────────────────
            lblPassword = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(30, 100),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(30, 122),
                Size = new Size(320, 30),
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●',
                Text = "admin123"  // default for convenience
            };

            chkShowPassword = new CheckBox
            {
                Text = "Show password",
                Location = new Point(30, 160),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.Gray
            };
            chkShowPassword.CheckedChanged += (s, e) =>
                txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';

            // ── Error label ───────────────────────────────────────
            lblError = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(220, 38, 38),
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(30, 190),
                Size = new Size(320, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // ── Login button ──────────────────────────────────────
            btnLogin = new Button
            {
                Text = "Sign In",
                Location = new Point(30, 215),
                Size = new Size(320, 42),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            pnlCard.Controls.AddRange(new Control[]
            {
                lblUsername, txtUsername,
                lblPassword, txtPassword,
                chkShowPassword, lblError, btnLogin
            });

            // ── Version label ─────────────────────────────────────
            lblVersion = new Label
            {
                Text = "© 2026 Employee Management System",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8f),
                AutoSize = true,
                Location = new Point(90, 535)
            };

            this.Controls.AddRange(new Control[] { pnlHeader, pnlCard, lblVersion });

            // Allow Enter key on password field to trigger login
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(null, null); };
            txtUsername.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) txtPassword.Focus(); };
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            btnLogin.Enabled = false;
            btnLogin.Text = "Signing in…";

            try
            {
                User user = _userService.Login(txtUsername.Text, txtPassword.Text);
                if (user != null)
                {
                    // Store session and open Dashboard
                    SessionManager.Login(user);
                    var dashboard = new DashboardForm();
                    dashboard.Show();
                    this.Hide();
                    dashboard.FormClosed += (s2, e2) => this.Close();
                }
                else
                {
                    lblError.Text = "⚠ Invalid username or password.";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "⚠ " + ex.Message;
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Sign In";
            }
        }
    }
}
