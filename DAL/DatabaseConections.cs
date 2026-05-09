using System;
using System.Data.SqlClient;

namespace EmployeeMNM.DAL
{
    /// <summary>
    /// Singleton Pattern - Ensures only one database connection instance exists.
    /// Thread-safe implementation using double-checked locking.
    /// </summary>
    public sealed class DatabaseConnection
    {
        // ── Singleton fields ──────────────────────────────────────────────────
        private static DatabaseConnection _instance;
        private static readonly object _lock = new object();

        // ── Connection string (update server name as needed) ──────────────────
        private const string ConnectionString =
            "Server=KOEMLENG\\SQLEXPRESS01;Database=EmployeeManagementDB;Integrated Security=True;TrustServerCertificate=True;";

        // Private constructor prevents external instantiation
        private DatabaseConnection() { }

        /// <summary>
        /// Returns the single DatabaseConnection instance (thread-safe).
        /// </summary>
        public static DatabaseConnection Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new DatabaseConnection();
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Opens and returns a new SqlConnection using the shared connection string.
        /// Caller is responsible for closing/disposing the connection.
        /// </summary>
        public SqlConnection GetConnection()
        {
            try
            {
                SqlConnection connection = new SqlConnection(ConnectionString);
                connection.Open();
                return connection;
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database connection failed: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Tests whether a connection can be established.
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    return conn.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
