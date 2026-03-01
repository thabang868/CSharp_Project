using System;
using System.Configuration;
using Npgsql;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.Data
{
    /// <summary>
    /// Singleton manager responsible for PostgreSQL connectivity and schema initialisation.
    /// Uses a connection-per-operation pattern with connection pooling delegated to Npgsql.
    /// </summary>
    public sealed class DatabaseManager
    {
        private static readonly Lazy<DatabaseManager> _instance =
            new Lazy<DatabaseManager>(() => new DatabaseManager());

        public static DatabaseManager Instance => _instance.Value;

        private readonly string _connectionString;

        private DatabaseManager()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["InternDB"]?.ConnectionString
                ?? "Host=localhost;Port=5432;Database=intern_management;Username=postgres;Password=postgres;Pooling=true;";
        }

        public NpgsqlConnection GetConnection()
        {
            var connection = new NpgsqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        public bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                    return conn.State == System.Data.ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Creates all required tables if they do not exist and seeds the default admin account.
        /// </summary>
        public void InitialiseSchema()
        {
            using (var conn = GetConnection())
            {
                var sql = @"
                    CREATE TABLE IF NOT EXISTS departments (
                        id          SERIAL PRIMARY KEY,
                        name        VARCHAR(100) NOT NULL,
                        description TEXT,
                        manager_id  INTEGER,
                        created_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS users (
                        id            SERIAL PRIMARY KEY,
                        username      VARCHAR(50)  UNIQUE NOT NULL,
                        password_hash VARCHAR(512) NOT NULL,
                        password_salt VARCHAR(256) NOT NULL,
                        email         VARCHAR(100) UNIQUE NOT NULL,
                        role          VARCHAR(20)  NOT NULL DEFAULT 'Manager',
                        created_at    TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        last_login    TIMESTAMP,
                        is_active     BOOLEAN DEFAULT TRUE
                    );

                    CREATE TABLE IF NOT EXISTS staff (
                        id              SERIAL PRIMARY KEY,
                        user_id         INTEGER REFERENCES users(id) ON DELETE SET NULL,
                        employee_number VARCHAR(20) UNIQUE NOT NULL,
                        first_name      VARCHAR(50) NOT NULL,
                        last_name       VARCHAR(50) NOT NULL,
                        email           VARCHAR(100) NOT NULL,
                        phone           VARCHAR(20),
                        position        VARCHAR(100),
                        department_id   INTEGER REFERENCES departments(id) ON DELETE SET NULL,
                        start_date      DATE,
                        is_active       BOOLEAN DEFAULT TRUE,
                        notes           TEXT,
                        created_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        updated_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS interns (
                        id              SERIAL PRIMARY KEY,
                        intern_number   VARCHAR(20) UNIQUE NOT NULL,
                        first_name      VARCHAR(50) NOT NULL,
                        last_name       VARCHAR(50) NOT NULL,
                        email           VARCHAR(100),
                        phone           VARCHAR(20),
                        university      VARCHAR(150),
                        field_of_study  VARCHAR(100),
                        qualification   VARCHAR(50),
                        division        VARCHAR(100),
                        skills          TEXT,
                        department_id   INTEGER REFERENCES departments(id) ON DELETE SET NULL,
                        supervisor_id   INTEGER REFERENCES staff(id) ON DELETE SET NULL,
                        start_date      DATE,
                        end_date        DATE,
                        status          VARCHAR(20) DEFAULT 'Active',
                        notes           TEXT,
                        created_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        updated_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    );

                    -- Idempotent migrations: add new columns to existing tables
                    ALTER TABLE interns ADD COLUMN IF NOT EXISTS division     VARCHAR(100);
                    ALTER TABLE interns ADD COLUMN IF NOT EXISTS skills       TEXT;
                    ALTER TABLE interns ADD COLUMN IF NOT EXISTS user_id      INTEGER REFERENCES users(id) ON DELETE SET NULL;
                    ALTER TABLE users   ADD COLUMN IF NOT EXISTS access_level VARCHAR(20) DEFAULT 'ReadOnly';
                    ALTER TABLE staff   ADD COLUMN IF NOT EXISTS user_id      INTEGER REFERENCES users(id) ON DELETE SET NULL;

                    -- Projects: intern project tracking with approval workflow
                    CREATE TABLE IF NOT EXISTS projects (
                        id                   SERIAL PRIMARY KEY,
                        intern_id            INTEGER NOT NULL REFERENCES interns(id) ON DELETE CASCADE,
                        title                VARCHAR(200) NOT NULL,
                        description          TEXT,
                        start_date           DATE,
                        due_date             DATE,
                        status               VARCHAR(50)  DEFAULT 'In Progress',
                        progress             INTEGER      DEFAULT 0,
                        approved_by_staff_id INTEGER REFERENCES staff(id) ON DELETE SET NULL,
                        approved_at          TIMESTAMP,
                        notes                TEXT,
                        created_at           TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        updated_at           TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    );

                    -- New project columns (idempotent)
                    ALTER TABLE projects ADD COLUMN IF NOT EXISTS process_type  VARCHAR(50)  DEFAULT 'Agile';
                    ALTER TABLE projects ADD COLUMN IF NOT EXISTS duration      VARCHAR(100);
                    ALTER TABLE projects ADD COLUMN IF NOT EXISTS dept_id       INTEGER REFERENCES departments(id) ON DELETE SET NULL;
                    ALTER TABLE projects ADD COLUMN IF NOT EXISTS priority_flag VARCHAR(10);
                    ALTER TABLE projects ADD COLUMN IF NOT EXISTS manager_id          INTEGER REFERENCES staff(id)  ON DELETE SET NULL;
                    ALTER TABLE projects ADD COLUMN IF NOT EXISTS approved_by_user_id INTEGER REFERENCES users(id)  ON DELETE SET NULL;

                    -- Email verification for user accounts
                    ALTER TABLE users ADD COLUMN IF NOT EXISTS email_verified    BOOLEAN DEFAULT FALSE;

                    -- Registration approval workflow
                    ALTER TABLE users ADD COLUMN IF NOT EXISTS approval_status   VARCHAR(20) DEFAULT 'Approved';
                    ALTER TABLE users ADD COLUMN IF NOT EXISTS approved_by       INTEGER REFERENCES users(id) ON DELETE SET NULL;
                    ALTER TABLE users ADD COLUMN IF NOT EXISTS approved_at       TIMESTAMP;
                    ALTER TABLE users ADD COLUMN IF NOT EXISTS rejection_reason  TEXT;

                    -- Broadcast messages: recipient type stored in messages table
                    ALTER TABLE messages ADD COLUMN IF NOT EXISTS recipient_type    VARCHAR(30);
                    ALTER TABLE messages ADD COLUMN IF NOT EXISTS priority_level    VARCHAR(10) DEFAULT 'Normal';
                    ALTER TABLE messages ADD COLUMN IF NOT EXISTS dept_id           INTEGER REFERENCES departments(id) ON DELETE SET NULL;
                    -- Proper recipient column (parent_id is reserved for replies only)
                    ALTER TABLE messages ADD COLUMN IF NOT EXISTS recipient_user_id INTEGER REFERENCES users(id) ON DELETE SET NULL;

                    -- Rename role value: 'Staff' → 'Manager' (idempotent)
                    UPDATE users SET role = 'Manager' WHERE role = 'Staff';

                    CREATE TABLE IF NOT EXISTS activity_log (
                        id         SERIAL PRIMARY KEY,
                        user_id    INTEGER REFERENCES users(id) ON DELETE SET NULL,
                        action     VARCHAR(255) NOT NULL,
                        details    TEXT,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    );

                    -- Candidate<->Manager messaging
                    CREATE TABLE IF NOT EXISTS messages (
                        id                SERIAL PRIMARY KEY,
                        sender_user_id    INTEGER REFERENCES users(id) ON DELETE SET NULL,
                        subject           VARCHAR(200) NOT NULL DEFAULT 'Message',
                        body              TEXT NOT NULL,
                        is_read           BOOLEAN DEFAULT FALSE,
                        parent_id         INTEGER REFERENCES messages(id) ON DELETE SET NULL,
                        created_at        TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    );

                    -- Project Kanban tasks (Doing / Done)
                    CREATE TABLE IF NOT EXISTS project_tasks (
                        id                  SERIAL PRIMARY KEY,
                        project_id          INTEGER NOT NULL REFERENCES projects(id) ON DELETE CASCADE,
                        title               VARCHAR(200) NOT NULL,
                        description         TEXT,
                        status              VARCHAR(20) DEFAULT 'Doing',
                        created_by_user_id  INTEGER REFERENCES users(id) ON DELETE SET NULL,
                        created_at          TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        updated_at          TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    );
                ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                    cmd.ExecuteNonQuery();

                SeedAdminAccount(conn);
            }
        }

        private void SeedAdminAccount(NpgsqlConnection conn)
        {
            const string checkSql = "SELECT COUNT(*) FROM users WHERE username = 'thabang'";
            using (var cmd = new NpgsqlCommand(checkSql, conn))
            {
                var count = (long)cmd.ExecuteScalar();
                if (count > 0) return;
            }

            var (hash, salt) = PasswordHelper.HashPassword("Connected@2025");

            const string insertSql = @"
                INSERT INTO users (username, password_hash, password_salt, email, role, access_level, is_active)
                VALUES ('thabang', @hash, @salt, 'Thabangnomburu@gmail.com', 'Admin', 'FullControl', TRUE)
                ON CONFLICT (username) DO NOTHING";

            using (var cmd = new NpgsqlCommand(insertSql, conn))
            {
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.Parameters.AddWithValue("@salt", salt);
                cmd.ExecuteNonQuery();
            }

            // Default department
            const string deptSql = @"
                INSERT INTO departments (name, description) VALUES
                ('Information Technology', 'IT Department'),
                ('Human Resources', 'HR Department'),
                ('Finance', 'Finance Department')
                ON CONFLICT DO NOTHING";

            using (var cmd = new NpgsqlCommand(deptSql, conn))
                cmd.ExecuteNonQuery();
        }
    }
}
