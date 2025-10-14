using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryManagementSystem.DataAccess;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class BookController
    {
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();
            // Use the corrected stored procedure name if it was changed
            DataTable dataTable = DatabaseHelper.ExecuteQuery("sp_GetAllBooks");

            foreach (DataRow row in dataTable.Rows)
            {
                books.Add(new Book
                {
                    BookID = Convert.ToInt32(row["BookID"]),
                    Title = row["Title"].ToString(),
                    Author = row["Author"].ToString(),
                    ISBN = row["ISBN"].ToString(),
                    PublishedDate = Convert.ToDateTime(row["PublishedDate"]),
                    Genre = row["Genre"].ToString(),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    AvailableQuantity = Convert.ToInt32(row["AvailableQuantity"])
                });
            }
            return books;
        }

        public bool AddBook(string title, string author, string isbn, DateTime publishedDate, string genre, int quantity, out string message)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(genre))
            {
                message = "Title, Author, and Genre cannot be empty.";
                return false;
            }
            if (quantity <= 0)
            {
                message = "Quantity must be a positive number.";
                return false;
            }

            SqlParameter[] parameters =
            {
                new SqlParameter("@Title", title),
                new SqlParameter("@Author", author),
                new SqlParameter("@ISBN", isbn),
                new SqlParameter("@PublishedDate", publishedDate),
                new SqlParameter("@Genre", genre),
                new SqlParameter("@Quantity", quantity)
            };

            try
            {
                DatabaseHelper.ExecuteNonQuery("sp_AddBook", parameters);
                message = "Book added successfully.";
                return true;
            }
            catch (Exception ex)
            {
                message = $"An error occurred: {ex.Message}";
                return false;
            }
        }

        public bool UpdateBook(int bookId, string title, string author, string isbn, DateTime publishedDate, string genre, int quantity, int availableQuantity, out string message)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            {
                message = "Title and Author cannot be empty.";
                return false;
            }
            if (availableQuantity > quantity)
            {
                message = "Available quantity cannot be greater than the total quantity.";
                return false;
            }

            SqlParameter[] parameters =
            {
                new SqlParameter("@BookID", bookId),
                new SqlParameter("@Title", title),
                new SqlParameter("@Author", author),
                new SqlParameter("@ISBN", isbn),
                new SqlParameter("@PublishedDate", publishedDate),
                new SqlParameter("@Genre", genre),
                new SqlParameter("@Quantity", quantity),
                new SqlParameter("@AvailableQuantity", availableQuantity)
            };

            try
            {
                int rowsAffected = DatabaseHelper.ExecuteNonQuery("sp_UpdateBook", parameters);
                if (rowsAffected > 0)
                {
                    message = "Book updated successfully.";
                    return true;
                }
                message = "Book not found or no changes were made.";
                return false;
            }
            catch (Exception ex)
            {
                message = $"An error occurred: {ex.Message}";
                return false;
            }
        }

        public bool DeleteBook(int bookId, out string message)
        {
            try
            {
                SqlParameter param = new SqlParameter("@BookID", bookId);
                int rowsAffected = DatabaseHelper.ExecuteNonQuery("sp_DeleteBook", param);
                if (rowsAffected > 0)
                {
                    message = "Book deleted successfully.";
                    return true;
                }
                message = "Book not found.";
                return false;
            }
            catch (SqlException ex) when (ex.Number == 547) // Foreign key constraint violation
            {
                message = "Cannot delete this book because it is currently part of a borrowing record. Please ensure all copies are returned first.";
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

