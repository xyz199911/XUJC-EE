using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.BLL
{
    /// <summary>客户跟进记录业务类。</summary>
    public class FollowRecordService
    {
        public string LastError { get; private set; }

        public DataTable GetAllFollowRecord()
        {
            LastError = null;
            try
            {
                return DBHelper.ExecuteDataTable("SELECT * FROM dbo.FollowRecord ORDER BY FollowId");
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return new DataTable();
            }
        }

        /// <summary>条件查询：记录编号、客户编号、业务员编号、时间区间。</summary>
        public DataTable SearchFollowRecord(int? followId, int? custId, int? userId, DateTime? from, DateTime? to)
        {
            LastError = null;
            string sql = "SELECT * FROM dbo.FollowRecord WHERE 1 = 1";
            List<SqlParameter> ps = new List<SqlParameter>();
            if (followId.HasValue)
            {
                sql += " AND FollowId = @FollowId";
                ps.Add(new SqlParameter("@FollowId", followId.Value));
            }
            if (custId.HasValue)
            {
                sql += " AND CustId = @CustId";
                ps.Add(new SqlParameter("@CustId", custId.Value));
            }
            if (userId.HasValue)
            {
                sql += " AND UserId = @UserId";
                ps.Add(new SqlParameter("@UserId", userId.Value));
            }
            if (from.HasValue)
            {
                sql += " AND FollowTime >= @From";
                ps.Add(new SqlParameter("@From", from.Value));
            }
            if (to.HasValue)
            {
                sql += " AND FollowTime <= @To";
                ps.Add(new SqlParameter("@To", to.Value));
            }
            sql += " ORDER BY FollowId";
            try
            {
                return DBHelper.ExecuteDataTable(sql, ps.ToArray());
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return new DataTable();
            }
        }

        public int AddFollowRecord(FollowRecord f)
        {
            LastError = null;
            string sql = "INSERT INTO dbo.FollowRecord (CustId, UserId, FollowTime, Content) "
                       + "VALUES (@CustId, @UserId, @FollowTime, @Content)";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@CustId", f.CustId),
                    new SqlParameter("@UserId", f.UserId),
                    new SqlParameter("@FollowTime", f.FollowTime),
                    new SqlParameter("@Content", (object)f.Content ?? DBNull.Value));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int UpdateFollowRecord(FollowRecord f)
        {
            LastError = null;
            string sql = "UPDATE dbo.FollowRecord SET CustId = @CustId, UserId = @UserId, "
                       + "FollowTime = @FollowTime, Content = @Content WHERE FollowId = @FollowId";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@CustId", f.CustId),
                    new SqlParameter("@UserId", f.UserId),
                    new SqlParameter("@FollowTime", f.FollowTime),
                    new SqlParameter("@Content", (object)f.Content ?? DBNull.Value),
                    new SqlParameter("@FollowId", f.FollowId));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int DeleteFollowRecord(int followId)
        {
            LastError = null;
            try
            {
                int n = DBHelper.ExecuteNonQuery("DELETE FROM dbo.FollowRecord WHERE FollowId = @FollowId",
                    new SqlParameter("@FollowId", followId));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }
    }
}
