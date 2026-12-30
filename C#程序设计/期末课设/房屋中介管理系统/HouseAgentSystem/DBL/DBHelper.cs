using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HouseAgentSystem.DBL
{
    /// <summary>
    /// 数据库辅助类：统一管理连接字符串、开闭连接、执行增删改查。
    /// 库：(LocalDB)\MSSQLLocalDB 下的 HouseAgentDB。
    /// </summary>
    public static class DBHelper
    {
        private static readonly string connStr =
            ConfigurationManager.ConnectionStrings["HouseAgentDB"].ConnectionString;

        public static string ConnectionString
        {
            get { return connStr; }
        }

        /// <summary>获取连接对象。</summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }

        /// <summary>安全打开连接，失败返回 false 并给出错误信息。</summary>
        public static bool OpenConnection(SqlConnection conn, out string error)
        {
            error = null;
            try
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>关闭并释放连接。</summary>
        public static void CloseConnection(SqlConnection conn)
        {
            if (conn == null) return;
            try
            {
                if (conn.State != ConnectionState.Closed) conn.Close();
            }
            catch { }
            finally { conn.Dispose(); }
        }

        /// <summary>执行增删改，返回受影响行数（异常由调用方捕获）。</summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>执行查询，返回 DataTable。</summary>
        public static DataTable ExecuteDataTable(string sql, params SqlParameter[] ps)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        /// <summary>执行查询，返回第一行第一列。</summary>
        public static object ExecuteScalar(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>测试数据库是否可连。</summary>
        public static bool TestConnection(out string error)
        {
            error = null;
            try
            {
                ExecuteScalar("SELECT COUNT(*) FROM dbo.Users");
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
