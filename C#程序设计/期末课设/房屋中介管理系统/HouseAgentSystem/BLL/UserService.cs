using System.Data;
using System.Data.SqlClient;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.BLL
{
    /// <summary>用户业务类：登录校验、增删改查。</summary>
    public class UserService
    {
        public string LastError { get; private set; }

        /// <summary>查询全部用户。</summary>
        public DataTable GetAllUsers()
        {
            LastError = null;
            try
            {
                return DBHelper.ExecuteDataTable("SELECT * FROM dbo.Users ORDER BY UserId");
            }
            catch (System.Exception ex)
            {
                LastError = ex.Message;
                return new DataTable();
            }
        }

        /// <summary>按登录名 / 姓名条件查询（模糊匹配）。</summary>
        public DataTable GetUserByCondition(string userName, string realName)
        {
            LastError = null;
            string sql = "SELECT * FROM dbo.Users WHERE 1 = 1";
            System.Collections.Generic.List<SqlParameter> ps = new System.Collections.Generic.List<SqlParameter>();
            if (!string.IsNullOrEmpty(userName))
            {
                sql += " AND UserName LIKE @UserName";
                ps.Add(new SqlParameter("@UserName", "%" + userName + "%"));
            }
            if (!string.IsNullOrEmpty(realName))
            {
                sql += " AND RealName LIKE @RealName";
                ps.Add(new SqlParameter("@RealName", "%" + realName + "%"));
            }
            sql += " ORDER BY UserId";
            try
            {
                return DBHelper.ExecuteDataTable(sql, ps.ToArray());
            }
            catch (System.Exception ex)
            {
                LastError = ex.Message;
                return new DataTable();
            }
        }

        /// <summary>登录校验：账号密码对得上就返回 User，否则 null。</summary>
        public User FindByLogin(string userName, string pwd)
        {
            LastError = null;
            try
            {
                DataTable dt = DBHelper.ExecuteDataTable(
                    "SELECT UserId, UserName, Pwd, RealName, Role FROM dbo.Users WHERE UserName = @u AND Pwd = @p",
                    new SqlParameter("@u", userName),
                    new SqlParameter("@p", pwd));
                if (dt.Rows.Count == 0) return null;
                DataRow r = dt.Rows[0];
                User u = new User();
                u.UserId = System.Convert.ToInt32(r["UserId"]);
                u.UserName = r["UserName"].ToString();
                u.Pwd = r["Pwd"].ToString();
                u.RealName = r["RealName"].ToString();
                u.Role = r["Role"].ToString();
                return u;
            }
            catch (System.Exception ex)
            {
                LastError = ex.Message;
                return null;
            }
        }

        /// <summary>新增用户，成功返回 1，失败返回 0。</summary>
        public int AddUser(User u)
        {
            LastError = null;
            string sql = "INSERT INTO dbo.Users (UserName, Pwd, RealName, Role) VALUES (@UserName, @Pwd, @RealName, @Role)";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@UserName", u.UserName),
                    new SqlParameter("@Pwd", u.Pwd),
                    new SqlParameter("@RealName", u.RealName),
                    new SqlParameter("@Role", u.Role));
                return n > 0 ? 1 : 0;
            }
            catch (System.Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        /// <summary>按 UserId 修改用户，成功返回 1。</summary>
        public int UpdateUser(User u)
        {
            LastError = null;
            string sql = "UPDATE dbo.Users SET UserName = @UserName, Pwd = @Pwd, RealName = @RealName, Role = @Role WHERE UserId = @UserId";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@UserName", u.UserName),
                    new SqlParameter("@Pwd", u.Pwd),
                    new SqlParameter("@RealName", u.RealName),
                    new SqlParameter("@Role", u.Role),
                    new SqlParameter("@UserId", u.UserId));
                return n > 0 ? 1 : 0;
            }
            catch (System.Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        /// <summary>按 UserId 删除用户，成功返回 1。</summary>
        public int DeleteUser(int userId)
        {
            LastError = null;
            try
            {
                int n = DBHelper.ExecuteNonQuery("DELETE FROM dbo.Users WHERE UserId = @UserId",
                    new SqlParameter("@UserId", userId));
                return n > 0 ? 1 : 0;
            }
            catch (System.Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }
    }
}
