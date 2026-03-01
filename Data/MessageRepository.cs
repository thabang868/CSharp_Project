using System;
using System.Collections.Generic;
using Npgsql;
using InternManagementSystem.Models;

namespace InternManagementSystem.Data
{
    public class MessageRepository
    {
        private readonly DatabaseManager _db = DatabaseManager.Instance;

        // Column order: 0-id, 1-sender_user_id, 2-sender_name, 3-sender_email,
        //               4-subject, 5-body, 6-is_read, 7-parent_id, 8-created_at,
        //               9-recipient_user_id, 10-recipient_name, 11-recipient_email,
        //               12-recipient_type
        private const string BASE_Q = @"
            SELECT m.id, m.sender_user_id,
                   COALESCE(su.username, 'System') AS sender_name,
                   COALESCE(su.email,    '')        AS sender_email,
                   m.subject, m.body, m.is_read, m.parent_id, m.created_at,
                   m.recipient_user_id,
                   COALESCE(ru.username, '') AS recipient_name,
                   COALESCE(ru.email,    '') AS recipient_email,
                   COALESCE(m.recipient_type, '') AS recipient_type
            FROM messages m
            LEFT JOIN users su ON m.sender_user_id    = su.id
            LEFT JOIN users ru ON m.recipient_user_id = ru.id";

        // ── Conversation API ─────────────────────────────────────────────────

        /// <summary>
        /// Returns one entry per conversation partner for the given user.
        /// Includes direct messages and notifications (all messages with both
        /// sender_user_id and recipient_user_id set). Ordered by most-recent first.
        /// </summary>
        public List<Conversation> GetConversations(int userId)
        {
            var list = new List<Conversation>();
            var sql = @"
                WITH msgs AS (
                    SELECT
                        CASE WHEN m.sender_user_id = @uid
                             THEN m.recipient_user_id
                             ELSE m.sender_user_id
                        END AS partner_id,
                        m.subject, m.body, m.created_at
                    FROM messages m
                    WHERE (m.sender_user_id = @uid OR m.recipient_user_id = @uid)
                      AND m.sender_user_id    IS NOT NULL
                      AND m.recipient_user_id IS NOT NULL
                ),
                latest AS (
                    SELECT DISTINCT ON (partner_id)
                        partner_id,
                        subject      AS last_subject,
                        body         AS last_body,
                        created_at   AS last_at
                    FROM msgs
                    ORDER BY partner_id, created_at DESC
                ),
                unread AS (
                    SELECT sender_user_id AS partner_id,
                           COUNT(*)::INTEGER AS cnt
                    FROM messages
                    WHERE recipient_user_id = @uid
                      AND is_read = FALSE
                      AND sender_user_id IS NOT NULL
                    GROUP BY sender_user_id
                )
                SELECT l.partner_id,
                       COALESCE(u.username, 'Unknown'),
                       COALESCE(u.email,    ''),
                       COALESCE(u.role,     ''),
                       l.last_subject,
                       l.last_body,
                       l.last_at,
                       COALESCE(ur.cnt, 0) AS unread_count
                FROM   latest l
                LEFT JOIN users  u  ON u.id          = l.partner_id
                LEFT JOIN unread ur ON ur.partner_id = l.partner_id
                ORDER BY l.last_at DESC";

            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Conversation
                        {
                            OtherUserId = r.GetInt32(0),
                            OtherName   = r.GetString(1),
                            OtherEmail  = r.GetString(2),
                            OtherRole   = r.GetString(3),
                            LastSubject = r.GetString(4),
                            LastBody    = r.GetString(5),
                            LastAt      = r.GetDateTime(6),
                            UnreadCount = r.GetInt32(7)
                        });
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Returns all messages exchanged between two specific users (both directions),
        /// ordered chronologically ascending (oldest first).
        /// </summary>
        public List<Message> GetThread(int userId, int otherUserId)
        {
            var list = new List<Message>();
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_Q + @"
                WHERE ((m.sender_user_id = @uid AND m.recipient_user_id = @oid)
                    OR (m.sender_user_id = @oid AND m.recipient_user_id = @uid))
                  AND m.sender_user_id    IS NOT NULL
                  AND m.recipient_user_id IS NOT NULL
                ORDER BY m.created_at ASC", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@oid", otherUserId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        /// <summary>Sends a direct private message from sender to a specific recipient.</summary>
        public int SendDirect(int senderUserId, string subject, string body, int recipientUserId)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                INSERT INTO messages (sender_user_id, subject, body, recipient_user_id)
                VALUES (@sid, @sub, @bod, @rid) RETURNING id", conn))
            {
                cmd.Parameters.AddWithValue("@sid", senderUserId);
                cmd.Parameters.AddWithValue("@sub", string.IsNullOrEmpty(subject) ? "Message" : subject);
                cmd.Parameters.AddWithValue("@bod", body);
                cmd.Parameters.AddWithValue("@rid", recipientUserId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Marks all messages sent by otherUserId to currentUserId as read.</summary>
        public void MarkConversationRead(int currentUserId, int otherUserId)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                UPDATE messages SET is_read = TRUE
                WHERE sender_user_id = @oid AND recipient_user_id = @uid", conn))
            {
                cmd.Parameters.AddWithValue("@oid", otherUserId);
                cmd.Parameters.AddWithValue("@uid", currentUserId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Returns total unread direct-message count for the given user.</summary>
        public int GetUnreadCountForUser(int userId)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                SELECT COUNT(*) FROM messages
                WHERE recipient_user_id = @uid
                  AND is_read = FALSE
                  AND sender_user_id IS NOT NULL", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// Returns the list of users that the current user is allowed to message.
        /// Candidates see managers/admins; managers/admins see candidates.
        /// </summary>
        public List<User> GetUsersForMessaging(int currentUserId, string currentRole)
        {
            var list = new List<User>();
            string roleFilter = string.Equals(currentRole, "Candidate",
                StringComparison.OrdinalIgnoreCase)
                    ? "role IN ('Manager', 'Admin')"
                    : "role = 'Candidate'";

            var sql = $@"
                SELECT id, username, email, role FROM users
                WHERE is_active = TRUE
                  AND id != @uid
                  AND {roleFilter}
                  AND COALESCE(approval_status, 'Approved') = 'Approved'
                ORDER BY role, username";

            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@uid", currentUserId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(new User
                        {
                            Id       = r.GetInt32(0),
                            Username = r.GetString(1),
                            Email    = r.GetString(2),
                            Role     = r.GetString(3)
                        });
                }
            }
            return list;
        }

        // ── Legacy / broadcast API ───────────────────────────────────────────

        /// <summary>All messages sent by users with Candidate role.</summary>
        public List<Message> GetCandidateMessages()
        {
            var list = new List<Message>();
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                BASE_Q + " WHERE su.role = 'Candidate' ORDER BY m.created_at DESC", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) list.Add(Map(r));
            return list;
        }

        /// <summary>Messages sent by a specific user.</summary>
        public List<Message> GetSentBy(int senderUserId)
        {
            var list = new List<Message>();
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                BASE_Q + " WHERE m.sender_user_id = @sid ORDER BY m.created_at DESC", conn))
            {
                cmd.Parameters.AddWithValue("@sid", senderUserId);
                using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        /// <summary>Unread message count from candidates (dashboard banner).</summary>
        public int GetUnreadCandidateCount()
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                SELECT COUNT(*) FROM messages m
                JOIN users u ON m.sender_user_id = u.id
                WHERE u.role = 'Candidate' AND m.is_read = FALSE", conn))
                return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public Message GetById(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(BASE_Q + " WHERE m.id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var r = cmd.ExecuteReader()) return r.Read() ? Map(r) : null;
            }
        }

        public int Send(int senderUserId, string subject, string body, int? parentId = null)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                INSERT INTO messages (sender_user_id, subject, body, parent_id)
                VALUES (@sid, @sub, @bod, @pid) RETURNING id", conn))
            {
                cmd.Parameters.AddWithValue("@sid", senderUserId);
                cmd.Parameters.AddWithValue("@sub", subject ?? "Message");
                cmd.Parameters.AddWithValue("@bod", body);
                cmd.Parameters.AddWithValue("@pid", (object)parentId ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void MarkRead(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "UPDATE messages SET is_read = TRUE WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Sends a broadcast message from admin to a list of recipient user IDs.
        /// Each recipient gets their own row for individual read-tracking.
        /// </summary>
        public int SendBroadcast(int senderUserId, string subject, string body,
                                  List<int> recipientIds,
                                  string recipientType = "Broadcast",
                                  string priority      = "Normal")
        {
            int sent = 0;
            foreach (int recipId in recipientIds)
            {
                using (var conn = _db.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    INSERT INTO messages
                        (sender_user_id, subject, body, recipient_user_id, recipient_type, priority_level)
                    VALUES (@sid, @sub, @bod, @recip, @rtype, @prio)
                    RETURNING id", conn))
                {
                    cmd.Parameters.AddWithValue("@sid",   senderUserId);
                    cmd.Parameters.AddWithValue("@sub",   subject ?? "Announcement");
                    cmd.Parameters.AddWithValue("@bod",   body);
                    cmd.Parameters.AddWithValue("@recip", recipId);
                    cmd.Parameters.AddWithValue("@rtype", recipientType);
                    cmd.Parameters.AddWithValue("@prio",  priority ?? "Normal");
                    cmd.ExecuteScalar();
                    sent++;
                }
            }
            return sent;
        }

        /// <summary>Returns broadcast/notification messages received by a specific user.</summary>
        public List<Message> GetBroadcastsForUser(int userId)
        {
            var list = new List<Message>();
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(BASE_Q +
                " WHERE m.recipient_user_id = @uid AND COALESCE(m.recipient_type,'') != ''" +
                " ORDER BY m.created_at DESC", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        private static Message Map(NpgsqlDataReader r) => new Message
        {
            Id              = r.GetInt32(0),
            SenderUserId    = r.IsDBNull(1)  ? (int?)null : r.GetInt32(1),
            SenderName      = r.GetString(2),
            SenderEmail     = r.GetString(3),
            Subject         = r.GetString(4),
            Body            = r.GetString(5),
            IsRead          = r.GetBoolean(6),
            ParentId        = r.IsDBNull(7)  ? (int?)null : r.GetInt32(7),
            CreatedAt       = r.GetDateTime(8),
            RecipientUserId = r.IsDBNull(9)  ? (int?)null : r.GetInt32(9),
            RecipientName   = r.GetString(10),
            RecipientEmail  = r.GetString(11),
            RecipientType   = r.GetString(12)
        };
    }
}
