using System;
using System.Collections.Generic;
using Npgsql;
using InternManagementSystem.Models;

namespace InternManagementSystem.Data
{
    public class ProjectTaskRepository
    {
        private readonly DatabaseManager _db = DatabaseManager.Instance;

        // 0-id, 1-project_id, 2-project_title, 3-title, 4-description,
        // 5-status, 6-created_by_user_id, 7-created_at, 8-updated_at
        private const string BASE_Q = @"
            SELECT pt.id, pt.project_id, p.title AS project_title,
                   pt.title, pt.description, pt.status,
                   pt.created_by_user_id, pt.created_at, pt.updated_at
            FROM project_tasks pt
            JOIN projects p ON pt.project_id = p.id";

        public List<ProjectTask> GetByProjectId(int projectId)
        {
            var list = new List<ProjectTask>();
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(BASE_Q + " WHERE pt.project_id = @pid ORDER BY pt.created_at", conn))
            {
                cmd.Parameters.AddWithValue("@pid", projectId);
                using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public List<ProjectTask> GetByInternId(int internId)
        {
            var list = new List<ProjectTask>();
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(BASE_Q +
                " WHERE p.intern_id = @iid ORDER BY pt.status, pt.created_at", conn))
            {
                cmd.Parameters.AddWithValue("@iid", internId);
                using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public int Create(ProjectTask t)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                INSERT INTO project_tasks (project_id, title, description, status, created_by_user_id)
                VALUES (@pid, @ti, @de, @st, @uid) RETURNING id", conn))
            {
                cmd.Parameters.AddWithValue("@pid", t.ProjectId);
                cmd.Parameters.AddWithValue("@ti",  t.Title);
                cmd.Parameters.AddWithValue("@de",  string.IsNullOrEmpty(t.Description) ? (object)DBNull.Value : t.Description);
                cmd.Parameters.AddWithValue("@st",  t.Status ?? "Doing");
                cmd.Parameters.AddWithValue("@uid", (object)t.CreatedByUserId ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void UpdateStatus(int id, string status)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                UPDATE project_tasks SET status = @st, updated_at = CURRENT_TIMESTAMP WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@st", status);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand("DELETE FROM project_tasks WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static ProjectTask Map(NpgsqlDataReader r) => new ProjectTask
        {
            Id               = r.GetInt32(0),
            ProjectId        = r.GetInt32(1),
            ProjectTitle     = r.GetString(2),
            Title            = r.GetString(3),
            Description      = r.IsDBNull(4) ? "" : r.GetString(4),
            Status           = r.GetString(5),
            CreatedByUserId  = r.IsDBNull(6) ? (int?)null : r.GetInt32(6),
            CreatedAt        = r.GetDateTime(7),
            UpdatedAt        = r.GetDateTime(8)
        };
    }
}
