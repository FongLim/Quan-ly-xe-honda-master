using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quan_ly_honda
{
    internal class KetNoi
    {
        public static SqlConnection GetConnection()
        {
            // Dùng SQL Server riêng trên máy: .\SQLEXPRESS0
            string str = @"Data Source=NOWIND\SQLEXPRESS;
                           Initial Catalog=QuanLyCuaHangXeHonda;
                           Integrated Security=True;
                           TrustServerCertificate=True";

            return new SqlConnection(str);
        }
    }
}
