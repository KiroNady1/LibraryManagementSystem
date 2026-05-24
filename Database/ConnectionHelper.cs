using System.Data.SqlClient;
namespace LibraryManagementSystem
{
    public static class ConnectionHelper
    {
        private static readonly string cs = @"Data Source=(local); Initial Catalog=library; Integrated Security=SSPI";
        public static SqlConnection GetConnection() => new SqlConnection(cs);
    }
}
