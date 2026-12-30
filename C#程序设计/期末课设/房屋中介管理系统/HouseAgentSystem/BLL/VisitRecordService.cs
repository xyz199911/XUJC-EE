using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.BLL
{
    /// <summary>带看（看房）记录业务类。</summary>
    public class VisitRecordService
    {
        public string LastError { get; private set; }

        public DataTable GetAllVisitRecord()
        {
            LastError = null;
            try
            {
                return DBHelper.ExecuteDataTable("SELECT * FROM dbo.VisitRecord ORDER BY VisitId");
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return new DataTable();
            }
        }

        /// <summary>条件查询：房源编号、客户编号、业务员编号、时间区间。</summary>
        public DataTable SearchVisitRecord(int? houseId, int? custId, int? userId, DateTime? from, DateTime? to)
        {
            LastError = null;
            string sql = "SELECT * FROM dbo.VisitRecord WHERE 1 = 1";
            List<SqlParameter> ps = new List<SqlParameter>();
            if (houseId.HasValue)
            {
                sql += " AND HouseId = @HouseId";
                ps.Add(new SqlParameter("@HouseId", houseId.Value));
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
                sql += " AND VisitTime >= @From";
                ps.Add(new SqlParameter("@From", from.Value));
            }
            if (to.HasValue)
            {
                sql += " AND VisitTime <= @To";
                ps.Add(new SqlParameter("@To", to.Value));
            }
            sql += " ORDER BY VisitId";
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

        public int AddVisitRecord(VisitRecord v)
        {
            LastError = null;
            string sql = "INSERT INTO dbo.VisitRecord (HouseId, CustId, UserId, VisitTime, Remark) "
                       + "VALUES (@HouseId, @CustId, @UserId, @VisitTime, @Remark)";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@HouseId", v.HouseId),
                    new SqlParameter("@CustId", v.CustId),
                    new SqlParameter("@UserId", v.UserId),
                    new SqlParameter("@VisitTime", v.VisitTime),
                    new SqlParameter("@Remark", (object)v.Remark ?? DBNull.Value));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int UpdateVisitRecord(VisitRecord v)
        {
            LastError = null;
            string sql = "UPDATE dbo.VisitRecord SET HouseId = @HouseId, CustId = @CustId, UserId = @UserId, "
                       + "VisitTime = @VisitTime, Remark = @Remark WHERE VisitId = @VisitId";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@HouseId", v.HouseId),
                    new SqlParameter("@CustId", v.CustId),
                    new SqlParameter("@UserId", v.UserId),
                    new SqlParameter("@VisitTime", v.VisitTime),
                    new SqlParameter("@Remark", (object)v.Remark ?? DBNull.Value),
                    new SqlParameter("@VisitId", v.VisitId));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int DeleteVisitRecord(int visitId)
        {
            LastError = null;
            try
            {
                int n = DBHelper.ExecuteNonQuery("DELETE FROM dbo.VisitRecord WHERE VisitId = @VisitId",
                    new SqlParameter("@VisitId", visitId));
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
