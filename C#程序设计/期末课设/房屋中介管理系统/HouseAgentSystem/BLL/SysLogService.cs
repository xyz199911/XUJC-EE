using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.BLL
{
    /// <summary>系统操作日志业务类。</summary>
    public class SysLogService
    {
        public string LastError { get; private set; }

        public DataTable GetAllSysLog()
        {
            LastError = null;
            try
            {
                return DBHelper.ExecuteDataTable("SELECT * FROM dbo.SysLog ORDER BY LogId DESC");
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return new DataTable();
            }
        }

        /// <summary>条件查询：操作人、操作类型、操作表、时间区间，按时间倒序。</summary>
        public DataTable SearchSysLog(int? userId, string operateType, string operateTable, DateTime? from, DateTime? to)
        {
            LastError = null;
            string sql = "SELECT * FROM dbo.SysLog WHERE 1 = 1";
            List<SqlParameter> ps = new List<SqlParameter>();
            if (userId.HasValue)
            {
                sql += " AND UserId = @UserId";
                ps.Add(new SqlParameter("@UserId", userId.Value));
            }
            if (!string.IsNullOrEmpty(operateType))
            {
                sql += " AND OperateType LIKE @OperateType";
                ps.Add(new SqlParameter("@OperateType", "%" + operateType + "%"));
            }
            if (!string.IsNullOrEmpty(operateTable))
            {
                sql += " AND OperateTable LIKE @OperateTable";
                ps.Add(new SqlParameter("@OperateTable", "%" + operateTable + "%"));
            }
            if (from.HasValue)
            {
                sql += " AND OperateTime >= @From";
                ps.Add(new SqlParameter("@From", from.Value));
            }
            if (to.HasValue)
            {
                sql += " AND OperateTime <= @To";
                ps.Add(new SqlParameter("@To", to.Value));
            }
            sql += " ORDER BY LogId DESC";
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

        public int AddSysLog(SysLog log)
        {
            LastError = null;
            string sql = "INSERT INTO dbo.SysLog (UserId, OperateType, OperateTable, OperateTime, Detail) "
                       + "VALUES (@UserId, @OperateType, @OperateTable, @OperateTime, @Detail)";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@UserId", log.UserId),
                    new SqlParameter("@OperateType", log.OperateType),
                    new SqlParameter("@OperateTable", log.OperateTable),
                    new SqlParameter("@OperateTime", log.OperateTime),
                    new SqlParameter("@Detail", (object)log.Detail ?? DBNull.Value));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int UpdateSysLog(SysLog log)
        {
            LastError = null;
            string sql = "UPDATE dbo.SysLog SET UserId = @UserId, OperateType = @OperateType, OperateTable = @OperateTable, "
                       + "OperateTime = @OperateTime, Detail = @Detail WHERE LogId = @LogId";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@UserId", log.UserId),
                    new SqlParameter("@OperateType", log.OperateType),
                    new SqlParameter("@OperateTable", log.OperateTable),
                    new SqlParameter("@OperateTime", log.OperateTime),
                    new SqlParameter("@Detail", (object)log.Detail ?? DBNull.Value),
                    new SqlParameter("@LogId", log.LogId));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int DeleteSysLog(int logId)
        {
            LastError = null;
            try
            {
                int n = DBHelper.ExecuteNonQuery("DELETE FROM dbo.SysLog WHERE LogId = @LogId",
                    new SqlParameter("@LogId", logId));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        /// <summary>写一条操作日志（界面操作后自动调用，失败不影响主流程）。</summary>
        public void Write(int userId, string type, string table, string detail)
        {
            try
            {
                DBHelper.ExecuteNonQuery(
                    "INSERT INTO dbo.SysLog (UserId, OperateType, OperateTable, OperateTime, Detail) VALUES (@u, @t, @tb, GETDATE(), @d)",
                    new SqlParameter("@u", userId),
                    new SqlParameter("@t", type),
                    new SqlParameter("@tb", table),
                    new SqlParameter("@d", detail));
            }
            catch { }
        }
    }
}
