using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.BLL
{
    /// <summary>成交合同业务类。</summary>
    public class ContractService
    {
        public string LastError { get; private set; }

        public DataTable GetAllContract()
        {
            LastError = null;
            try
            {
                return DBHelper.ExecuteDataTable("SELECT * FROM dbo.Contract ORDER BY ContractId");
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return new DataTable();
            }
        }

        /// <summary>条件查询：合同号、房源编号、客户编号、业务员编号、成交价区间、日期区间。</summary>
        public DataTable QueryContract(int? contractId, int? houseId, int? custId, int? userId,
                                       decimal? minPrice, decimal? maxPrice, DateTime? from, DateTime? to)
        {
            LastError = null;
            string sql = "SELECT * FROM dbo.Contract WHERE 1 = 1";
            List<SqlParameter> ps = new List<SqlParameter>();
            if (contractId.HasValue)
            {
                sql += " AND ContractId = @ContractId";
                ps.Add(new SqlParameter("@ContractId", contractId.Value));
            }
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
            if (minPrice.HasValue)
            {
                sql += " AND DealPrice >= @MinPrice";
                ps.Add(new SqlParameter("@MinPrice", minPrice.Value));
            }
            if (maxPrice.HasValue)
            {
                sql += " AND DealPrice <= @MaxPrice";
                ps.Add(new SqlParameter("@MaxPrice", maxPrice.Value));
            }
            if (from.HasValue)
            {
                sql += " AND DealDate >= @From";
                ps.Add(new SqlParameter("@From", from.Value));
            }
            if (to.HasValue)
            {
                sql += " AND DealDate <= @To";
                ps.Add(new SqlParameter("@To", to.Value));
            }
            sql += " ORDER BY ContractId";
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

        public int AddContract(Contract c)
        {
            LastError = null;
            string sql = "INSERT INTO dbo.Contract (HouseId, CustId, UserId, DealPrice, DealDate, Remark) "
                       + "VALUES (@HouseId, @CustId, @UserId, @DealPrice, @DealDate, @Remark)";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@HouseId", c.HouseId),
                    new SqlParameter("@CustId", c.CustId),
                    new SqlParameter("@UserId", c.UserId),
                    new SqlParameter("@DealPrice", c.DealPrice),
                    new SqlParameter("@DealDate", c.DealDate),
                    new SqlParameter("@Remark", (object)c.Remark ?? DBNull.Value));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int UpdateContract(Contract c)
        {
            LastError = null;
            string sql = "UPDATE dbo.Contract SET HouseId = @HouseId, CustId = @CustId, UserId = @UserId, "
                       + "DealPrice = @DealPrice, DealDate = @DealDate, Remark = @Remark WHERE ContractId = @ContractId";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@HouseId", c.HouseId),
                    new SqlParameter("@CustId", c.CustId),
                    new SqlParameter("@UserId", c.UserId),
                    new SqlParameter("@DealPrice", c.DealPrice),
                    new SqlParameter("@DealDate", c.DealDate),
                    new SqlParameter("@Remark", (object)c.Remark ?? DBNull.Value),
                    new SqlParameter("@ContractId", c.ContractId));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int DeleteContract(int contractId)
        {
            LastError = null;
            try
            {
                int n = DBHelper.ExecuteNonQuery("DELETE FROM dbo.Contract WHERE ContractId = @ContractId",
                    new SqlParameter("@ContractId", contractId));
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
