using System;
using System.Windows.Forms;
using InternManagementSystem.Data;
using InternManagementSystem.UI.Forms;

namespace InternManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Initialise database schema (idempotent — safe to call on every startup)
            try
            {
                DatabaseManager.Instance.InitialiseSchema();
            }
            catch (Exception ex)
            {
                var msg = "Could not connect to the PostgreSQL database.\n\n" +
                          "Connection: localhost:5432  Database: InternDB  User: postgres\n\n" +
                          "Error: " + ex.Message + "\n\n" +
                          "Please ensure PostgreSQL is running and the credentials in App.config are correct.";

                MessageBox.Show(msg, "Database Connection Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
