using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    public class KetNoi
    {
        private static string connectionString =
            "Server=DESKTOP-RMB9M97\\SQLEXPRESS;" +
            "Database=QuanLyThuVien;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Dùng cho INSERT / UPDATE / DELETE
        public static int ExecuteNonQuery(string sql, SqlParameter[] pms = null)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                if (pms != null) cmd.Parameters.AddRange(pms);
                return cmd.ExecuteNonQuery();
            }
        }

        // Dùng cho SELECT → trả về DataTable bind vào DataGridView
        public static DataTable GetDataTable(string sql, SqlParameter[] pms = null)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                if (pms != null) da.SelectCommand.Parameters.AddRange(pms);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Dùng khi cần lấy 1 giá trị đơn (COUNT, SUM...)
        public static object ExecuteScalar(string sql, SqlParameter[] pms = null)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                if (pms != null) cmd.Parameters.AddRange(pms);
                return cmd.ExecuteScalar();
            }
        }
    }
}