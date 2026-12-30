using System;
using System.Collections.Generic;
using System.Data;
using HouseAgentSystem.BLL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>用户管理窗口。</summary>
    public class FrmUser : ListFormBase
    {
        private readonly UserService svc = new UserService();

        public FrmUser()
        {
            Text = "用户管理 - 房屋中介管理系统";
        }

        protected override EntityDef Meta { get { return Schema.Users(); } }

        protected override string KeywordHint { get { return "输入登录名 / 姓名 / 角色"; } }

        protected override DataTable LoadData(string kw)
        {
            return KeywordSearch.Search("Users", "UserId", kw,
                new string[] { "UserName", "RealName", "Role" });
        }

        protected override void DoInsert(Dictionary<string, object> v)
        {
            User u = Build(v, 0);
            if (svc.AddUser(u) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoUpdate(int key, Dictionary<string, object> v)
        {
            User u = Build(v, key);
            if (svc.UpdateUser(u) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoDelete(int key)
        {
            if (svc.DeleteUser(key) != 1) ShowDeleteError(svc.LastError);
        }

        private static User Build(Dictionary<string, object> v, int userId)
        {
            User u = new User();
            u.UserId = userId;
            u.UserName = Values.Str(v, "UserName");
            u.Pwd = Values.Str(v, "Pwd");
            u.RealName = Values.Str(v, "RealName");
            u.Role = Values.Str(v, "Role");
            return u;
        }
    }
}
