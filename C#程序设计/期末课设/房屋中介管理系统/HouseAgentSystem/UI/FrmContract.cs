using System;
using System.Collections.Generic;
using System.Data;
using HouseAgentSystem.BLL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>成交合同窗口。</summary>
    public class FrmContract : ListFormBase
    {
        private readonly ContractService svc = new ContractService();

        public FrmContract()
        {
            Text = "合同管理 - 房屋中介管理系统";
        }

        protected override EntityDef Meta { get { return Schema.Contract(); } }

        protected override DataTable LoadData(string kw)
        {
            return KeywordSearch.Search("Contract", "ContractId", kw,
                new string[] { "Remark", "CONVERT(nvarchar(20), DealDate, 120)" });
        }

        protected override void DoInsert(Dictionary<string, object> v)
        {
            Contract c = Build(v, 0);
            if (svc.AddContract(c) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoUpdate(int key, Dictionary<string, object> v)
        {
            Contract c = Build(v, key);
            if (svc.UpdateContract(c) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoDelete(int key)
        {
            if (svc.DeleteContract(key) != 1) ShowDeleteError(svc.LastError);
        }

        private static Contract Build(Dictionary<string, object> v, int contractId)
        {
            Contract c = new Contract();
            c.ContractId = contractId;
            c.HouseId = Values.Int(v, "HouseId");
            c.CustId = Values.Int(v, "CustId");
            c.UserId = Values.Int(v, "UserId");
            c.DealPrice = Values.Dec(v, "DealPrice");
            c.DealDate = Values.Date(v, "DealDate");
            c.Remark = Values.Str(v, "Remark");
            return c;
        }
    }
}
