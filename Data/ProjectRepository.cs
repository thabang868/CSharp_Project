using System;
using System.Collections.Generic;
using Npgsql;
using InternManagementSystem.Models;

namespace InternManagementSystem.Data
{
    public class ProjectRepository
    {
        private readonly DatabaseManager _db = DatabaseManager.Instance;

        // Column order: 0-id, 1-intern_id, 2-intern_name, 3-intern_dept,
        //               4-title, 5-description, 6-start_date, 7-due_date,
        //               8-status, 9-progress, 10-approved_by_staff_id,
        //               11-approved_by_name, 12-approved_at, 13-notes,
        //               14-created_at, 15-updated_at,
        //               16-process_type, 17-duration, 18-dept_id, 19-dept_name,
        //               20-priority_flag, 21-manager_id, 22-manager_name,
        //               23-approved_by_user_id
        private const string BASE_QUERY = @"
            SELECT p.id, p.intern_id,
                   (i.first_name || ' ' || i.last_name) AS intern_name,
                   COALESCE(d.name, '') AS intern_dept,
                   p.title, p.description, p.start_date, p.due_date,
                   p.status, p.progress,
                   p.approved_by_staff_id,
                   COALESCE((sa.first_name || ' ' || sa.last_name), ua.username, '') AS approved_by_name,
                   p.approved_at, p.notes, p.created_at, p.updated_at,
                   COALESCE(p.process_type, 'Agile') AS process_type,
                   COALESCE(p.duration, '') AS duration,
                   p.dept_id,
                   COALESCE(pd.name, '') AS dept_name,
                   COALESCE(p.priority_flag, '') AS priority_flag,
                   p.manager_id,
                   COALESCE((sm.first_name || ' ' || sm.last_name), '') AS manager_name,
                   p.approved_by_user_id
            FROM projects p
            JOIN interns i ON p.intern_id = i.id
            LEFT JOIN departments d   ON i.department_id = d.id
            LEFT JOIN staff      sa   ON p.approved_by_staff_id = sa.id
            LEFT JOIN users      ua   ON p.approved_by_user_id  = ua.id
            LEFT JOIN departments pd  ON p.dept_id = pd.id
            LEFT JOIN staff      sm   ON p.manager_id = sm.id";

        public List<Project> GetAll()
        {
            var list = new List<Project>();
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_QUERY + " ORDER BY p.due_date, i.last_name", conn))
            using (var r    = cmd.ExecuteReader())
            {
                while (r.Read()) list.Add(MapProject(r));
            }
            return list;
        }

        public List<Project> GetByInternId(int internId)
        {
            var list = new List<Project>();
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_QUERY + " WHERE p.intern_id = @iid ORDER BY p.due_date", conn))
            {
                cmd.Parameters.AddWithValue("@iid", internId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(MapProject(r));
            }
            return list;
        }

        public Project GetById(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_QUERY + " WHERE p.id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? MapProject(r) : null;
            }
        }

        public int Create(Project p)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                INSERT INTO projects
                    (intern_id, title, description, start_date, due_date,
                     status, progress, notes, process_type, duration, dept_id, priority_flag, manager_id)
                VALUES (@iid, @ti, @de, @sd, @dd, @st, @pr, @nt, @pt, @du, @did, @pf, @mid)
                RETURNING id", conn))
            {
                AddParams(cmd, p);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Project p)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                UPDATE projects SET
                    intern_id=@iid, title=@ti, description=@de, start_date=@sd,
                    due_date=@dd, status=@st, progress=@pr, notes=@nt,
                    process_type=@pt, duration=@du, dept_id=@did, priority_flag=@pf,
                    manager_id=@mid, updated_at=CURRENT_TIMESTAMP
                WHERE id = @id", conn))
            {
                AddParams(cmd, p);
                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void SetFlag(int projectId, string flag)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(
                "UPDATE projects SET priority_flag = @pf, updated_at = CURRENT_TIMESTAMP WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@pf", string.IsNullOrEmpty(flag) ? (object)DBNull.Value : flag);
                cmd.Parameters.AddWithValue("@id", projectId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <param name="staffId">Staff record ID — null when approved directly by Admin.</param>
        /// <param name="approverUserId">User account ID of the approver (always set).</param>
        public void Approve(int projectId, int? staffId, int approverUserId)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                UPDATE projects SET
                    approved_by_staff_id = @sid,
                    approved_by_user_id  = @uid,
                    approved_at          = CURRENT_TIMESTAMP,
                    status               = 'Completed',
                    progress             = 100,
                    updated_at           = CURRENT_TIMESTAMP
                WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@sid", staffId.HasValue ? (object)staffId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@uid", approverUserId);
                cmd.Parameters.AddWithValue("@id",  projectId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand("DELETE FROM projects WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public int GetTotalCount(string status = null)
        {
            var sql = string.IsNullOrEmpty(status)
                ? "SELECT COUNT(*) FROM projects"
                : "SELECT COUNT(*) FROM projects WHERE status = @st";
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(sql, conn))
            {
                if (!string.IsNullOrEmpty(status)) cmd.Parameters.AddWithValue("@st", status);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static void AddParams(NpgsqlCommand cmd, Project p)
        {
            cmd.Parameters.AddWithValue("@iid", p.InternId);
            cmd.Parameters.AddWithValue("@ti",  p.Title);
            cmd.Parameters.AddWithValue("@de",  string.IsNullOrEmpty(p.Description) ? (object)DBNull.Value : p.Description);
            cmd.Parameters.AddWithValue("@sd",  p.StartDate.HasValue ? (object)p.StartDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@dd",  p.DueDate.HasValue   ? (object)p.DueDate.Value.Date   : DBNull.Value);
            cmd.Parameters.AddWithValue("@st",  p.Status ?? "In Progress");
            cmd.Parameters.AddWithValue("@pr",  Math.Max(0, Math.Min(100, p.Progress)));
            cmd.Parameters.AddWithValue("@nt",  string.IsNullOrEmpty(p.Notes) ? (object)DBNull.Value : p.Notes);
            cmd.Parameters.AddWithValue("@pt",  string.IsNullOrEmpty(p.ProcessType) ? "Agile" : p.ProcessType);
            cmd.Parameters.AddWithValue("@du",  string.IsNullOrEmpty(p.Duration) ? (object)DBNull.Value : p.Duration);
            cmd.Parameters.AddWithValue("@did", p.DeptId.HasValue && p.DeptId.Value > 0
                                                    ? (object)p.DeptId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@pf",  string.IsNullOrEmpty(p.PriorityFlag)
                                                    ? (object)DBNull.Value : p.PriorityFlag);
            cmd.Parameters.AddWithValue("@mid", p.ManagerId.HasValue && p.ManagerId.Value > 0
                                                    ? (object)p.ManagerId.Value : DBNull.Value);
        }

        private static Project MapProject(NpgsqlDataReader r) => new Project
        {
            Id                = r.GetInt32(0),
            InternId          = r.GetInt32(1),
            InternName        = r.GetString(2),
            InternDept        = r.GetString(3),
            Title             = r.GetString(4),
            Description       = r.IsDBNull(5)  ? "" : r.GetString(5),
            StartDate         = r.IsDBNull(6)  ? (DateTime?)null : r.GetDateTime(6),
            DueDate           = r.IsDBNull(7)  ? (DateTime?)null : r.GetDateTime(7),
            Status            = r.GetString(8),
            Progress          = r.GetInt32(9),
            ApprovedByStaffId = r.IsDBNull(10) ? (int?)null : r.GetInt32(10),
            ApprovedByName    = r.GetString(11),
            ApprovedAt        = r.IsDBNull(12) ? (DateTime?)null : r.GetDateTime(12),
            Notes             = r.IsDBNull(13) ? "" : r.GetString(13),
            CreatedAt         = r.GetDateTime(14),
            UpdatedAt         = r.GetDateTime(15),
            ProcessType       = r.GetString(16),
            Duration          = r.GetString(17),
            DeptId            = r.IsDBNull(18) ? (int?)null : r.GetInt32(18),
            DeptName          = r.GetString(19),
            PriorityFlag      = r.IsDBNull(20) || r.GetString(20) == "" ? null : r.GetString(20),
            ManagerId         = r.IsDBNull(21) ? (int?)null : r.GetInt32(21),
            ManagerName       = r.IsDBNull(22) ? "" : r.GetString(22),
            ApprovedByUserId  = r.IsDBNull(23) ? (int?)null : r.GetInt32(23)
        };
    }
}
