using System;
using System.Collections.Generic;
using System.Data;
using HouseAgentSystem.BLL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>带看（看房）记录窗口。</summary>
    public class FrmVisitRecord : ListFormBase
    {
        private readonly VisitRecordService svc = new VisitRecordService();

        public FrmVisitRecord()
        {
            Text = "带看记录 - 房屋中介管理系统";
        }

        protected override EntityDef Meta { get { return Schema.VisitRecord(); } }

        protected override DataTable LoadData(string kw)
        {
            return KeywordSearch.Search("VisitRecord", "VisitId", kw,
                new string[] { "Remark", "CONVERT(nvarchar(20), VisitTime, 120)" });
        }

        protected override void DoInsert(Dictionary<string, object> v)
        {
            VisitRecord r = Build(v, 0);
            if (svc.AddVisitRecord(r) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoUpdate(int key, Dictionary<string, object> v)
        {
            VisitRecord r = Build(v, key);
            if (svc.UpdateVisitRecord(r) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoDelete(int key)
        {
            if (svc.DeleteVisitRecord(key) != 1) ShowDeleteError(svc.LastError);
        }

        private static VisitRecord Build(Dictionary<string, object> v, int visitId)
        {
            VisitRecord r = new VisitRecord();
            r.VisitId = visitId;
            r.HouseId = Values.Int(v, "HouseId");
            r.CustId = Values.Int(v, "CustId");
            r.UserId = Values.Int(v, "UserId");
            r.VisitTime = Values.Date(v, "VisitTime");
            r.Remark = Values.Str(v, "Remark");
            return r;
        }
    }
}
