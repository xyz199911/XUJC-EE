using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.BLL;

namespace HouseAgentSystem.UI
{
    /// <summary>房源综合查询：小区 / 户型 / 租售类型 / 状态 / 价格区间 多条件查询。</summary>
    public class FrmHouseSearch : Form
    {
        private readonly HouseService svc = new HouseService();
        private DataTable table;
        private DataGridView grid;
        private ToolStripStatusLabel lblCount;

        private TextBox txtCommunity;
        private TextBox txtHouseType;
        private ComboBox cboRentSell;
        private ComboBox cboStatus;
        private TextBox txtMinPrice;
        private TextBox txtMaxPrice;

        private readonly Font labelFont = new Font("微软雅黑", 11F);

        public FrmHouseSearch()
        {
            Text = "房源综合查询 - 房屋中介管理系统";
            StartPosition = FormStartPosition.CenterParent;
            Font = UiTheme.BaseFont;
            BackColor = Color.White;
            ClientSize = new Size(1280, 760);
            MinimumSize = new Size(1180, 660);

            // ---------------- 顶部查询条件区 ----------------
            Panel p = new Panel();
            p.Dock = DockStyle.Top;
            p.Height = 124;
            p.BackColor = UiTheme.PanelBack;
            p.Paint += delegate (object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(UiTheme.Border))
                {
                    e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
                }
            };

            int x = 20;
            x = AddTextField(p, x, "小区名称", out txtCommunity, 130);
            x = AddTextField(p, x, "户型", out txtHouseType, 120);
            x = AddComboField(p, x, "租售类型", out cboRentSell, new string[] { "全部", "出租", "出售" }, 110);
            x = AddComboField(p, x, "房源状态", out cboStatus, new string[] { "全部", "待租", "待售", "已租", "已售" }, 110);

            // 价格区间
            Label l3 = MakeLabel("价格区间");
            l3.Location = new Point(x, 22);
            p.Controls.Add(l3);
            x += TextRenderer.MeasureText(l3.Text, labelFont).Width + 8;

            txtMinPrice = MakeTextBox();
            txtMinPrice.Location = new Point(x, 16);
            p.Controls.Add(txtMinPrice);
            x += txtMinPrice.Width;

            Label dash = MakeLabel("—");
            dash.Location = new Point(x + 6, 22);
            p.Controls.Add(dash);
            x += 34;

            txtMaxPrice = MakeTextBox();
            txtMaxPrice.Location = new Point(x, 16);
            p.Controls.Add(txtMaxPrice);

            Button btnSearch = UiTheme.PrimaryButton("查询", "查找.png", 132, 40);
            btnSearch.Location = new Point(20, 74);
            btnSearch.Click += delegate { Search(); };
            p.Controls.Add(btnSearch);

            Button btnReset = UiTheme.PlainButton("重置", null, 100, 40, null);
            btnReset.Location = new Point(164, 74);
            btnReset.Click += delegate { Reset(); };
            p.Controls.Add(btnReset);

            Label lblTip = new Label();
            lblTip.Text = "提示：条件留空表示不限，多个条件同时生效；回车即可查询。";
            lblTip.Font = new Font("微软雅黑", 10F);
            lblTip.ForeColor = Color.Gray;
            lblTip.AutoSize = true;
            lblTip.Location = new Point(286, 84);
            p.Controls.Add(lblTip);

            // ---------------- 结果表格 ----------------
            // 注意 Add 顺序：grid(0) → 条件区(1) → 状态栏(2)，布局时倒序处理，grid 才会填满剩余区域
            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            UiTheme.StyleGrid(grid);
            grid.Resize += delegate { UiTheme.ApplyColumnLayout(grid, "House"); };
            Controls.Add(grid);
            Controls.Add(p);

            // ---------------- 状态栏 ----------------
            StatusStrip ss = new StatusStrip();
            ss.BackColor = UiTheme.PanelBack;
            ss.Font = new Font("微软雅黑", 10F);
            ss.SizingGrip = false;
            lblCount = new ToolStripStatusLabel("共 0 条房源");
            lblCount.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold);
            lblCount.ForeColor = UiTheme.Primary;
            ss.Items.Add(lblCount);
            Controls.Add(ss);

            KeyPreview = true;
            KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Search(); }
            };

            Load += delegate { Search(); };
        }

        private int AddTextField(Panel p, int x, string caption, out TextBox tb, int width)
        {
            Label l = MakeLabel(caption);
            l.Location = new Point(x, 22);
            p.Controls.Add(l);
            x += TextRenderer.MeasureText(caption, labelFont).Width + 8;

            tb = MakeTextBox();
            tb.Width = width;
            tb.Location = new Point(x, 16);
            p.Controls.Add(tb);
            return x + width + 22;
        }

        private int AddComboField(Panel p, int x, string caption, out ComboBox cb, string[] items, int width)
        {
            Label l = MakeLabel(caption);
            l.Location = new Point(x, 22);
            p.Controls.Add(l);
            x += TextRenderer.MeasureText(caption, labelFont).Width + 8;

            cb = new ComboBox();
            cb.Font = UiTheme.InputFont;
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Width = width;
            cb.Items.AddRange(items);
            cb.SelectedIndex = 0;
            cb.Location = new Point(x, 20);
            p.Controls.Add(cb);
            return x + width + 22;
        }

        private Label MakeLabel(string text)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.Font = labelFont;
            l.ForeColor = Color.FromArgb(50, 60, 75);
            return l;
        }

        private TextBox MakeTextBox()
        {
            TextBox t = new TextBox();
            t.Font = UiTheme.InputFont;
            t.BorderStyle = BorderStyle.FixedSingle;
            t.AutoSize = false;
            t.Size = new Size(100, 34);
            t.BackColor = Color.White;
            return t;
        }

        private void Search()
        {
            try
            {
                decimal minVal, maxVal;
                bool hasMin, hasMax;
                if (!TryReadPrice(txtMinPrice, "最低价", out minVal, out hasMin)) return;
                if (!TryReadPrice(txtMaxPrice, "最高价", out maxVal, out hasMax)) return;
                if (hasMin && hasMax && minVal > maxVal)
                {
                    MessageBox.Show("最低价不能大于最高价，请检查价格区间。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMinPrice.Focus();
                    txtMinPrice.SelectAll();
                    return;
                }

                string rentSell = (cboRentSell.SelectedIndex > 0) ? cboRentSell.SelectedItem.ToString() : null;
                string status = (cboStatus.SelectedIndex > 0) ? cboStatus.SelectedItem.ToString() : null;

                table = svc.SearchHouse(txtCommunity.Text.Trim(), txtHouseType.Text.Trim(),
                                        rentSell, status,
                                        hasMin ? (decimal?)minVal : null,
                                        hasMax ? (decimal?)maxVal : null);
                if (svc.LastError != null) throw new Exception(svc.LastError);

                grid.DataSource = table;
                StyleGrid();
                lblCount.Text = "共 " + table.Rows.Count + " 条房源";
            }
            catch (Exception ex)
            {
                MessageBox.Show("查询失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryReadPrice(TextBox box, string caption, out decimal value, out bool has)
        {
            value = 0m;
            has = false;
            string s = box.Text.Trim();
            if (s.Length == 0) return true;
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
            {
                has = true;
                return true;
            }
            MessageBox.Show("「" + caption + "」请填数字，例如 3000。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            box.Focus();
            box.SelectAll();
            return false;
        }

        private void StyleGrid()
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                switch (col.Name)
                {
                    case "HouseId": col.HeaderText = "编号"; break;
                    case "Community": col.HeaderText = "小区"; break;
                    case "HouseType": col.HeaderText = "户型"; break;
                    case "Area":
                        col.HeaderText = "面积(㎡)";
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        col.DefaultCellStyle.Format = "N1";
                        break;
                    case "Floor": col.HeaderText = "楼层"; break;
                    case "Direction": col.HeaderText = "朝向"; break;
                    case "Price":
                        col.HeaderText = "价格";
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        col.DefaultCellStyle.Format = "N2";
                        break;
                    case "RentSell": col.HeaderText = "租售"; break;
                    case "HouseStatus": col.HeaderText = "状态"; break;
                    case "ImgPath": col.HeaderText = "图片路径"; col.Visible = false; break;
                    case "Remark": col.HeaderText = "备注"; break;
                }
            }
            UiTheme.ApplyColumnLayout(grid, "House");
        }

        private void Reset()
        {
            txtCommunity.Clear();
            txtHouseType.Clear();
            txtMinPrice.Clear();
            txtMaxPrice.Clear();
            cboRentSell.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            Search();
        }
    }
}
