using System;
using System.Collections.Generic;
using System.Data;
using HouseAgentSystem.BLL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>房源管理窗口。</summary>
    public class FrmHouse : ListFormBase
    {
        private readonly HouseService svc = new HouseService();

        public FrmHouse()
        {
            Text = "房源管理 - 房屋中介管理系统";
        }

        protected override EntityDef Meta { get { return Schema.House(); } }

        protected override string KeywordHint { get { return "输入小区 / 户型 / 朝向 / 价格"; } }

        protected override DataTable LoadData(string kw)
        {
            return KeywordSearch.Search("House", "HouseId", kw,
                new string[] { "Community", "HouseType", "Floor", "Direction", "RentSell", "HouseStatus", "Remark" },
                new string[] { "Price", "Area" });
        }

        protected override void DoInsert(Dictionary<string, object> v)
        {
            House h = Build(v, 0);
            if (svc.AddHouse(h) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoUpdate(int key, Dictionary<string, object> v)
        {
            House h = Build(v, key);
            if (svc.UpdateHouse(h) != 1) ShowDeleteError(svc.LastError);
        }

        protected override void DoDelete(int key)
        {
            if (svc.DeleteHouse(key) != 1) ShowDeleteError(svc.LastError);
        }

        private static House Build(Dictionary<string, object> v, int houseId)
        {
            House h = new House();
            h.HouseId = houseId;
            h.Community = Values.Str(v, "Community");
            h.HouseType = Values.Str(v, "HouseType");
            h.Area = Values.Dec(v, "Area");
            h.Floor = Values.Str(v, "Floor");
            h.Direction = Values.Str(v, "Direction");
            h.Price = Values.Dec(v, "Price");
            h.RentSell = Values.Str(v, "RentSell");
            h.HouseStatus = Values.Str(v, "HouseStatus");
            h.ImgPath = Values.Str(v, "ImgPath");
            h.Remark = Values.Str(v, "Remark");
            return h;
        }
    }
}
