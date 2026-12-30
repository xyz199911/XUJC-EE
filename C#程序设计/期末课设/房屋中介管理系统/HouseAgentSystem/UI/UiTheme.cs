using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HouseAgentSystem.UI
{
    /// <summary>
    /// 界面统一配色、字号和表格样式。列表页、综合查询、编辑对话框都从这里取样式，
    /// 保证 1080p 屏幕上字号够大、表头醒目。
    /// </summary>
    public static class UiTheme
    {
        public static readonly Color Primary = Color.FromArgb(30, 90, 160);
        public static readonly Color PrimaryDark = Color.FromArgb(20, 68, 128);
        public static readonly Color Danger = Color.FromArgb(192, 57, 43);
        public static readonly Color PanelBack = Color.FromArgb(240, 245, 251);
        public static readonly Color Border = Color.FromArgb(190, 208, 230);
        public static readonly Color GridLine = Color.FromArgb(222, 231, 242);
        public static readonly Color RowAlt = Color.FromArgb(245, 248, 252);
        public static readonly Color SelectBack = Color.FromArgb(204, 225, 250);
        public static readonly Color SelectFore = Color.FromArgb(15, 40, 80);

        public static readonly Font BaseFont = new Font("微软雅黑", 10.5F);
        public static readonly Font GridFont = new Font("微软雅黑", 11F);
        public static readonly Font HeaderFont = new Font("微软雅黑", 10.5F, FontStyle.Bold);
        public static readonly Font InputFont = new Font("微软雅黑", 12F);

        /// <summary>各表的列宽相对权重（按表名区分，没列到的列按 100 处理，即等宽）。列名是 DataGridView 绑定后的列名。</summary>
        private static readonly Dictionary<string, Dictionary<string, int>> TableWeights = new Dictionary<string, Dictionary<string, int>>
        {
            { "House", new Dictionary<string, int>
                {
                    { "HouseId", 9 }, { "Community", 13 }, { "HouseType", 11 }, { "Area", 12 }, { "Floor", 8 },
                    { "Direction", 8 }, { "Price", 14 }, { "RentSell", 11 }, { "HouseStatus", 11 }, { "Remark", 19 }
                } },
            { "Customer", new Dictionary<string, int>
                {
                    { "CustId", 8 }, { "CustName", 11 }, { "Phone", 15 }, { "WantType", 12 }, { "Budget", 14 }, { "NeedRemark", 30 }
                } },
            { "Users", new Dictionary<string, int>
                {
                    { "UserId", 4 }, { "UserName", 12 }, { "Pwd", 11 }, { "RealName", 12 }, { "Role", 10 }
                } },
            { "VisitRecord", new Dictionary<string, int>
                {
                    { "VisitId", 8 }, { "VisitTime", 16 }, { "Remark", 24 }, { "HouseId_Text", 16 }, { "CustId_Text", 14 }, { "UserId_Text", 12 }
                } },
            { "Contract", new Dictionary<string, int>
                {
                    { "ContractId", 8 }, { "DealPrice", 14 }, { "DealDate", 16 }, { "Remark", 20 }, { "HouseId_Text", 16 }, { "CustId_Text", 14 }, { "UserId_Text", 12 }
                } },
            { "FollowRecord", new Dictionary<string, int>
                {
                    { "FollowId", 8 }, { "FollowTime", 16 }, { "Content", 34 }, { "CustId_Text", 16 }, { "UserId_Text", 14 }
                } },
            { "Commission", new Dictionary<string, int>
                {
                    { "CommId", 8 }, { "CommMoney", 14 }, { "ReceiveDate", 16 }, { "Status", 10 }, { "Remark", 24 }, { "ContractId_Text", 12 }
                } },
            { "SysLog", new Dictionary<string, int>
                {
                    { "LogId", 8 }, { "OperateType", 12 }, { "OperateTable", 12 }, { "OperateTime", 16 }, { "Detail", 40 }, { "UserId_Text", 12 }
                } }
        };

        public static int GetFillWeight(string table, string columnName)
        {
            Dictionary<string, int> map;
            int w;
            if (table != null && TableWeights.TryGetValue(table, out map) && map.TryGetValue(columnName, out w)) return w;
            return 100;
        }

        /// <summary>
        /// 按相对权重给可见列分宽度（自己算，不用 DataGridView 的 Fill 模式——它的 FillWeight 会自动归一化，顺序设置会串味）。
        /// 表格刷新后和窗口大小变化时都要调一次。
        /// </summary>
        public static void ApplyColumnLayout(DataGridView grid, string table)
        {
            int avail = grid.ClientSize.Width - 2;
            foreach (Control c in grid.Controls)
            {
                if (c is VScrollBar && c.Visible)
                {
                    avail -= c.Width;
                    break;
                }
            }
            if (avail < 120) return;

            int total = 0;
            DataGridViewColumn lastVisible = null;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;
                total += GetFillWeight(table, col.Name);
                lastVisible = col;
            }
            if (total <= 0 || lastVisible == null) return;

            int used = 0;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;
                if (col == lastVisible)
                {
                    col.Width = System.Math.Max(56, avail - used);
                }
                else
                {
                    int w = avail * GetFillWeight(table, col.Name) / total;
                    if (w < 56) w = 56;
                    col.Width = w;
                    used += w;
                }
            }
        }

        /// <summary>给表格套用统一的大字号、蓝表头、斑马纹样式。</summary>
        public static void StyleGrid(DataGridView grid)
        {
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(grid, true, null);

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = GridLine;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 44;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.DefaultCellStyle.Font = GridFont;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = SelectBack;
            grid.DefaultCellStyle.SelectionForeColor = SelectFore;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
            grid.RowTemplate.Height = 38;
            grid.AllowUserToResizeRows = false;

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoGenerateColumns = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            // 列宽由 ApplyColumnLayout 按权重自己算，不用内置 Fill 模式
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }

        /// <summary>主按钮：蓝底白字，可带图标。</summary>
        public static Button PrimaryButton(string text, string iconFile, int width, int height)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(width, height);
            b.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold);
            b.BackColor = Primary;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = PrimaryDark;
            b.Cursor = Cursors.Hand;
            b.TextAlign = ContentAlignment.MiddleCenter;
            ApplyIcon(b, iconFile);
            return b;
        }

        /// <summary>普通按钮：白底、细边框，可带图标和文字颜色。</summary>
        public static Button PlainButton(string text, string iconFile, int width, int height, Color? foreColor)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(width, height);
            b.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold);
            b.BackColor = Color.White;
            b.ForeColor = foreColor.HasValue ? foreColor.Value : Color.FromArgb(45, 55, 70);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Border;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(228, 238, 250);
            b.Cursor = Cursors.Hand;
            b.TextAlign = ContentAlignment.MiddleCenter;
            ApplyIcon(b, iconFile);
            return b;
        }

        private static void ApplyIcon(Button b, string iconFile)
        {
            if (string.IsNullOrEmpty(iconFile)) return;
            Image img = AppIcons.Load(iconFile, 22);
            if (img == null) return;
            b.Image = img;
            b.ImageAlign = ContentAlignment.MiddleCenter;
            b.TextImageRelation = TextImageRelation.ImageBeforeText;
        }
    }
}
