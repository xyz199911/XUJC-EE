using System;
using System.Collections.Generic;
using System.Data;
using HouseAgentSystem.BLL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>客户管理窗口。</summary>
    public class FrmCustomer : ListFormBase
    {
        private readonly CustomerService svc = new CustomerService();

        public FrmCustomer()
        {
            Text = "客户管理 - 房屋中介管理系统";
        }

        protected override EntityDef Meta { get { return Schema.Customer(); } }

        protected override string KeywordHint { get { return "输入姓名 / 手机号 / 意向户型 / 预算"; } }

        protected override DataTable LoadData(string kw)
        {
            return KeywordSearch.Search("Customer", "CustId", kw,
                new string[] { "CustName", "Phone", "WantType", "NeedRemark" },
                new string[] { "Budget" });
        }

        protected override void DoInsert(Dictionary<string, object> v)
        {
            Customer c = Build(v, 0);
            if (svc.AddCustomer(c) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoUpdate(int key, Dictionary<string, object> v)
        {
            Customer c = Build(v, key);
            if (svc.UpdateCustomer(c) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoDelete(int key)
        {
            if (svc.DeleteCustomer(key) != 1) ShowDeleteError(svc.LastError);
        }

        private static Customer Build(Dictionary<string, object> v, int custId)
        {
            Customer c = new Customer();
            c.CustId = custId;
            c.CustName = Values.Str(v, "CustName");
            c.Phone = Values.Str(v, "Phone");
            c.WantType = Values.Str(v, "WantType");
            c.Budget = Values.DecNull(v, "Budget");
            c.NeedRemark = Values.Str(v, "NeedRemark");
            return c;
        }
    }
}
