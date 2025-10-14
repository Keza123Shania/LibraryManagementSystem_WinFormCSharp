using System;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmRegister : Form
    {
        private readonly UserController _userController;

        public frmRegister()
        {
            InitializeComponent();
            _userController = new UserController();
            // Populate the roles dropdown
            cmbRole.Items.Add("Student");
            cmbRole.Items.Add("Librarian");
            cmbRole.Items.Add("Admin");
            cmbRole.SelectedIndex = 0; // Default to 'Student'
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            // Simple validation
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Map the selected role string to its RoleID
            int roleId = cmbRole.SelectedItem.ToString() == "Student" ? 3 :
                         cmbRole.SelectedItem.ToString() == "Librarian" ? 2 : 1;

            string email = txtEmail.Text.Trim();

            // Show a loading indicator
            btnRegister.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            var (isSuccess, errorMessage) = await _userController.RegisterUserAsync(
                txtUsername.Text.Trim(),
                txtPassword.Text,
                txtFullName.Text.Trim(),
                email,
                roleId
            );

            // Hide loading indicator
            btnRegister.Enabled = true;
            this.Cursor = Cursors.Default;

            if (isSuccess)
            {
                MessageBox.Show("Registration successful! Please check your email for the OTP.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                // THE FIX: Pass both the controller and the user's email to the OTP form
                var otpForm = new frmOtpVerification(_userController, email);
                otpForm.Show();
            }
            else
            {
                MessageBox.Show(errorMessage, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblLoginLink_Click(object sender, EventArgs e)
        {
            this.Hide();
            var loginForm = new frmLogin();
            loginForm.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

