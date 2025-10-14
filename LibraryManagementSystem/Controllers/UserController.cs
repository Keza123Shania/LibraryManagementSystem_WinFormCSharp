using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using LibraryManagementSystem.DataAccess;
using LibraryManagementSystem.Security;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Controllers
{
    public class UserController
    {
        private string _otp;
        private string _userEmailForVerification;

        // --- SECURE AUTHENTICATION LOGIC (IMPROVED) ---
        public (bool IsAuthenticated, DataRow UserData, string Message) AuthenticateUser(string username, string password)
        {
            try
            {
                var parameters = new[] { new SqlParameter("@Username", username) };
                DataTable result = DatabaseHelper.ExecuteQuery("sp_GetUserByUsername", parameters);

                if (result.Rows.Count == 0)
                {
                    // Case 1: User does not exist.
                    return (false, null, "Invalid username or password.");
                }

                DataRow userData = result.Rows[0];
                string storedHash = userData["PasswordHash"].ToString();
                bool isVerified = Convert.ToBoolean(userData["IsVerified"]);

                if (!isVerified)
                {
                    // Case 2: User exists but is not verified.
                    return (false, null, "Your account has not been verified. Please check your email.");
                }

                if (PasswordHasher.VerifyPassword(password, storedHash))
                {
                    // Case 3: Success!
                    return (true, userData, "Login successful.");
                }
                else
                {
                    // Case 4: User exists, is verified, but password is wrong.
                    return (false, null, "Invalid username or password.");
                }
            }
            catch (Exception ex)
            {
                // General error case
                return (false, null, $"An unexpected database error occurred: {ex.Message}");
            }
        }

        // --- REGISTRATION LOGIC (OTP CALL FIXED) ---
        public async Task<(bool IsSuccess, string ErrorMessage)> RegisterUserAsync(string username, string password, string fullName, string email, int roleId)
        {
            if (password.Length < 8)
            {
                return (false, "Password must be at least 8 characters long.");
            }

            string hashedPassword = PasswordHasher.HashPassword(password);
            _userEmailForVerification = email;

            SqlParameter[] parameters =
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", hashedPassword),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Email", email),
                new SqlParameter("@RoleID", roleId)
            };

            try
            {
                DatabaseHelper.ExecuteNonQuery("sp_RegisterUser", parameters);

               
                // --- THIS IS THE CORRECTED LOGIC ---
                // 1. Generate the OTP first.
                _otp = new Random().Next(100000, 999999).ToString();

                // 2. Call the static method directly on the class and await it.
                await EmailService.SendOtpAsync(email, _otp);

                return (true, string.Empty);
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                return (false, "Username or email already exists.");
            }
            catch (Exception ex)
            {
                return (false, $"An unexpected error occurred: {ex.Message}");
            }
        }

        public bool VerifyOtp(string otp)
        {
            return _otp == otp;
        }

        public void MarkUserAsVerified(string email)
        {
            SqlParameter param = new SqlParameter("@Email", email);
            int rowsAffected = DatabaseHelper.ExecuteNonQuery("sp_VerifyUser", param);

            if (rowsAffected == 0)
            {
                throw new Exception("Failed to update the user's verification status in the database.");
            }
        }
    }
}

