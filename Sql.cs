using System;
using System.Data.SqlClient;

namespace VPHOMEWORK
{
    internal class Sql
    {
        
        public static SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(@"Server=DESKTOP-2M50VFC;Database=hw;Integrated Security=True;");
            return connection;
        }
    }
}
