using System;
using System.Data;
using System.Data.SqlClient;
using LibraryManagementSystem.DataAccess;

namespace LibraryManagementSystem.Controllers
{
    public class StudentController
    {
        public DataTable GetAllStudents()
        {
            return DatabaseHelper.ExecuteQuery("sp_GetAllStudents");
        }

        public bool UpdateStudent(int userId, string username, string fullName, string email, out string message)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                message = "Username, Full Name, and Email cannot be empty.";
                return false;
            }

            SqlParameter[] parameters =
            {
                new SqlParameter("@UserID", userId),
                new SqlParameter("@Username", username),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Email", email)
            };

            try
            {
                int rowsAffected = DatabaseHelper.ExecuteNonQuery("sp_UpdateStudent", parameters);
                if (rowsAffected > 0)
                {
                    message = "Student details updated successfully.";
                    return true;
                }
                message = "Student not found or no changes were made.";
                return false;
            }
            catch (Exception ex)
            {
                message = $"An error occurred: {ex.Message}";
                return false;
            }
        }

        public bool DeleteStudent(int userId, out string message)
        {
            try
            {
                SqlParameter param = new SqlParameter("@UserID", userId);
                int rowsAffected = DatabaseHelper.ExecuteNonQuery("sp_DeleteStudent", param);
                if (rowsAffected > 0)
                {
                    message = "Student deleted successfully.";
                    return true;
                }
                message = "Student not found.";
                return false;
            }
            catch (Exception ex)
            {
                message = $"An error occurred: {ex.Message}";
                return false;
            }
        }
    }
}
