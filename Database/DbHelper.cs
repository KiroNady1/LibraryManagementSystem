using System.Data;
using System.Data.SqlClient;
namespace LibraryManagementSystem
{
    public static class DbHelper
    {
        public static DataTable ExecuteTable(string q, params SqlParameter[] p)
        {
            using (var c = ConnectionHelper.GetConnection()) { c.Open(); using (var cmd = new SqlCommand(q, c)) { if (p != null) cmd.Parameters.AddRange(p); var dt = new DataTable(); dt.Load(cmd.ExecuteReader()); return dt; } }
        }
        public static int ExecuteNonQuery(string q, params SqlParameter[] p)
        {
            using (var c = ConnectionHelper.GetConnection()) { c.Open(); using (var cmd = new SqlCommand(q, c)) { if (p != null) cmd.Parameters.AddRange(p); return cmd.ExecuteNonQuery(); } }
        }
        public static object ExecuteScalar(string q, params SqlParameter[] p)
        {
            using (var c = ConnectionHelper.GetConnection()) { c.Open(); using (var cmd = new SqlCommand(q, c)) { if (p != null) cmd.Parameters.AddRange(p); return cmd.ExecuteScalar(); } }
        }
    }
}
