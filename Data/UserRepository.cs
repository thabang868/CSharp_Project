using System;
using System.Collections.Generic;
using Npgsql;
using NpgsqlTypes;
using InternManagementSystem.Models;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.Data
{
    public class UserRepository
    {
        private readonly DatabaseManager _db = DatabaseManager.Instance;

        // Column order: 0-id,1-username,2-password_hash,3-password_salt,4-email,5-role,
        //              6-created_at,7-last_login,8-is_active,9-access_level,
        //              10-email_verified,11-approval_status,12-approved_by,13-approved_at,14-rejection_reason
        private const string SELECT_COLS =
            "id, username, password_hash, password_salt, email, role, created_at, last_login, is_active, access_level," +
            " COALESCE(email_verified, FALSE) AS email_verified," +
            " COALESCE(approval_status, 'Approved') AS approval_status," +
            " approved_by, approved_at, rejection_reason";

        public User GetByUsername(string username)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                $"SELECT {SELECT_COLS} FROM users WHERE username = @u AND is_active = TRUE", conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? MapUser(r) : null;
            }
        }

        /// <summary>
        /// Returns true if a user record with this username already exists,
        /// regardless of whether the account is active or inactive.
        /// Use this before creating a new account to avoid duplicate key errors.
        /// </summary>
        public bool UsernameExists(string username)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "SELECT COUNT(*) FROM users WHERE LOWER(username) = LOWER(@u)", conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public User GetById(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                $"SELECT {SELECT_COLS} FROM users WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? MapUser(r) : null;
            }
        }

        public List<User> GetAll()
        {
            var list = new List<User>();
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                $"SELECT {SELECT_COLS} FROM users ORDER BY username", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) list.Add(MapUser(r));
            }
            return list;
        }

        public int Create(User user, string plainPassword)
        {
            var (hash, salt) = PasswordHelper.HashPassword(plainPassword);
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                INSERT INTO users (username, password_hash, password_salt, email, role, access_level, is_active)
                VALUES (@u, @h, @s, @e, @r, @al, @a) RETURNING id", conn))
            {
                cmd.Parameters.AddWithValue("@u",  user.Username);
                cmd.Parameters.AddWithValue("@h",  hash);
                cmd.Parameters.AddWithValue("@s",  salt);
                cmd.Parameters.AddWithValue("@e",  user.Email);
                cmd.Parameters.AddWithValue("@r",  user.Role);
                cmd.Parameters.AddWithValue("@al", user.AccessLevel ?? "ReadOnly");
                cmd.Parameters.AddWithValue("@a",  user.IsActive);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void UpdateAccessLevel(int userId, string accessLevel)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "UPDATE users SET access_level = @al WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@al", accessLevel);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateLastLogin(int userId)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "UPDATE users SET last_login = CURRENT_TIMESTAMP WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateUsername(int userId, string newUsername)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "UPDATE users SET username = @u WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@u",  newUsername);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePassword(int userId, string newPassword)
        {
            var (hash, salt) = PasswordHelper.HashPassword(newPassword);
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "UPDATE users SET password_hash = @h, password_salt = @s WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@h",  hash);
                cmd.Parameters.AddWithValue("@s",  salt);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void SetActive(int userId, bool isActive)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "UPDATE users SET is_active = @a WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@a",  isActive);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void LogActivity(int? userId, string action, string details = null)
        {
            try
            {
                using (var conn = _db.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "INSERT INTO activity_log (user_id, action, details) VALUES (@uid, @a, @d)", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId.HasValue ? (object)userId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@a", action);
                    cmd.Parameters.AddWithValue("@d", details != null ? (object)details : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { /* Log failures must never crash the application */ }
        }

        public List<(string Action, string Details, DateTime CreatedAt)> GetRecentActivity(int limit = 10)
        {
            var list = new List<(string, string, DateTime)>();
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "SELECT action, details, created_at FROM activity_log ORDER BY created_at DESC LIMIT @lim", conn))
            {
                cmd.Parameters.AddWithValue("@lim", limit);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add((r.GetString(0), r.IsDBNull(1) ? "" : r.GetString(1), r.GetDateTime(2)));
                }
            }
            return list;
        }

        // ── Approval workflow ─────────────────────────────────────────────────

        /// <summary>
        /// Returns accounts where email is verified but not yet admin-approved (approval_status='Pending').
        /// </summary>
        public List<User> GetPendingApprovals()
        {
            var list = new List<User>();
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                $"SELECT {SELECT_COLS} FROM users WHERE COALESCE(approval_status,'Approved')='Pending' ORDER BY created_at", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) list.Add(MapUser(r));
            return list;
        }

        /// <summary>Returns total pending count for badge display.</summary>
        public int GetPendingCount() =>
            Convert.ToInt32(ExecScalar("SELECT COUNT(*) FROM users WHERE COALESCE(approval_status,'Approved')='Pending'"));

        public void ApproveUser(int userId, int approvedByUserId)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                UPDATE users SET is_active=TRUE, approval_status='Approved',
                    approved_by=@ab, approved_at=CURRENT_TIMESTAMP WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@ab",  approvedByUserId);
                cmd.Parameters.AddWithValue("@id",  userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void RejectUser(int userId, string reason)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                UPDATE users SET is_active=FALSE, approval_status='Rejected',
                    rejection_reason=@r WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@r",  string.IsNullOrWhiteSpace(reason) ? (object)DBNull.Value : reason);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void RequestCorrection(int userId, string reason)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                UPDATE users SET approval_status='Correction', rejection_reason=@r WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@r",  string.IsNullOrWhiteSpace(reason) ? (object)DBNull.Value : reason);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void SetApprovalStatus(int userId, string status)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "UPDATE users SET approval_status=@st WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@st", status);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        // ── Audit log ─────────────────────────────────────────────────────────

        public List<(string Username, string Action, string Details, DateTime CreatedAt)>
            GetAuditLog(int limit = 200, string search = null, DateTime? from = null, DateTime? to = null)
        {
            var list = new List<(string, string, string, DateTime)>();
            string sql = @"
                SELECT COALESCE(u.username,'System') AS username, al.action, COALESCE(al.details,'') AS details, al.created_at
                FROM activity_log al LEFT JOIN users u ON al.user_id = u.id
                WHERE (@s IS NULL OR al.action ILIKE @s OR al.details ILIKE @s OR u.username ILIKE @s)
                  AND (@from IS NULL OR al.created_at >= @from)
                  AND (@to   IS NULL OR al.created_at <= @to)
                ORDER BY al.created_at DESC LIMIT @lim";
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(sql, conn))
            {
                // Explicit types required — Npgsql cannot infer type from DBNull.Value alone (error 42P08)
                var pS = new NpgsqlParameter("@s", NpgsqlDbType.Text);
                pS.Value = string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : $"%{search}%";
                cmd.Parameters.Add(pS);

                var pFrom = new NpgsqlParameter("@from", NpgsqlDbType.Timestamp);
                pFrom.Value = from.HasValue ? (object)from.Value : DBNull.Value;
                cmd.Parameters.Add(pFrom);

                var pTo = new NpgsqlParameter("@to", NpgsqlDbType.Timestamp);
                pTo.Value = to.HasValue ? (object)to.Value.AddDays(1) : DBNull.Value;
                cmd.Parameters.Add(pTo);

                cmd.Parameters.AddWithValue("@lim", limit);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add((r.GetString(0), r.GetString(1), r.GetString(2), r.GetDateTime(3)));
            }
            return list;
        }

        // ── Broadcast helper ──────────────────────────────────────────────────

        /// <summary>Returns user IDs for all accounts of a given role (active only).</summary>
        public List<int> GetUserIdsByRole(string role)
        {
            var ids = new List<int>();
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(
                "SELECT id FROM users WHERE LOWER(role)=LOWER(@r) AND is_active=TRUE", conn))
            {
                cmd.Parameters.AddWithValue("@r", role);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ids.Add(r.GetInt32(0));
            }
            return ids;
        }

        public List<int> GetUserIdsByDept(int deptId)
        {
            var ids = new List<int>();
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                SELECT u.id FROM users u
                JOIN interns i ON i.user_id = u.id
                WHERE i.department_id = @did AND u.is_active = TRUE
                UNION
                SELECT u2.id FROM users u2
                JOIN staff s ON s.user_id = u2.id
                WHERE s.department_id = @did AND u2.is_active = TRUE", conn))
            {
                cmd.Parameters.AddWithValue("@did", deptId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ids.Add(r.GetInt32(0));
            }
            return ids;
        }

        // ── Risk / flag analytics ─────────────────────────────────────────────

        /// <summary>
        /// Returns candidates with recent Red-flag projects, grouped with flag counts.
        /// </summary>
        public List<(string InternName, string ProjectTitle, int RedCount, DateTime? LastFlagged)>
            GetRedFlagRisks(int days = 14)
        {
            var list = new List<(string, string, int, DateTime?)>();
            string sql = @"
                SELECT i.first_name || ' ' || i.last_name AS intern_name,
                       p.title,
                       COUNT(*)        AS red_count,
                       MAX(p.updated_at) AS last_flagged
                FROM projects p
                JOIN interns i ON p.intern_id = i.id
                WHERE p.priority_flag = 'Red'
                  AND p.updated_at >= CURRENT_TIMESTAMP - INTERVAL '@d days'
                GROUP BY i.id, p.title
                ORDER BY red_count DESC, last_flagged DESC";
            // Npgsql doesn't allow @d in INTERVAL — build the SQL inline:
            sql = sql.Replace("@d days", $"{days} days");
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(sql, conn))
            using (var r    = cmd.ExecuteReader())
                while (r.Read())
                    list.Add((r.GetString(0), r.GetString(1), r.GetInt32(2),
                              r.IsDBNull(3) ? (DateTime?)null : r.GetDateTime(3)));
            return list;
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private object ExecScalar(string sql)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(sql, conn))
                return cmd.ExecuteScalar();
        }

        private static User MapUser(NpgsqlDataReader r) => new User
        {
            Id              = r.GetInt32(0),
            Username        = r.GetString(1),
            PasswordHash    = r.GetString(2),
            // col 3 = password_salt (not stored in model)
            Email           = r.GetString(4),
            Role            = r.GetString(5),
            CreatedAt       = r.GetDateTime(6),
            LastLogin       = r.IsDBNull(7)  ? (DateTime?)null : r.GetDateTime(7),
            IsActive        = r.GetBoolean(8),
            AccessLevel     = r.IsDBNull(9)  ? "ReadOnly"  : r.GetString(9),
            EmailVerified   = r.IsDBNull(10) ? false        : r.GetBoolean(10),
            ApprovalStatus  = r.IsDBNull(11) ? "Approved"  : r.GetString(11),
            ApprovedBy      = r.IsDBNull(12) ? (int?)null  : r.GetInt32(12),
            ApprovedAt      = r.IsDBNull(13) ? (DateTime?)null : r.GetDateTime(13),
            RejectionReason = r.IsDBNull(14) ? null        : r.GetString(14)
        };
    }
}
