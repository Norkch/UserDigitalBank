using System.Configuration;
using System.Data.SqlClient;

namespace User.Service.Data
{
    internal static class ConnectionDB
    {
        public static SqlConnection GetConnection()
        {
            var cadena = ConfigurationManager.ConnectionStrings["Usuarios"].ConnectionString;
            return new SqlConnection(cadena);
        }
    }
}