using System;
using System.Collections.Generic;
using Npgsql;
using InternManagementSystem.Models;

namespace InternManagementSystem.Data
{
    public class DepartmentRepository
    {
        private readonly DatabaseManager _db = DatabaseManager.Instance;

        public List<Department> GetAll()
        {
            var list = new List<Department>();
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                SELECT d.id, d.name, d.description, d.manager_id, d.created_at,
                       (SELECT COUNT(*) FROM interns i WHERE i.department_id = d.id AND i.status = 'Active') AS intern_count,
                       (SELECT COUNT(*) FROM staff  s WHERE s.department_id = d.id AND s.is_active = TRUE)  AS staff_count
                FROM departments d ORDER BY d.name", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    list.Add(MapDepartment(reader));
            }
            return list;
        }

        public Department GetById(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                SELECT d.id, d.name, d.description, d.manager_id, d.created_at,
                       (SELECT COUNT(*) FROM interns i WHERE i.department_id = d.id AND i.status = 'Active') AS intern_count,
                       (SELECT COUNT(*) FROM staff  s WHERE s.department_id = d.id AND s.is_active = TRUE)  AS staff_count
                FROM departments d WHERE d.id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                    return reader.Read() ? MapDepartment(reader) : null;
            }
        }

        public int Create(Department dept)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "INSERT INTO departments (name, description) VALUES (@n, @d) RETURNING id", conn))
            {
                cmd.Parameters.AddWithValue("@n", dept.Name);
                cmd.Parameters.AddWithValue("@d", (object)dept.Description ?? DBNull.Value);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Department dept)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "UPDATE departments SET name = @n, description = @d WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@n", dept.Name);
                cmd.Parameters.AddWithValue("@d", (object)dept.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", dept.Id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Returns (deptName, internCount, staffCount) for the bar chart.</summary>
        public List<(string Name, int InternCount, int StaffCount)> GetDeptCounts()
        {
            var list = new List<(string, int, int)>();
            using (var conn = _db.GetConnection())
            using (var cmd  = new NpgsqlCommand(@"
                SELECT d.name,
                       (SELECT COUNT(*) FROM interns i WHERE i.department_id = d.id AND i.status = 'Active') AS ic,
                       (SELECT COUNT(*) FROM staff   s WHERE s.department_id = d.id AND s.is_active = TRUE)  AS sc
                FROM departments d ORDER BY d.name", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                    list.Add((r.GetString(0), Convert.ToInt32(r.GetValue(1)), Convert.ToInt32(r.GetValue(2))));
            }
            return list;
        }

        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            using (var cmd = new NpgsqlCommand("DELETE FROM departments WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private Department MapDepartment(NpgsqlDataReader r) => new Department
        {
            Id          = r.GetInt32(0),
            Name        = r.GetString(1),
            Description = r.IsDBNull(2) ? "" : r.GetString(2),
            ManagerId   = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
            CreatedAt   = r.GetDateTime(4),
            InternCount = Convert.ToInt32(r.GetValue(5)),
            StaffCount  = Convert.ToInt32(r.GetValue(6))
        };
    }
}
