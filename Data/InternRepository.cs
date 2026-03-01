using System;
using System.Collections.Generic;
using Npgsql;
using InternManagementSystem.Models;

namespace InternManagementSystem.Data
{
    public class InternRepository
    {
        private readonly DatabaseManager _db = DatabaseManager.Instance;

        // Column order: 0-id, 1-intern_number, 2-first_name, 3-last_name, 4-email, 5-phone,
        //               6-university, 7-field_of_study, 8-qualification, 9-division, 10-skills,
        //               11-department_id, 12-dept_name, 13-supervisor_id, 14-supervisor_name,
        //               15-start_date, 16-end_date, 17-status, 18-notes,
        //               19-created_at, 20-updated_at, 21-user_id
        private const string BASE_QUERY = @"
            SELECT i.id, i.intern_number, i.first_name, i.last_name, i.email, i.phone,
                   i.university, i.field_of_study, i.qualification, i.division, i.skills,
                   i.department_id, d.name AS dept_name,
                   i.supervisor_id, (s.first_name || ' ' || s.last_name) AS supervisor_name,
                   i.start_date, i.end_date, i.status, i.notes,
                   i.created_at, i.updated_at, i.user_id
            FROM interns i
            LEFT JOIN departments d ON i.department_id = d.id
            LEFT JOIN staff       s ON i.supervisor_id = s.id";

        public List<Intern> GetAll()
        {
            var list = new List<Intern>();
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_QUERY + " ORDER BY i.last_name, i.first_name", conn))
            using (var rdr  = cmd.ExecuteReader())
            {
                while (rdr.Read()) list.Add(MapIntern(rdr));
            }
            return list;
        }

        public List<Intern> Search(string keyword, int? departmentId, string status)
        {
            var list  = new List<Intern>();
            var where = " WHERE 1=1";
            if (!string.IsNullOrWhiteSpace(keyword))
                where += " AND (LOWER(i.first_name || ' ' || i.last_name) LIKE @kw " +
                         "OR LOWER(i.intern_number) LIKE @kw " +
                         "OR LOWER(i.email) LIKE @kw " +
                         "OR LOWER(COALESCE(i.university,'')) LIKE @kw " +
                         "OR LOWER(COALESCE(i.division,'')) LIKE @kw)";
            if (departmentId.HasValue)
                where += " AND i.department_id = @deptId";
            if (!string.IsNullOrWhiteSpace(status) && status != "All")
                where += " AND i.status = @st";

            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_QUERY + where + " ORDER BY i.last_name, i.first_name", conn))
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.ToLower()}%");
                if (departmentId.HasValue)
                    cmd.Parameters.AddWithValue("@deptId", departmentId.Value);
                if (!string.IsNullOrWhiteSpace(status) && status != "All")
                    cmd.Parameters.AddWithValue("@st", status);

                using (var rdr = cmd.ExecuteReader())
                    while (rdr.Read()) list.Add(MapIntern(rdr));
            }
            return list;
        }

        public Intern GetById(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_QUERY + " WHERE i.id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var rdr = cmd.ExecuteReader())
                    return rdr.Read() ? MapIntern(rdr) : null;
            }
        }

        public Intern GetByUserId(int userId)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_QUERY + " WHERE i.user_id = @uid LIMIT 1", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                using (var rdr = cmd.ExecuteReader())
                    return rdr.Read() ? MapIntern(rdr) : null;
            }
        }

        public int Create(Intern intern)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                INSERT INTO interns
                    (intern_number, first_name, last_name, email, phone,
                     university, field_of_study, qualification, division, skills,
                     department_id, supervisor_id, start_date, end_date, status, notes)
                VALUES
                    (@no, @fn, @ln, @em, @ph,
                     @uni, @fos, @qual, @div, @sk,
                     @did, @sid, @sd, @ed, @st, @nt)
                RETURNING id", conn))
            {
                AddInternParams(cmd, intern);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Intern intern)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                UPDATE interns SET
                    intern_number=@no, first_name=@fn, last_name=@ln, email=@em, phone=@ph,
                    university=@uni, field_of_study=@fos, qualification=@qual,
                    division=@div, skills=@sk,
                    department_id=@did, supervisor_id=@sid,
                    start_date=@sd, end_date=@ed, status=@st, notes=@nt,
                    updated_at=CURRENT_TIMESTAMP
                WHERE id = @id", conn))
            {
                AddInternParams(cmd, intern);
                cmd.Parameters.AddWithValue("@id", intern.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand("DELETE FROM interns WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public int GetTotalCount(string status = "Active")
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(
                string.IsNullOrEmpty(status) || status == "All"
                    ? "SELECT COUNT(*) FROM interns"
                    : "SELECT COUNT(*) FROM interns WHERE status = @st", conn))
            {
                if (!string.IsNullOrEmpty(status) && status != "All")
                    cmd.Parameters.AddWithValue("@st", status);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public List<(string Division, int Count)> GetDivisionDistribution()
        {
            var list = new List<(string, int)>();
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                SELECT COALESCE(NULLIF(TRIM(division),''), 'Unassigned') AS div, COUNT(*) AS cnt
                FROM interns WHERE status = 'Active'
                GROUP BY div ORDER BY cnt DESC", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) list.Add((r.GetString(0), Convert.ToInt32(r.GetValue(1))));
            }
            return list;
        }

        // ── Parameter helpers ─────────────────────────────────────────────────

        private static void AddInternParams(NpgsqlCommand cmd, Intern i)
        {
            cmd.Parameters.AddWithValue("@no",   i.InternNumber);
            cmd.Parameters.AddWithValue("@fn",   i.FirstName);
            cmd.Parameters.AddWithValue("@ln",   i.LastName);
            cmd.Parameters.AddWithValue("@em",   NullIfEmpty(i.Email));
            cmd.Parameters.AddWithValue("@ph",   NullIfEmpty(i.Phone));
            cmd.Parameters.AddWithValue("@uni",  NullIfEmpty(i.University));
            cmd.Parameters.AddWithValue("@fos",  NullIfEmpty(i.FieldOfStudy));
            cmd.Parameters.AddWithValue("@qual", NullIfEmpty(i.Qualification));
            cmd.Parameters.AddWithValue("@div",  NullIfEmpty(i.Division));
            cmd.Parameters.AddWithValue("@sk",   NullIfEmpty(i.Skills));
            cmd.Parameters.AddWithValue("@did",  i.DepartmentId.HasValue && i.DepartmentId.Value > 0
                                                     ? (object)i.DepartmentId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@sid",  i.SupervisorId.HasValue && i.SupervisorId.Value > 0
                                                     ? (object)i.SupervisorId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@sd",   i.StartDate.HasValue ? (object)i.StartDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@ed",   i.EndDate.HasValue   ? (object)i.EndDate.Value.Date   : DBNull.Value);
            cmd.Parameters.AddWithValue("@st",   i.Status ?? "Active");
            cmd.Parameters.AddWithValue("@nt",   NullIfEmpty(i.Notes));
        }

        private static object NullIfEmpty(string s) =>
            string.IsNullOrEmpty(s) ? (object)DBNull.Value : s;

        private static Intern MapIntern(NpgsqlDataReader r) => new Intern
        {
            Id             = r.GetInt32(0),
            InternNumber   = r.GetString(1),
            FirstName      = r.GetString(2),
            LastName       = r.GetString(3),
            Email          = r.IsDBNull(4)  ? "" : r.GetString(4),
            Phone          = r.IsDBNull(5)  ? "" : r.GetString(5),
            University     = r.IsDBNull(6)  ? "" : r.GetString(6),
            FieldOfStudy   = r.IsDBNull(7)  ? "" : r.GetString(7),
            Qualification  = r.IsDBNull(8)  ? "" : r.GetString(8),
            Division       = r.IsDBNull(9)  ? "" : r.GetString(9),
            Skills         = r.IsDBNull(10) ? "" : r.GetString(10),
            DepartmentId   = r.IsDBNull(11) ? (int?)null : r.GetInt32(11),
            DepartmentName = r.IsDBNull(12) ? "" : r.GetString(12),
            SupervisorId   = r.IsDBNull(13) ? (int?)null : r.GetInt32(13),
            SupervisorName = r.IsDBNull(14) ? "" : r.GetString(14),
            StartDate      = r.IsDBNull(15) ? (DateTime?)null : r.GetDateTime(15),
            EndDate        = r.IsDBNull(16) ? (DateTime?)null : r.GetDateTime(16),
            Status         = r.GetString(17),
            Notes          = r.IsDBNull(18) ? "" : r.GetString(18),
            CreatedAt      = r.GetDateTime(19),
            UpdatedAt      = r.GetDateTime(20),
            UserId         = r.IsDBNull(21) ? (int?)null : r.GetInt32(21)
        };
    }
}
