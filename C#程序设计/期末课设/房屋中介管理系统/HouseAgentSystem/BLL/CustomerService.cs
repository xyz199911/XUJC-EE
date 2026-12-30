using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.BLL
{
    /// <summary>客户业务类：新增、修改、删除、全部查询、条件查询。</summary>
    public class CustomerService
    {
        public string LastError { get; private set; }

        public DataTable GetAllCustomer()
        {
            LastError = null;
            try
            {
                return DBHelper.ExecuteDataTable("SELECT * FROM dbo.Customer ORDER BY CustId");
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return new DataTable();
            }
        }

        /// <summary>条件查询：姓名、手机号、意向房型、预算区间。</summary>
        public DataTable SearchCustomer(string custName, string phone, string wantType, decimal? minBudget, decimal? maxBudget)
        {
            LastError = null;
            string sql = "SELECT * FROM dbo.Customer WHERE 1 = 1";
            List<SqlParameter> ps = new List<SqlParameter>();
            if (!string.IsNullOrEmpty(custName))
            {
                sql += " AND CustName LIKE @CustName";
                ps.Add(new SqlParameter("@CustName", "%" + custName + "%"));
            }
            if (!string.IsNullOrEmpty(phone))
            {
                sql += " AND Phone LIKE @Phone";
                ps.Add(new SqlParameter("@Phone", "%" + phone + "%"));
            }
            if (!string.IsNullOrEmpty(wantType))
            {
                sql += " AND WantType LIKE @WantType";
                ps.Add(new SqlParameter("@WantType", "%" + wantType + "%"));
            }
            if (minBudget.HasValue)
            {
                sql += " AND Budget >= @MinBudget";
                ps.Add(new SqlParameter("@MinBudget", minBudget.Value));
            }
            if (maxBudget.HasValue)
            {
                sql += " AND Budget <= @MaxBudget";
                ps.Add(new SqlParameter("@MaxBudget", maxBudget.Value));
            }
            sql += " ORDER BY CustId";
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

        public int AddCustomer(Customer c)
        {
            LastError = null;
            string sql = "INSERT INTO dbo.Customer (CustName, Phone, WantType, Budget, NeedRemark) "
                       + "VALUES (@CustName, @Phone, @WantType, @Budget, @NeedRemark)";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@CustName", c.CustName),
                    new SqlParameter("@Phone", c.Phone),
                    new SqlParameter("@WantType", (object)c.WantType ?? DBNull.Value),
                    new SqlParameter("@Budget", c.Budget.HasValue ? (object)c.Budget.Value : DBNull.Value),
                    new SqlParameter("@NeedRemark", (object)c.NeedRemark ?? DBNull.Value));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int UpdateCustomer(Customer c)
        {
            LastError = null;
            string sql = "UPDATE dbo.Customer SET CustName = @CustName, Phone = @Phone, WantType = @WantType, "
                       + "Budget = @Budget, NeedRemark = @NeedRemark WHERE CustId = @CustId";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@CustName", c.CustName),
                    new SqlParameter("@Phone", c.Phone),
                    new SqlParameter("@WantType", (object)c.WantType ?? DBNull.Value),
                    new SqlParameter("@Budget", c.Budget.HasValue ? (object)c.Budget.Value : DBNull.Value),
                    new SqlParameter("@NeedRemark", (object)c.NeedRemark ?? DBNull.Value),
                    new SqlParameter("@CustId", c.CustId));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        public int DeleteCustomer(int custId)
        {
            LastError = null;
            try
            {
                int n = DBHelper.ExecuteNonQuery("DELETE FROM dbo.Customer WHERE CustId = @CustId",
                    new SqlParameter("@CustId", custId));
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
