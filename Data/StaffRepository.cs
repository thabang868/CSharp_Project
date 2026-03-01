using System;
using System.Collections.Generic;
using Npgsql;
using InternManagementSystem.Models;

namespace InternManagementSystem.Data
{
    public class StaffRepository
    {
        private readonly DatabaseManager _db = DatabaseManager.Instance;

        private const string BASE_QUERY = @"
            SELECT s.id, s.user_id, s.employee_number, s.first_name, s.last_name,
                   s.email, s.phone, s.position, s.department_id, d.name AS dept_name,
                   s.start_date, s.is_active, s.notes, s.created_at, s.updated_at
            FROM staff s
            LEFT JOIN departments d ON s.department_id = d.id";

        /// <summary>
        /// Returns staff who have a linked, approved, active system account with FullControl access.
        /// Used to populate the "Responsible Manager" dropdown when assigning projects.
        /// </summary>
        public List<Staff> GetFullControlManagers()
        {
            var list = new List<Staff>();
            var sql  = BASE_QUERY + @"
                JOIN users u ON s.user_id = u.id
                WHERE u.access_level = 'FullControl'
                  AND u.is_active = TRUE
                  AND COALESCE(u.approval_status, 'Approved') = 'Approved'
                ORDER BY s.last_name, s.first_name";

            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(sql, conn))
            using (var rdr  = cmd.ExecuteReader())
            {
                while (rdr.Read()) list.Add(MapStaff(rdr));
            }
            return list;
        }

        public List<Staff> GetAll(bool activeOnly = false)
        {
            var list = new List<Staff>();
            var sql  = BASE_QUERY + (activeOnly ? " WHERE s.is_active = TRUE" : "") + " ORDER BY s.last_name, s.first_name";

            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(sql, conn))
            using (var rdr  = cmd.ExecuteReader())
            {
                while (rdr.Read()) list.Add(MapStaff(rdr));
            }
            return list;
        }

        public List<Staff> Search(string keyword, int? departmentId, bool? activeOnly)
        {
            var list  = new List<Staff>();
            var where = " WHERE 1=1";
            if (!string.IsNullOrWhiteSpace(keyword))
                where += " AND (LOWER(s.first_name || ' ' || s.last_name) LIKE @kw OR LOWER(s.employee_number) LIKE @kw OR LOWER(s.email) LIKE @kw)";
            if (departmentId.HasValue)
                where += " AND s.department_id = @deptId";
            if (activeOnly.HasValue)
                where += $" AND s.is_active = {(activeOnly.Value ? "TRUE" : "FALSE")}";

            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_QUERY + where + " ORDER BY s.last_name, s.first_name", conn))
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.ToLower()}%");
                if (departmentId.HasValue)
                    cmd.Parameters.AddWithValue("@deptId", departmentId.Value);
                using (var rdr = cmd.ExecuteReader())
                    while (rdr.Read()) list.Add(MapStaff(rdr));
            }
            return list;
        }

        public Staff GetById(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(BASE_QUERY + " WHERE s.id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var rdr = cmd.ExecuteReader())
                    return rdr.Read() ? MapStaff(rdr) : null;
            }
        }

        public int Create(Staff s)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                INSERT INTO staff (user_id, employee_number, first_name, last_name, email, phone,
                                   position, department_id, start_date, is_active, notes)
                VALUES (@uid, @en, @fn, @ln, @em, @ph, @pos, @did, @sd, @ia, @nt) RETURNING id", conn))
            {
                AddStaffParams(cmd, s);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Staff s)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                UPDATE staff SET user_id=@uid, employee_number=@en, first_name=@fn, last_name=@ln,
                    email=@em, phone=@ph, position=@pos, department_id=@did, start_date=@sd,
                    is_active=@ia, notes=@nt, updated_at=CURRENT_TIMESTAMP
                WHERE id = @id", conn))
            {
                AddStaffParams(cmd, s);
                cmd.Parameters.AddWithValue("@id", s.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand("DELETE FROM staff WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public int GetTotalCount(bool activeOnly = true)
        {
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(
                "SELECT COUNT(*) FROM staff" + (activeOnly ? " WHERE is_active = TRUE" : ""), conn))
                return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void AddStaffParams(NpgsqlCommand cmd, Staff s)
        {
            cmd.Parameters.AddWithValue("@uid",  s.UserId.HasValue     ? (object)s.UserId.Value       : DBNull.Value);
            cmd.Parameters.AddWithValue("@en",   s.EmployeeNumber);
            cmd.Parameters.AddWithValue("@fn",   s.FirstName);
            cmd.Parameters.AddWithValue("@ln",   s.LastName);
            cmd.Parameters.AddWithValue("@em",   s.Email);
            cmd.Parameters.AddWithValue("@ph",   string.IsNullOrEmpty(s.Phone)    ? (object)DBNull.Value : s.Phone);
            cmd.Parameters.AddWithValue("@pos",  string.IsNullOrEmpty(s.Position) ? (object)DBNull.Value : s.Position);
            cmd.Parameters.AddWithValue("@did",  s.DepartmentId.HasValue ? (object)s.DepartmentId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@sd",   s.StartDate.HasValue   ? (object)s.StartDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@ia",   s.IsActive);
            cmd.Parameters.AddWithValue("@nt",   string.IsNullOrEmpty(s.Notes) ? (object)DBNull.Value : s.Notes);
        }

        private Staff MapStaff(NpgsqlDataReader r) => new Staff
        {
            Id             = r.GetInt32(0),
            UserId         = r.IsDBNull(1)  ? (int?)null   : r.GetInt32(1),
            EmployeeNumber = r.GetString(2),
            FirstName      = r.GetString(3),
            LastName       = r.GetString(4),
            Email          = r.GetString(5),
            Phone          = r.IsDBNull(6)  ? ""           : r.GetString(6),
            Position       = r.IsDBNull(7)  ? ""           : r.GetString(7),
            DepartmentId   = r.IsDBNull(8)  ? (int?)null   : r.GetInt32(8),
            DepartmentName = r.IsDBNull(9)  ? ""           : r.GetString(9),
            StartDate      = r.IsDBNull(10) ? (DateTime?)null : r.GetDateTime(10),
            IsActive       = r.GetBoolean(11),
            Notes          = r.IsDBNull(12) ? ""           : r.GetString(12),
            CreatedAt      = r.GetDateTime(13),
            UpdatedAt      = r.GetDateTime(14)
        };
    }
}
