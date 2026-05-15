using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;

namespace bookrent.Models
{
    // ── Model ────────────────────────────────────────────────────────────────
    public class SystemUser
    {
        public int    UserId       { get; set; }
        public string Username     { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string FullName     { get; set; } = "";
        public string Email        { get; set; } = "";
        public string Phone        { get; set; } = "";
        public string Role         { get; set; } = "staff";
        public bool   IsActive     { get; set; } = true;
        public DateTime CreatedAt  { get; set; }
        public DateTime UpdatedAt  { get; set; }

        public string StatusLabel => IsActive ? "Active" : "Inactive";
    }

    // ── Repository ───────────────────────────────────────────────────────────
    public static class UserRepository
    {
        // ── Hash helper (SHA-256 hex) ────────────────────────────────
        public static string HashPassword(string plain)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plain));
            var sb = new StringBuilder();
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        // ── Authenticate ─────────────────────────────────────────────
        public static SystemUser? Authenticate(string username, string password)
        {
            string hash = HashPassword(password);
            using var conn = DatabaseConnection.Instance.GetConnection();
            const string sql =
                "SELECT * FROM system_users " +
                "WHERE username = @u AND password = @p AND status = 1";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", hash);
            using var rdr = cmd.ExecuteReader();
            return rdr.Read() ? Map(rdr) : null;
        }

        // ── Get all (with optional search) ───────────────────────────
        public static List<SystemUser> GetAll(string search = "")
        {
            var list = new List<SystemUser>();
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql =
                "SELECT * FROM system_users WHERE 1=1 " +
                (string.IsNullOrWhiteSpace(search)
                    ? ""
                    : "AND (username LIKE @s OR full_name LIKE @s OR email LIKE @s OR role LIKE @s) ") +
                "ORDER BY user_id";
            using var cmd = new MySqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        // ── Get by ID ────────────────────────────────────────────────
        public static SystemUser? GetById(int id)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd  = new MySqlCommand(
                "SELECT * FROM system_users WHERE user_id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var rdr = cmd.ExecuteReader();
            return rdr.Read() ? Map(rdr) : null;
        }

        // ── Insert ───────────────────────────────────────────────────
        public static void Add(SystemUser u)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            const string sql =
                "INSERT INTO system_users " +
                "(username, password, full_name, email, phone, role, status) " +
                "VALUES (@u, @p, @fn, @e, @ph, @r, @s)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u",  u.Username);
            cmd.Parameters.AddWithValue("@p",  u.PasswordHash);
            cmd.Parameters.AddWithValue("@fn", u.FullName);
            cmd.Parameters.AddWithValue("@e",  u.Email);
            cmd.Parameters.AddWithValue("@ph", u.Phone);
            cmd.Parameters.AddWithValue("@r",  u.Role);
            cmd.Parameters.AddWithValue("@s",  u.IsActive ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        // ── Update profile (no password change) ──────────────────────
        public static void UpdateProfile(SystemUser u)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            const string sql =
                "UPDATE system_users SET " +
                "full_name=@fn, email=@e, phone=@ph, role=@r " +
                "WHERE user_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fn",  u.FullName);
            cmd.Parameters.AddWithValue("@e",   u.Email);
            cmd.Parameters.AddWithValue("@ph",  u.Phone);
            cmd.Parameters.AddWithValue("@r",   u.Role);
            cmd.Parameters.AddWithValue("@id",  u.UserId);
            cmd.ExecuteNonQuery();
        }

        // ── Change password ──────────────────────────────────────────
        public static void UpdatePassword(int userId, string newPlain)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd  = new MySqlCommand(
                "UPDATE system_users SET password=@p WHERE user_id=@id", conn);
            cmd.Parameters.AddWithValue("@p",  HashPassword(newPlain));
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        // ── Toggle active / inactive ─────────────────────────────────
        public static void SetStatus(int userId, bool active)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd  = new MySqlCommand(
                "UPDATE system_users SET status=@s WHERE user_id=@id", conn);
            cmd.Parameters.AddWithValue("@s",  active ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        // ── Delete ───────────────────────────────────────────────────
        public static void Delete(int userId)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd  = new MySqlCommand(
                "DELETE FROM system_users WHERE user_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        // ── Check username / email uniqueness ─────────────────────────
        public static bool UsernameExists(string username, int excludeId = 0)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd  = new MySqlCommand(
                "SELECT COUNT(*) FROM system_users WHERE username=@u AND user_id<>@id", conn);
            cmd.Parameters.AddWithValue("@u",  username);
            cmd.Parameters.AddWithValue("@id", excludeId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public static bool EmailExists(string email, int excludeId = 0)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd  = new MySqlCommand(
                "SELECT COUNT(*) FROM system_users WHERE email=@e AND user_id<>@id", conn);
            cmd.Parameters.AddWithValue("@e",  email);
            cmd.Parameters.AddWithValue("@id", excludeId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // ── Password recovery: find by email ─────────────────────────
        public static SystemUser? FindByEmail(string email)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd  = new MySqlCommand(
                "SELECT * FROM system_users WHERE email=@e", conn);
            cmd.Parameters.AddWithValue("@e", email);
            using var rdr = cmd.ExecuteReader();
            return rdr.Read() ? Map(rdr) : null;
        }

        // ── Private mapper ───────────────────────────────────────────
        private static SystemUser Map(MySqlDataReader r) => new SystemUser
        {
            UserId       = r.GetInt32("user_id"),
            Username     = r.GetString("username"),
            PasswordHash = r.GetString("password"),
            FullName     = r.IsDBNull(r.GetOrdinal("full_name"))  ? "" : r.GetString("full_name"),
            Email        = r.IsDBNull(r.GetOrdinal("email"))      ? "" : r.GetString("email"),
            Phone        = r.IsDBNull(r.GetOrdinal("phone"))      ? "" : r.GetString("phone"),
            Role         = r.GetString("role"),
            IsActive     = r.GetInt32("status") == 1,
            CreatedAt    = r.GetDateTime("created_at"),
            UpdatedAt    = r.GetDateTime("updated_at")
        };
    }
}