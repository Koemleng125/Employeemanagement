using System;
using System.Windows.Forms;
using EmployeeManagementSystem.Forms;
using EmployeeMNM.DAL;

namespace EmployeeMNM
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Verify database connection before showing UI
            if (!DatabaseConnection.Instance.TestConnection())
            {
                MessageBox.Show(
                    "Could not connect to the database.\n\n" +
                    "Please ensure:\n" +
                    "1. SQL Server is running\n" +
                    "2. The database 'EmployeeManagementDB' exists\n" +
                    "3. The connection string in DatabaseConnection.cs is correct\n\n" +
                    "Run Database/DatabaseSetup.sql to create the database.",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
