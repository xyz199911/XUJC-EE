using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HouseAgentSystem.DBL;

namespace HouseAgentSystem.BLL
{
    /// <summary>通用关键字搜索：在若干文本列上做 LIKE 模糊匹配，供各模块的“查找”框使用。</summary>
    public static class KeywordSearch
    {
        /// <summary>只按文本列查找（带看、合同、跟进、日志等模块用）。</summary>
        public static DataTable Search(string table, string keyColumn, string keyword, string[] textColumns)
        {
            return Search(table, keyColumn, keyword, textColumns, null);
        }

        /// <summary>
        /// 关键字查找：文本列模糊匹配 + 编号匹配 + 数值列（价格、面积、预算）也能按数字找。
        /// keyword 为空时返回全部。
        /// </summary>
        public static DataTable Search(string table, string keyColumn, string keyword, string[] textColumns, string[] numericColumns)
        {
            keyword = (keyword ?? "").Trim();
            if (keyword.Length == 0)
            {
                return DBHelper.ExecuteDataTable("SELECT * FROM dbo." + table + " ORDER BY " + keyColumn);
            }

            List<string> conds = new List<string>();
            List<SqlParameter> ps = new List<SqlParameter>();
            string pattern = "%" + EscapeLike(keyword) + "%";

            // 编号：输入 3 能查到编号为 3 的那条
            conds.Add("CAST(" + keyColumn + " AS nvarchar(20)) LIKE @kKey ESCAPE '\\'");
            ps.Add(new SqlParameter("@kKey", pattern));

            for (int i = 0; i < textColumns.Length; i++)
            {
                string p = "@k" + i;
                conds.Add(textColumns[i] + " LIKE " + p + " ESCAPE '\\'");
                ps.Add(new SqlParameter(p, pattern));
            }

            if (numericColumns != null)
            {
                for (int i = 0; i < numericColumns.Length; i++)
                {
                    string p = "@n" + i;
                    conds.Add("CAST(" + numericColumns[i] + " AS nvarchar(40)) LIKE " + p + " ESCAPE '\\'");
                    ps.Add(new SqlParameter(p, pattern));
                }
            }

            string sql = "SELECT * FROM dbo." + table + " WHERE " + string.Join(" OR ", conds.ToArray())
                       + " ORDER BY " + keyColumn;
            return DBHelper.ExecuteDataTable(sql, ps.ToArray());
        }

        /// <summary>转义 LIKE 通配符，用户输入 % _ [ 时按普通字符处理。</summary>
        public static string EscapeLike(string s)
        {
            return s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
        }
    }
}
