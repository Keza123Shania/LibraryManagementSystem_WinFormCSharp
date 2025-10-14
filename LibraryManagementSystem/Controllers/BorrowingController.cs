using System;
using System.Data;
using System.Data.SqlClient;
using LibraryManagementSystem.DataAccess;

namespace LibraryManagementSystem.Controllers
{
    public class BorrowingController
    {
        public bool IssueBook(int bookId, int userId, DateTime dueDate, out string message)
        {
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@BookID", bookId),
                    new SqlParameter("@UserID", userId),
                    new SqlParameter("@DueDate", dueDate)
                };
                DatabaseHelper.ExecuteNonQuery("sp_IssueBook", parameters);
                message = "Book issued successfully.";
                return true;
            }
            catch (SqlException ex)
            {
                // Catch the specific error message we sent from the stored procedure
                message = ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                message = $"An unexpected error occurred: {ex.Message}";
                return false;
            }
        }

        public DataTable GetAllActiveBorrows()
        {
            return DatabaseHelper.ExecuteQuery("sp_GetAllActiveBorrows");
        }

        public bool ReturnBook(int borrowId, out string message)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery("sp_ReturnBook", new SqlParameter("@BorrowID", borrowId));
                message = "Book returned successfully.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                message = $"An unexpected error occurred: {ex.Message}";
                return false;
            }
        }

        public DataTable GetStudentBorrowingHistory(int userId)
        {
            return DatabaseHelper.ExecuteQuery("sp_GetBorrowedBooksByStudent", new SqlParameter("@UserID", userId));
        }
    }
}

