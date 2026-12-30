using System.Collections.Generic;
using System.Text;

namespace HouseAgentSystem.Model
{
    public enum FieldKind
    {
        Int,
        Text,
        Decimal,
        DateTime,
        Combo
    }

    /// <summary>一个字段（列）的编辑元数据。</summary>
    public class FieldDef
    {
        public string Column { get; set; }
        public string Caption { get; set; }
        public FieldKind Kind { get; set; }
        public bool IsKey { get; set; }
        public bool Required { get; set; }
        public bool ReadOnly { get; set; }
        public int MaxLength { get; set; }
        public int Scale { get; set; }
        /// <summary>要求固定长度（如手机号 11 位），0 表示不限制。</summary>
        public int ExactLength { get; set; }
        /// <summary>配合 ExactLength：只允许 0-9 数字。</summary>
        public bool DigitsOnly { get; set; }
        /// <summary>列表里不显示这一列（如房源的图片路径），编辑对话框里仍保留。</summary>
        public bool HideInList { get; set; }
        /// <summary>固定下拉项（如 角色、出租/出售）。</summary>
        public string[] ComboItems { get; set; }
        /// <summary>外键下拉的查询，必须产出 v（值）与 d（显示文本）两列。</summary>
        public string LookupSql { get; set; }

        public FieldDef(string column, string caption, FieldKind kind)
        {
            Column = column;
            Caption = caption;
            Kind = kind;
            MaxLength = 0;
            Scale = 0;
        }

        public static FieldDef Key(string column, string caption)
        {
            FieldDef f = new FieldDef(column, caption, FieldKind.Int);
            f.IsKey = true;
            f.ReadOnly = true;
            return f;
        }

        public static FieldDef Text(string column, string caption, bool required)
        {
            FieldDef f = new FieldDef(column, caption, FieldKind.Text);
            f.Required = required;
            f.MaxLength = 50;
            return f;
        }

        /// <summary>限制固定长度（可选只允许数字），录入时先校验再提交数据库。</summary>
        public FieldDef Exact(int length, bool digitsOnly)
        {
            ExactLength = length;
            DigitsOnly = digitsOnly;
            return this;
        }

        /// <summary>列表页隐藏该列（编辑对话框里照常可填）。</summary>
        public FieldDef HideFromList()
        {
            HideInList = true;
            return this;
        }

        public static FieldDef Money(string column, string caption, bool required, int scale)
        {
            FieldDef f = new FieldDef(column, caption, FieldKind.Decimal);
            f.Required = required;
            f.Scale = scale;
            return f;
        }

        public static FieldDef Date(string column, string caption, bool required)
        {
            FieldDef f = new FieldDef(column, caption, FieldKind.DateTime);
            f.Required = required;
            return f;
        }

        public static FieldDef Combo(string column, string caption, bool required, params string[] items)
        {
            FieldDef f = new FieldDef(column, caption, FieldKind.Combo);
            f.Required = required;
            f.ComboItems = items;
            return f;
        }

        public static FieldDef Lookup(string column, string caption, bool required, string lookupSql)
        {
            FieldDef f = new FieldDef(column, caption, FieldKind.Combo);
            f.Required = required;
            f.LookupSql = lookupSql;
            return f;
        }
    }

    /// <summary>一张表的元数据。</summary>
    public class EntityDef
    {
        public string Title { get; set; }
        public string Table { get; set; }
        public string KeyColumn { get; set; }
        public List<FieldDef> Fields { get; set; }

        public EntityDef(string title, string table, string keyColumn, params FieldDef[] fields)
        {
            Title = title;
            Table = table;
            KeyColumn = keyColumn;
            Fields = new List<FieldDef>(fields);
        }

        public FieldDef Key
        {
            get
            {
                foreach (FieldDef f in Fields)
                {
                    if (f.IsKey) return f;
                }
                return null;
            }
        }

        /// <summary>带外键友好显示名的查询语句。</summary>
        public string SelectSql()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT t.*");
            foreach (FieldDef f in Fields)
            {
                if (f.LookupSql != null)
                {
                    sb.Append(", lkp_").Append(f.Column).Append(".d AS ").Append(f.Column).Append("_Text");
                }
            }
            sb.Append(" FROM dbo.").Append(Table).Append(" t");
            foreach (FieldDef f in Fields)
            {
                if (f.LookupSql != null)
                {
                    sb.Append(" LEFT JOIN (").Append(f.LookupSql).Append(") lkp_")
                      .Append(f.Column).Append(" ON lkp_").Append(f.Column)
                      .Append(".v = t.").Append(f.Column);
                }
            }
            sb.Append(" ORDER BY t.").Append(KeyColumn);
            return sb.ToString();
        }
    }

    /// <summary>本系统 8 张表的定义，字段与库里实测结构一一对应。</summary>
    public static class Schema
    {
        public const string LookupCustomer = "SELECT CustId AS v, CustName AS d FROM dbo.Customer";
        public const string LookupUsers = "SELECT UserId AS v, RealName AS d FROM dbo.Users";
        public const string LookupHouse = "SELECT HouseId AS v, Community + N' ' + HouseType AS d FROM dbo.House";
        public const string LookupContract = "SELECT ContractId AS v, N'合同' + CAST(ContractId AS nvarchar(10)) AS d FROM dbo.Contract";

        public static EntityDef Users()
        {
            return new EntityDef("用户管理", "Users", "UserId",
                FieldDef.Key("UserId", "编号"),
                FieldDef.Text("UserName", "登录名", true),
                FieldDef.Text("Pwd", "密码", true),
                FieldDef.Text("RealName", "姓名", true),
                FieldDef.Combo("Role", "角色", true, "管理员", "业务员"));
        }

        public static EntityDef Customer()
        {
            return new EntityDef("客户管理", "Customer", "CustId",
                FieldDef.Key("CustId", "编号"),
                FieldDef.Text("CustName", "客户姓名", true),
                FieldDef.Text("Phone", "手机号（11位）", true).Exact(11, true),
                FieldDef.Text("WantType", "意向户型", false),
                FieldDef.Money("Budget", "预算", false, 2),
                FieldDef.Text("NeedRemark", "需求备注", false));
        }

        public static EntityDef House()
        {
            return new EntityDef("房源管理", "House", "HouseId",
                FieldDef.Key("HouseId", "编号"),
                FieldDef.Text("Community", "小区", true),
                FieldDef.Text("HouseType", "户型", true),
                FieldDef.Money("Area", "面积（㎡）", true, 1),
                FieldDef.Text("Floor", "楼层", false),
                FieldDef.Text("Direction", "朝向", false),
                FieldDef.Money("Price", "价格", true, 2),
                FieldDef.Combo("RentSell", "租售类型", true, "出租", "出售"),
                FieldDef.Combo("HouseStatus", "房源状态", true, "待租", "待售", "已租", "已售"),
                FieldDef.Text("ImgPath", "图片路径", false).HideFromList(),
                FieldDef.Text("Remark", "备注", false));
        }

        public static EntityDef VisitRecord()
        {
            return new EntityDef("带看记录", "VisitRecord", "VisitId",
                FieldDef.Key("VisitId", "编号"),
                FieldDef.Lookup("HouseId", "房源", true, LookupHouse),
                FieldDef.Lookup("CustId", "客户", true, LookupCustomer),
                FieldDef.Lookup("UserId", "带看人", true, LookupUsers),
                FieldDef.Date("VisitTime", "带看时间", true),
                FieldDef.Text("Remark", "备注", false));
        }

        public static EntityDef Contract()
        {
            return new EntityDef("合同管理", "Contract", "ContractId",
                FieldDef.Key("ContractId", "合同号"),
                FieldDef.Lookup("HouseId", "房源", true, LookupHouse),
                FieldDef.Lookup("CustId", "客户", true, LookupCustomer),
                FieldDef.Lookup("UserId", "签约人", true, LookupUsers),
                FieldDef.Money("DealPrice", "成交价", true, 2),
                FieldDef.Date("DealDate", "成交日期", true),
                FieldDef.Text("Remark", "备注", false));
        }

        public static EntityDef FollowRecord()
        {
            return new EntityDef("跟进记录", "FollowRecord", "FollowId",
                FieldDef.Key("FollowId", "编号"),
                FieldDef.Lookup("CustId", "客户", true, LookupCustomer),
                FieldDef.Lookup("UserId", "跟进人", true, LookupUsers),
                FieldDef.Date("FollowTime", "跟进时间", true),
                FieldDef.Text("Content", "跟进内容", false));
        }

        public static EntityDef Commission()
        {
            return new EntityDef("佣金管理", "Commission", "CommId",
                FieldDef.Key("CommId", "编号"),
                FieldDef.Lookup("ContractId", "所属合同", true, LookupContract),
                FieldDef.Money("CommMoney", "佣金金额", true, 2),
                FieldDef.Date("ReceiveDate", "收款日期", false),
                FieldDef.Combo("Status", "收取状态", true, "已收", "未收"),
                FieldDef.Text("Remark", "备注", false));
        }

        public static EntityDef SysLog()
        {
            return new EntityDef("操作日志", "SysLog", "LogId",
                FieldDef.Key("LogId", "编号"),
                FieldDef.Lookup("UserId", "操作人", true, LookupUsers),
                FieldDef.Text("OperateType", "操作类型", true),
                FieldDef.Text("OperateTable", "操作表", true),
                FieldDef.Date("OperateTime", "操作时间", true),
                FieldDef.Text("Detail", "明细", false));
        }
    }
}
