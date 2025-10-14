using System;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;
using LibraryManagementSystem.Views;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmLogin : Form
    {
        private readonly UserController _userController;

        public frmLogin()
        {
            InitializeComponent();
            _userController = new UserController();
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.lblRegisterLink.Click += new System.EventHandler(this.lblRegisterLink_Click);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // This call now receives the specific message from the controller.
            var (isAuthenticated, userData, message) = _userController.AuthenticateUser(username, password);

            if (isAuthenticated)
            {
                int userId = Convert.ToInt32(userData["UserID"]);
                int roleId = Convert.ToInt32(userData["RoleID"]);

                this.Hide();

                using (frmMainDashboard mainDashboard = new frmMainDashboard(userId, roleId))
                {
                    mainDashboard.ShowDialog();
                }

                txtPassword.Clear();
                this.Show();
            }
            else
            {
                // Display the specific error message provided by the controller.
                MessageBox.Show(message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblRegisterLink_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var registerForm = new frmRegister())
            {
                registerForm.ShowDialog();
            }
            this.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

