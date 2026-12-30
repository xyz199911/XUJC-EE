using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>
    /// 各模块列表窗口的基类：统一顶部操作栏、大号查找栏、表格、增删改入口。
    /// 子类只需提供数据来源（LoadData）与增 / 改 / 删的具体实现。
    /// </summary>
    public abstract class ListFormBase : Form
    {
        protected DataGridView Grid;
        protected TextBox TxtKeyword;
        protected ToolStripStatusLabel LblCount;

        private Label lblResultCount;

        // 单行文本框的灰色提示字（EM_SETCUEBANNER）
        private const int EM_SETCUEBANNER = 0x1501;
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        protected abstract EntityDef Meta { get; }
        /// <summary>查数据：keyword 为空时查全部。</summary>
        protected abstract DataTable LoadData(string keyword);
        protected abstract void DoInsert(Dictionary<string, object> values);
        protected abstract void DoUpdate(int key, Dictionary<string, object> values);
        protected abstract void DoDelete(int key);

        /// <summary>查找框里的灰色提示字，子类可改成“可输入小区 / 户型 / 价格”之类。</summary>
        protected virtual string KeywordHint { get { return "输入关键字，自动筛选"; } }

        protected ListFormBase()
        {
            Font = UiTheme.BaseFont;
            BackColor = Color.White;
            ClientSize = new Size(1280, 760);
            MinimumSize = new Size(1100, 660);
            StartPosition = FormStartPosition.CenterParent;

            // ================= 表格（Dock=Fill，必须最先 Add，最后参与布局） =================
            Grid = new DataGridView();
            Grid.Dock = DockStyle.Fill;
            UiTheme.StyleGrid(Grid);
            Grid.CellDoubleClick += delegate (object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0) OnEdit();
            };
            Grid.Resize += delegate { UiTheme.ApplyColumnLayout(Grid, Meta.Table); };
            Controls.Add(Grid);

            // ================= 底部状态栏 =================
            StatusStrip ss = new StatusStrip();
            ss.BackColor = UiTheme.PanelBack;
            ss.Font = new Font("微软雅黑", 9.5F);
            ss.SizingGrip = false;
            LblCount = new ToolStripStatusLabel("共 0 条");
            LblCount.ForeColor = UiTheme.Primary;
            LblCount.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            ToolStripStatusLabel lblTip = new ToolStripStatusLabel("提示：选中一行后点「修改」「删除」，双击一行也能修改；查找框输入内容即时筛选，回车或点「查找」也可以。");
            lblTip.ForeColor = Color.Gray;
            lblTip.Spring = true;
            lblTip.TextAlign = ContentAlignment.MiddleRight;
            ss.Items.Add(LblCount);
            ss.Items.Add(lblTip);
            Controls.Add(ss);

            // ================= 查找栏（大号输入框 + 查找 / 清空 + 条数） =================
            Panel searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 66;
            searchPanel.BackColor = UiTheme.PanelBack;
            searchPanel.Paint += delegate (object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(UiTheme.Border))
                {
                    e.Graphics.DrawLine(pen, 0, searchPanel.Height - 1, searchPanel.Width, searchPanel.Height - 1);
                }
            };

            Label lblSearch = new Label();
            lblSearch.Text = "查找";
            lblSearch.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            lblSearch.ForeColor = UiTheme.Primary;
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(20, 17);
            searchPanel.Controls.Add(lblSearch);

            TxtKeyword = new TextBox();
            TxtKeyword.Font = new Font("微软雅黑", 14F);
            TxtKeyword.BorderStyle = BorderStyle.FixedSingle;
            TxtKeyword.AutoSize = false;
            TxtKeyword.Size = new Size(400, 34);
            TxtKeyword.Location = new Point(92, 14);
            TxtKeyword.BackColor = Color.White;
            TxtKeyword.TabIndex = 0;
            TxtKeyword.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    Reload();
                }
                else if (e.KeyCode == Keys.Escape && TxtKeyword.Text.Length > 0)
                {
                    e.SuppressKeyPress = true;
                    TxtKeyword.Clear();
                }
            };
            TxtKeyword.TextChanged += delegate { Reload(); };
            TxtKeyword.HandleCreated += delegate
            {
                SendMessage(TxtKeyword.Handle, EM_SETCUEBANNER, (IntPtr)1, KeywordHint);
            };
            searchPanel.Controls.Add(TxtKeyword);

            Button btnSearch = UiTheme.PrimaryButton("查找", "查找.png", 112, 38);
            btnSearch.Location = new Point(504, 12);
            btnSearch.Click += delegate { Reload(); };
            searchPanel.Controls.Add(btnSearch);

            Button btnClear = UiTheme.PlainButton("清空", null, 92, 38, null);
            btnClear.Location = new Point(626, 12);
            btnClear.Click += delegate
            {
                TxtKeyword.Clear();
                TxtKeyword.Focus();
            };
            searchPanel.Controls.Add(btnClear);

            lblResultCount = new Label();
            lblResultCount.Dock = DockStyle.Right;
            lblResultCount.Width = 200;
            lblResultCount.TextAlign = ContentAlignment.MiddleRight;
            lblResultCount.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            lblResultCount.ForeColor = UiTheme.Primary;
            lblResultCount.BackColor = Color.Transparent;
            lblResultCount.Padding = new Padding(0, 0, 24, 0);
            lblResultCount.Text = "共 0 条记录";
            searchPanel.Controls.Add(lblResultCount);
            Controls.Add(searchPanel);

            // ================= 顶部操作栏 =================
            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 60;
            top.BackColor = Color.White;

            Button btnAdd = UiTheme.PrimaryButton("新增", null, 104, 40);
            btnAdd.Location = new Point(16, 10);
            btnAdd.Click += delegate { OnAdd(); };
            top.Controls.Add(btnAdd);

            Button btnEdit = UiTheme.PlainButton("修改", "修改.png", 104, 40, UiTheme.Primary);
            btnEdit.Location = new Point(130, 10);
            btnEdit.Click += delegate { OnEdit(); };
            top.Controls.Add(btnEdit);

            Button btnDel = UiTheme.PlainButton("删除", "删除.png", 104, 40, UiTheme.Danger);
            btnDel.Location = new Point(244, 10);
            btnDel.Click += delegate { OnDelete(); };
            top.Controls.Add(btnDel);

            Button btnRefresh = UiTheme.PlainButton("刷新", null, 96, 40, null);
            btnRefresh.Location = new Point(358, 10);
            btnRefresh.Click += delegate { Reload(); };
            top.Controls.Add(btnRefresh);
            Controls.Add(top);

            Load += delegate
            {
                if (TxtKeyword.IsHandleCreated)
                {
                    SendMessage(TxtKeyword.Handle, EM_SETCUEBANNER, (IntPtr)1, KeywordHint);
                }
                Reload();
            };
        }

        protected void Reload()
        {
            if (Grid == null || TxtKeyword == null || !IsHandleCreated) return;
            try
            {
                string kw = TxtKeyword.Text.Trim();
                DataTable dt = LoadData(kw);
                AddFriendlyColumns(dt);
                Grid.DataSource = dt;
                StyleColumns();
                UiTheme.ApplyColumnLayout(Grid, Meta.Table);
                lblResultCount.Text = "共 " + dt.Rows.Count + " 条记录";
                LblCount.Text = kw.Length == 0
                    ? "共 " + dt.Rows.Count + " 条"
                    : "查找「" + kw + "」：共 " + dt.Rows.Count + " 条";
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取数据失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>把外键列补一列可读文本（客户名、小区名、姓名），并把原始编号列隐藏。</summary>
        private void AddFriendlyColumns(DataTable dt)
        {
            foreach (FieldDef f in Meta.Fields)
            {
                if (f.LookupSql == null) continue;
                if (dt.Columns.Contains(f.Column + "_Text")) continue;
                DataTable lk = DBHelper.ExecuteDataTable(f.LookupSql);
                Dictionary<int, string> map = new Dictionary<int, string>();
                foreach (DataRow r in lk.Rows)
                {
                    map[Convert.ToInt32(r["v"])] = Convert.ToString(r["d"]);
                }
                dt.Columns.Add(f.Column + "_Text", typeof(string));
                foreach (DataRow r in dt.Rows)
                {
                    int v;
                    if (int.TryParse(Convert.ToString(r[f.Column]), out v) && map.ContainsKey(v))
                    {
                        r[f.Column + "_Text"] = map[v];
                    }
                }
            }
        }

        private void StyleColumns()
        {
            foreach (DataGridViewColumn col in Grid.Columns)
            {
                foreach (FieldDef f in Meta.Fields)
                {
                    if (col.Name == f.Column && (f.LookupSql != null || f.HideInList))
                    {
                        col.Visible = false;
                    }
                    else if (col.Name == f.Column + "_Text")
                    {
                        col.HeaderText = f.Caption;
                        col.Visible = true;
                        col.DisplayIndex = 0;
                    }
                    else if (col.Name == f.Column)
                    {
                        col.HeaderText = f.Caption;
                        if (f.Kind == FieldKind.Decimal || f.Kind == FieldKind.Int)
                        {
                            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                        if (f.Kind == FieldKind.Decimal)
                        {
                            col.DefaultCellStyle.Format = f.Scale > 0 ? "N" + f.Scale : "N0";
                        }
                        else if (f.Kind == FieldKind.DateTime)
                        {
                            col.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                        }
                    }
                }
            }
        }

        protected DataRow CurrentRow()
        {
            if (Grid.CurrentRow == null) return null;
            DataRowView rv = Grid.CurrentRow.DataBoundItem as DataRowView;
            return rv == null ? null : rv.Row;
        }

        private void OnAdd()
        {
            EditDialog dlg = new EditDialog(Meta, null);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                DoInsert(dlg.GetValues());
                Reload();
                WriteLog("新增", "新增一条记录");
            }
            catch (Exception ex)
            {
                MessageBox.Show("新增失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnEdit()
        {
            DataRow r = CurrentRow();
            if (r == null)
            {
                MessageBox.Show("请先选中一行。", "提示");
                return;
            }
            EditDialog dlg = new EditDialog(Meta, r);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                DoUpdate(Convert.ToInt32(r[Meta.KeyColumn]), dlg.GetValues());
                Reload();
                WriteLog("修改", "修改 " + Meta.KeyColumn + "=" + r[Meta.KeyColumn]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnDelete()
        {
            DataRow r = CurrentRow();
            if (r == null)
            {
                MessageBox.Show("请先选中一行。", "提示");
                return;
            }
            if (MessageBox.Show("确定删除这条记录？\n" + Meta.KeyColumn + " = " + r[Meta.KeyColumn],
                    "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DoDelete(Convert.ToInt32(r[Meta.KeyColumn]));
                Reload();
                WriteLog("删除", "删除 " + Meta.KeyColumn + "=" + r[Meta.KeyColumn]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 把 SQL Server 原始报错换成一句人话提示。
        /// 注意：本机 SQL Server 返回的是英文消息，且 ex.Message 里不带错误号（547/2627/2601），
        /// 所以按约束名和关键字判断。
        /// </summary>
        protected static void ShowDeleteError(string message)
        {
            string m = message ?? "";

            if (m.Contains("REFERENCE constraint") || m.Contains("FOREIGN KEY") || m.Contains("外键"))
            {
                if (m.Contains("FK_VisitRecord_House")) throw new Exception("该房源还有带看记录，不能删除。请先删除对应的带看记录。");
                if (m.Contains("FK_VisitRecord_Customer")) throw new Exception("该客户还有带看记录，不能删除。请先删除对应的带看记录。");
                if (m.Contains("FK_VisitRecord_Users")) throw new Exception("该业务员还有带看记录，不能删除。");
                if (m.Contains("FK_Contract_House")) throw new Exception("该房源已经签了合同，不能删除。请先删除对应合同。");
                if (m.Contains("FK_Contract_Customer")) throw new Exception("该客户已经签了合同，不能删除。请先删除对应合同。");
                if (m.Contains("FK_Contract_Users")) throw new Exception("该业务员已经签了合同，不能删除。");
                if (m.Contains("FK_FollowRecord_Customer")) throw new Exception("该客户还有跟进记录，不能删除。请先删除对应跟进记录。");
                if (m.Contains("FK_FollowRecord_Users")) throw new Exception("该业务员还有跟进记录，不能删除。");
                if (m.Contains("FK_Commission_Contract")) throw new Exception("该合同还有佣金记录，不能删除。请先删除对应佣金记录。");
                if (m.Contains("FK_SysLog_Users")) throw new Exception("该用户有操作日志记录，不能删除。");
                throw new Exception("这条记录被其它表引用（外键约束），不能删除。请先删除关联的带看 / 合同 / 跟进 / 佣金记录。");
            }

            if (m.Contains("UNIQUE KEY") || m.Contains("UNIQUE ") || m.Contains("PRIMARY KEY") || m.Contains("duplicate key") || m.Contains("重复键"))
            {
                if (m.Contains("UQ_Users_UserName")) throw new Exception("登录名已经存在，请换一个登录名。");
                if (m.Contains("UQ_Customer_Phone")) throw new Exception("这个手机号已经有客户在用了，手机号不能重复。");
                if (m.Contains("UQ_Commission_ContractId")) throw new Exception("这份合同已经登记过佣金，不能重复登记。");
                throw new Exception("保存失败：这个值已经存在，不能重复。");
            }

            if (m.Contains("CHECK constraint") || m.Contains("CHECK 约束"))
            {
                if (m.Contains("CK_Customer_Phone")) throw new Exception("手机号必须是 11 位数字。");
                if (m.Contains("CK_Customer_Budget")) throw new Exception("预算不能为负数。");
                if (m.Contains("CK_House_Area")) throw new Exception("面积必须大于 0。");
                if (m.Contains("CK_House_Price")) throw new Exception("价格必须大于 0。");
                if (m.Contains("CK_House_RentSell")) throw new Exception("租售类型只能是「出租」或「出售」。");
                if (m.Contains("CK_House_HouseStatus")) throw new Exception("房源状态只能是「待租 / 待售 / 已租 / 已售」。");
                if (m.Contains("CK_Contract_DealPrice")) throw new Exception("成交价必须大于 0。");
                if (m.Contains("CK_Commission_CommMoney")) throw new Exception("佣金金额不能为负数。");
                if (m.Contains("CK_Commission_Status")) throw new Exception("收取状态只能是「已收」或「未收」。");
                if (m.Contains("CK_Users_Role")) throw new Exception("角色只能是「管理员」或「业务员」。");
                throw new Exception("保存失败：填写的数据不符合约束条件，请检查数字范围和下拉选项。");
            }

            throw new Exception(message);
        }

        protected void WriteLog(string type, string detail)
        {
            new BLL.SysLogService().Write(Session.UserId, type, Meta.Table, detail);
        }
    }
}
