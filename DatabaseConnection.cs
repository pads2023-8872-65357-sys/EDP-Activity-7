using System;
using MySql.Data.MySqlClient;

namespace bookrent
{
    /// <summary>
    /// Public singleton-style helper for MySQL connections.

    public class DatabaseConnection
    {
       
        private const string Server = "localhost";        
        private const string Port = "3307";               
        private const string Database = "bookrentaldb";
        private const string User = "root";
        private const string Password = "";             

        private static readonly string ConnectionString =
            $"Server={Server};Port={Port};Database={Database};" +
            $"Uid={User};Pwd={Password};CharSet=utf8mb4;";

        // ── Singleton instance ───────────────────────────────────────
        private static DatabaseConnection? _instance;
        public static DatabaseConnection Instance =>
            _instance ??= new DatabaseConnection();

        private DatabaseConnection() { }

        public MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        // ── Convenience: test connectivity ──────────────────────────
        public bool TestConnection(out string errorMessage)
        {
            try
            {
                using var conn = GetConnection();
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}