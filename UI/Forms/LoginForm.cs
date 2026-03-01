using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InternManagementSystem.Services;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.UI.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService = new AuthService();
        private bool _passwordVisible = false;

        public LoginForm()
        {
            InitializeComponent();
            // Closing the login window exits the entire application.
            this.FormClosing += (s, e) => Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            PerformLogin();
        }

        private void PerformLogin()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter both username and password.");
                return;
            }

            SetLoadingState(true);

            try
            {
                var result = _authService.Login(username, password);

                if (result.Success)
                {
                    lblError.Visible = false;
                    txtUsername.Text = "";
                    txtPassword.Text = "";
                    var dashboard = new MainDashboardForm();
                    // When the dashboard closes (logout or X button), bring the login screen back.
                    dashboard.FormClosed += (s, ev) =>
                    {
                        this.Show();
                        this.BringToFront();
                        txtUsername.Focus();
                    };
                    this.Hide();
                    dashboard.Show();
                }
                else
                {
                    ShowError(result.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError("Connection error: " + ex.Message);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void ShowError(string message)
        {
            lblError.Text    = "  " + message;
            lblError.Visible = true;
        }

        private void SetLoadingState(bool loading)
        {
            btnLogin.Enabled = !loading;
            btnLogin.Text    = loading ? "Signing in…" : "Sign In";
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            _passwordVisible = !_passwordVisible;
            txtPassword.UseSystemPasswordChar = !_passwordVisible;
            btnTogglePassword.Text = _passwordVisible ? "🙈" : "👁";
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) PerformLogin();
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtPassword.Focus();
        }
    }
}
