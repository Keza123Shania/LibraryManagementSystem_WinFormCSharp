using System;
using System.Data;
using System.Data.SqlClient;
using LibraryManagementSystem.DataAccess;
using LibraryManagementSystem.Security;

namespace LibraryManagementSystem.Controllers
{
    public class AdminController
    {
        public DataTable GetAllRoles()
        {
            // This can be refined to only return Admin/Librarian roles if desired
            return DatabaseHelper.ExecuteQuery("sp_GetAllRoles");
        }

        public DataTable GetStaffUsers()
        {
            return DatabaseHelper.ExecuteQuery("sp_GetStaffUsers");
        }

        public (bool IsSuccess, string Message) CreateStaffUser(string username, string password, string fullName, string email, int roleId)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                return (false, "All fields are required to create a new staff user.");
            }
            if (password.Length < 8)
            {
                return (false, "Password must be at least 8 characters long.");
            }

            try
            {
                string passwordHash = PasswordHasher.HashPassword(password);
                var parameters = new[]
                {
                    new SqlParameter("@Username", username),
                    new SqlParameter("@PasswordHash", passwordHash),
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@RoleID", roleId)
                };

                DatabaseHelper.ExecuteNonQuery("sp_AdminCreateStaff", parameters);
                return (true, "Staff account created successfully.");
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                return (false, "A user with this username or email already exists.");
            }
            catch (Exception ex)
            {
                return (false, $"An unexpected database error occurred: {ex.Message}");
            }
        }

        public (bool IsSuccess, string Message) UpdateUser(int userId, string username, string fullName, string email, int roleId, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                return (false, "Username, Full Name, and Email cannot be empty.");
            }

            // Optional password update
            string passwordHash = null;
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (newPassword.Length < 8)
                {
                    return (false, "New password must be at least 8 characters long.");
                }
                passwordHash = PasswordHasher.HashPassword(newPassword);
            }

            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@UserID", userId),
                    new SqlParameter("@Username", username),
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@RoleID", roleId),
                    new SqlParameter("@PasswordHash", (object)passwordHash ?? DBNull.Value) // Handle optional password
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery("sp_AdminUpdateUser", parameters);
                if (rowsAffected > 0)
                {
                    return (true, "User details updated successfully.");
                }
                return (false, "Could not find the user to update.");
            }
            catch (Exception ex)
            {
                return (false, $"An unexpected error occurred: {ex.Message}");
            }
        }

        public (bool IsSuccess, string Message) DeleteUser(int userId)
        {
            try
            {
                var parameter = new SqlParameter("@UserID", userId);
                int rowsAffected = DatabaseHelper.ExecuteNonQuery("sp_AdminDeleteUser", parameter);
                if (rowsAffected > 0)
                {
                    return (true, "User deleted successfully.");
                }
                return (false, "Could not find the user to delete.");
            }
            catch (Exception ex)
            {
                return (false, $"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}

