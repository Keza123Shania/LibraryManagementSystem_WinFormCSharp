using System;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmOtpVerification : Form
    {
        private readonly UserController _userController;
        private readonly string _userEmail; // Field to store the user's email

        // The constructor now accepts the user's email address
        public frmOtpVerification(UserController userController, string userEmail)
        {
            InitializeComponent();
            _userController = userController;
            _userEmail = userEmail; // Store the email
            this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOtp.Text))
            {
                MessageBox.Show("Please enter the OTP.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Step 1: Check if the entered OTP is correct
                if (_userController.VerifyOtp(txtOtp.Text.Trim()))
                {
                    // Step 2: Call the controller to update the database
                    _userController.MarkUserAsVerified(_userEmail);

                    // Step 3: Inform the user and proceed to login
                    MessageBox.Show("Account verified successfully! You can now log in.", "Verification Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    var loginForm = new frmLogin();
                    loginForm.Show();
                }
                else
                {
                    MessageBox.Show("Invalid verification code. Please try again.", "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // --- THIS IS THE IMPORTANT CHANGE ---
                // We will now build a more detailed error message to show the root cause.
                string detailedError = "An error occurred during the final verification step:\n\n";
                detailedError += "Primary Error: " + ex.Message;

                // The InnerException contains the specific message from the database.
                if (ex.InnerException != null)
                {
                    detailedError += "\n\nDatabase Details: " + ex.InnerException.Message;
                }

                MessageBox.Show(detailedError, "Detailed Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var loginForm = new frmLogin();
            this.Hide();
            loginForm.Show();
        }
    }
}

