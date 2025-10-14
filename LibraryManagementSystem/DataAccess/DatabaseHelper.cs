using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

// The namespace MUST match the folder structure for consistency.
namespace LibraryManagementSystem.DataAccess
{
    /// <summary>
    /// A static class to handle all database connections and operations.
    /// This centralizes the data access logic.
    /// </summary>
    public static class DatabaseHelper
    {
        // Get the connection string from the App.config file.
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["LibraryDB"].ConnectionString;

        /// <summary>
        /// Executes a stored procedure that does not return any data (e.g., INSERT, UPDATE, DELETE).
        /// </summary>
        /// <param name="procedureName">The name of the stored procedure.</param>
        /// <param name="parameters">An array of SQL parameters.</param>
        /// <returns>The number of rows affected by the command.</returns>
        public static int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    connection.Open();
                    // Return the number of rows affected.
                    return command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Executes a stored procedure and returns the result as a DataTable.
        /// </summary>
        /// <param name="procedureName">The name of the stored procedure.</param>
        /// <param name="parameters">An array of SQL parameters.</param>
        /// <returns>A DataTable containing the results of the query.</returns>
        public static DataTable ExecuteQuery(string procedureName, params SqlParameter[] parameters)
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    connection.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            return dataTable;
        }
    }
}

