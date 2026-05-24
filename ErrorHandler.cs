using System.Data.SqlClient;
using System.Windows.Forms;
namespace LibraryManagementSystem
{
    public static class ErrorHandler
    {
        public static void Handle(SqlException ex, string ctx = "")
        {
            string m;
            switch (ex.Number)
            {
                case 2627: case 2601: m = "Duplicate entry."; break;
                case 547: m = "Referenced by other records."; break;
                default: m = string.IsNullOrEmpty(ctx) ? ex.Message : ctx + "\n" + ex.Message; break;
            }
            MessageBox.Show(m, "Error");
        }
        public static void ShowWarning(string m) => MessageBox.Show(m, "Warning");
        public static void ShowSuccess(string m) => MessageBox.Show(m, "Success");
    }
}
