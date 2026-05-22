using System;
using System.Windows.Forms;
using OfficeOpenXml;

namespace PayrollManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Set EPPlus license context (required for EPPlus 5+)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Test database connection
            DatabaseHelper db = DatabaseHelper.GetInstance();

            if (!db.TestConnection())
            {
                MessageBox.Show(
                    "Cannot connect to database!\n\n" +
                    "Please ensure:\n" +
                    "✓ XAMPP is running\n" +
                    "✓ MySQL service is started (green light)\n" +
                    "✓ Database 'payroll_db' exists\n\n" +
                    "Check XAMPP Control Panel and try again.",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new frmLogin());
        }
    }
}