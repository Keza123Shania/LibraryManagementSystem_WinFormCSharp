using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem.Services
{
    /// <summary>
    /// Handles sending emails using SMTP. This implementation reads configuration
    /// from App.config for security and flexibility.
    /// </summary>
    public static class EmailService
    {
        /// <summary>
        /// Asynchronously sends an OTP email to the specified recipient.
        /// </summary>
        /// <param name="recipientEmail">The recipient's email address.</param>
        /// <param name="otp">The One-Time Password to send.</param>
        public static async Task SendOtpAsync(string recipientEmail, string otp)
        {
            try
            {
                // Read settings from App.config
                var host = ConfigurationManager.AppSettings["SmtpHost"];
                var port = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
                var useSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
                var userName = ConfigurationManager.AppSettings["SmtpUser"];
                var password = ConfigurationManager.AppSettings["SmtpPass"];

                if (string.IsNullOrEmpty(userName) || userName.Contains("YOUR_GMAIL"))
                {
                    MessageBox.Show("Email service is not configured. Please update App.config.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Set up the SMTP client
                var client = new SmtpClient(host, port)
                {
                    Credentials = new NetworkCredential(userName, password),
                    EnableSsl = useSsl
                };

                // Create the email message
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(userName, "Library System"),
                    Subject = "Your Library Verification Code",
                    Body = $"<p>Hello,</p><p>Your verification code for the Library Management System is: <strong>{otp}</strong></p><p>This code will expire in 10 minutes.</p>",
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(recipientEmail);

                // Send the email asynchronously
                await client.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                // Log the exception or show a more user-friendly message
                MessageBox.Show($"Failed to send email. Please check your internet connection and App.config settings.\n\nError: {ex.Message}",
                                "Email Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}

