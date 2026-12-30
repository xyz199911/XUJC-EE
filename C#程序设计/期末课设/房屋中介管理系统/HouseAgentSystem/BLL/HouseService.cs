using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.BLL
{
    /// <summary>房源业务类：新增、修改、删除、全部查询、多条件查询。</summary>
    public class HouseService
    {
        public string LastError { get; private set; }

        /// <summary>查询全部房源。</summary>
        public DataTable GetAllHouse()
        {
            LastError = null;
            try
            {
                return DBHelper.ExecuteDataTable("SELECT * FROM dbo.House ORDER BY HouseId");
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return new DataTable();
            }
        }

        /// <summary>多条件查询：小区、户型、租售类型、房源状态、价格区间。</summary>
        public DataTable SearchHouse(string community, string houseType, string rentSell, string status,
                                     decimal? minPrice, decimal? maxPrice)
        {
            LastError = null;
            string sql = "SELECT * FROM dbo.House WHERE 1 = 1";
            List<SqlParameter> ps = new List<SqlParameter>();
            if (!string.IsNullOrEmpty(community))
            {
                sql += " AND Community LIKE @Community ESCAPE '\\'";
                ps.Add(new SqlParameter("@Community", "%" + KeywordSearch.EscapeLike(community) + "%"));
            }
            if (!string.IsNullOrEmpty(houseType))
            {
                sql += " AND HouseType LIKE @HouseType ESCAPE '\\'";
                ps.Add(new SqlParameter("@HouseType", "%" + KeywordSearch.EscapeLike(houseType) + "%"));
            }
            if (!string.IsNullOrEmpty(rentSell))
            {
                sql += " AND RentSell = @RentSell";
                ps.Add(new SqlParameter("@RentSell", rentSell));
            }
            if (!string.IsNullOrEmpty(status))
            {
                sql += " AND HouseStatus = @HouseStatus";
                ps.Add(new SqlParameter("@HouseStatus", status));
            }
            if (minPrice.HasValue)
            {
                sql += " AND Price >= @MinPrice";
                ps.Add(new SqlParameter("@MinPrice", minPrice.Value));
            }
            if (maxPrice.HasValue)
            {
                sql += " AND Price <= @MaxPrice";
                ps.Add(new SqlParameter("@MaxPrice", maxPrice.Value));
            }
            sql += " ORDER BY HouseId";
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

        /// <summary>新增房源，成功返回 1。</summary>
        public int AddHouse(House h)
        {
            LastError = null;
            string sql = "INSERT INTO dbo.House (Community, HouseType, Area, Floor, Direction, Price, RentSell, HouseStatus, ImgPath, Remark) "
                       + "VALUES (@Community, @HouseType, @Area, @Floor, @Direction, @Price, @RentSell, @HouseStatus, @ImgPath, @Remark)";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Community", h.Community),
                    new SqlParameter("@HouseType", h.HouseType),
                    new SqlParameter("@Area", h.Area),
                    new SqlParameter("@Floor", (object)h.Floor ?? DBNull.Value),
                    new SqlParameter("@Direction", (object)h.Direction ?? DBNull.Value),
                    new SqlParameter("@Price", h.Price),
                    new SqlParameter("@RentSell", h.RentSell),
                    new SqlParameter("@HouseStatus", h.HouseStatus),
                    new SqlParameter("@ImgPath", (object)h.ImgPath ?? DBNull.Value),
                    new SqlParameter("@Remark", (object)h.Remark ?? DBNull.Value));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        /// <summary>按 HouseId 修改房源。</summary>
        public int UpdateHouse(House h)
        {
            LastError = null;
            string sql = "UPDATE dbo.House SET Community = @Community, HouseType = @HouseType, Area = @Area, Floor = @Floor, "
                       + "Direction = @Direction, Price = @Price, RentSell = @RentSell, HouseStatus = @HouseStatus, "
                       + "ImgPath = @ImgPath, Remark = @Remark WHERE HouseId = @HouseId";
            try
            {
                int n = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Community", h.Community),
                    new SqlParameter("@HouseType", h.HouseType),
                    new SqlParameter("@Area", h.Area),
                    new SqlParameter("@Floor", (object)h.Floor ?? DBNull.Value),
                    new SqlParameter("@Direction", (object)h.Direction ?? DBNull.Value),
                    new SqlParameter("@Price", h.Price),
                    new SqlParameter("@RentSell", h.RentSell),
                    new SqlParameter("@HouseStatus", h.HouseStatus),
                    new SqlParameter("@ImgPath", (object)h.ImgPath ?? DBNull.Value),
                    new SqlParameter("@Remark", (object)h.Remark ?? DBNull.Value),
                    new SqlParameter("@HouseId", h.HouseId));
                return n > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }
        }

        /// <summary>按 HouseId 删除房源。</summary>
        public int DeleteHouse(int houseId)
        {
            LastError = null;
            try
            {
                int n = DBHelper.ExecuteNonQuery("DELETE FROM dbo.House WHERE HouseId = @HouseId",
                    new SqlParameter("@HouseId", houseId));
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
