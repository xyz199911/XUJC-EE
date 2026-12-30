using System;
using System.Collections.Generic;
using System.Data;
using HouseAgentSystem.BLL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>客户跟进记录窗口。</summary>
    public class FrmFollowRecord : ListFormBase
    {
        private readonly FollowRecordService svc = new FollowRecordService();

        public FrmFollowRecord()
        {
            Text = "跟进记录 - 房屋中介管理系统";
        }

        protected override EntityDef Meta { get { return Schema.FollowRecord(); } }

        protected override DataTable LoadData(string kw)
        {
            return KeywordSearch.Search("FollowRecord", "FollowId", kw,
                new string[] { "Content", "CONVERT(nvarchar(20), FollowTime, 120)" });
        }

        protected override void DoInsert(Dictionary<string, object> v)
        {
            FollowRecord f = Build(v, 0);
            if (svc.AddFollowRecord(f) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoUpdate(int key, Dictionary<string, object> v)
        {
            FollowRecord f = Build(v, key);
            if (svc.UpdateFollowRecord(f) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoDelete(int key)
        {
            if (svc.DeleteFollowRecord(key) != 1) ShowDeleteError(svc.LastError);
        }

        private static FollowRecord Build(Dictionary<string, object> v, int followId)
        {
            FollowRecord f = new FollowRecord();
            f.FollowId = followId;
            f.CustId = Values.Int(v, "CustId");
            f.UserId = Values.Int(v, "UserId");
            f.FollowTime = Values.Date(v, "FollowTime");
            f.Content = Values.Str(v, "Content");
            return f;
        }
    }
}
