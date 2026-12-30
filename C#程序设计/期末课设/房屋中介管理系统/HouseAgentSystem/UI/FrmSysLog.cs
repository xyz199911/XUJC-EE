using System;
using System.Collections.Generic;
using System.Data;
using HouseAgentSystem.BLL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>系统操作日志窗口（按时间倒序）。</summary>
    public class FrmSysLog : ListFormBase
    {
        private readonly SysLogService svc = new SysLogService();

        public FrmSysLog()
        {
            Text = "操作日志 - 房屋中介管理系统";
        }

        protected override EntityDef Meta { get { return Schema.SysLog(); } }

        protected override DataTable LoadData(string kw)
        {
            return KeywordSearch.Search("SysLog", "LogId", kw,
                new string[] { "OperateType", "OperateTable", "Detail", "CONVERT(nvarchar(20), OperateTime, 120)" });
        }

        protected override void DoInsert(Dictionary<string, object> v)
        {
            SysLog log = Build(v, 0);
            if (svc.AddSysLog(log) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoUpdate(int key, Dictionary<string, object> v)
        {
            SysLog log = Build(v, key);
            if (svc.UpdateSysLog(log) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoDelete(int key)
        {
            if (svc.DeleteSysLog(key) != 1) ShowDeleteError(svc.LastError);
        }

        private static SysLog Build(Dictionary<string, object> v, int logId)
        {
            SysLog log = new SysLog();
            log.LogId = logId;
            log.UserId = Values.Int(v, "UserId");
            log.OperateType = Values.Str(v, "OperateType");
            log.OperateTable = Values.Str(v, "OperateTable");
            log.OperateTime = Values.Date(v, "OperateTime");
            log.Detail = Values.Str(v, "Detail");
            return log;
        }
    }
}
