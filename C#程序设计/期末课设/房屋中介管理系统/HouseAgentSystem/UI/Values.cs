using System;
using System.Collections.Generic;

namespace HouseAgentSystem.UI
{
    /// <summary>把对话框取回的字典值安全转成实体需要的类型。</summary>
    public static class Values
    {
        public static string Str(Dictionary<string, object> v, string key)
        {
            object o = v[key];
            return o == null ? null : Convert.ToString(o);
        }

        public static int Int(Dictionary<string, object> v, string key)
        {
            object o = v[key];
            return o == null ? 0 : Convert.ToInt32(o);
        }

        public static decimal Dec(Dictionary<string, object> v, string key)
        {
            object o = v[key];
            return o == null ? 0m : Convert.ToDecimal(o);
        }

        public static decimal? DecNull(Dictionary<string, object> v, string key)
        {
            object o = v[key];
            return o == null ? (decimal?)null : Convert.ToDecimal(o);
        }

        public static DateTime Date(Dictionary<string, object> v, string key)
        {
            object o = v[key];
            return o == null ? DateTime.Now : Convert.ToDateTime(o);
        }
    }
}
