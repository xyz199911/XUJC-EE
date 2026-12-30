using System;
using System.Drawing;
using System.Windows.Forms;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>主窗体：顶部菜单 + 左侧导航 + 数据概览。</summary>
    public class FrmMain : Form
    {
        private Label lblUser;
        private Label lblCounts;
        private ToolStripStatusLabel lblStatus;

        public FrmMain()
        {
            Text = "房屋中介管理系统 - 主界面";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Font = new Font("微软雅黑", 9F);
            MinimumSize = new Size(1000, 640);

            MenuStrip menu = new MenuStrip();
            menu.Font = new Font("微软雅黑", 10F);

            ToolStripMenuItem mHouse = new ToolStripMenuItem("房源管理");
            mHouse.Click += delegate { OpenForm(new FrmHouse()); };
            ToolStripMenuItem mHouseSearch = new ToolStripMenuItem("房源综合查询");
            mHouseSearch.Click += delegate { OpenForm(new FrmHouseSearch()); };
            ToolStripMenuItem mCustomer = new ToolStripMenuItem("客户管理");
            mCustomer.Click += delegate { OpenForm(new FrmCustomer()); };
            ToolStripMenuItem mVisit = new ToolStripMenuItem("带看记录");
            mVisit.Click += delegate { OpenForm(new FrmVisitRecord()); };
            ToolStripMenuItem mContract = new ToolStripMenuItem("合同管理");
            mContract.Click += delegate { OpenForm(new FrmContract()); };
            ToolStripMenuItem mFollow = new ToolStripMenuItem("跟进记录");
            mFollow.Click += delegate { OpenForm(new FrmFollowRecord()); };
            ToolStripMenuItem mUser = new ToolStripMenuItem("用户管理");
            mUser.Click += delegate { OpenForm(new FrmUser()); };
            ToolStripMenuItem mLog = new ToolStripMenuItem("操作日志");
            mLog.Click += delegate { OpenForm(new FrmSysLog()); };
            ToolStripMenuItem mStats = new ToolStripMenuItem("业绩统计");
            mStats.Click += delegate { OpenForm(new FrmStats()); };
            ToolStripMenuItem mExit = new ToolStripMenuItem("退出系统");
            mExit.Click += delegate { Close(); };

            menu.Items.Add(mHouse);
            menu.Items.Add(mHouseSearch);
            menu.Items.Add(mCustomer);
            menu.Items.Add(mVisit);
            menu.Items.Add(mContract);
            menu.Items.Add(mFollow);
            menu.Items.Add(mStats);
            menu.Items.Add(mUser);
            menu.Items.Add(mLog);
            menu.Items.Add(mExit);
            MainMenuStrip = menu;
            Controls.Add(menu);

            Panel left = new Panel();
            left.Dock = DockStyle.Left;
            left.Width = 200;
            left.BackColor = Color.FromArgb(24, 60, 110);
            Controls.Add(left);

            Label brand = new Label();
            brand.Text = "房屋中介\n管理系统";
            brand.ForeColor = Color.White;
            brand.Font = new Font("微软雅黑", 15F, FontStyle.Bold);
            brand.Dock = DockStyle.Top;
            brand.Height = 92;
            brand.TextAlign = ContentAlignment.MiddleCenter;
            left.Controls.Add(brand);

            lblUser = new Label();
            lblUser.ForeColor = Color.FromArgb(200, 220, 245);
            lblUser.Dock = DockStyle.Bottom;
            lblUser.Height = 64;
            lblUser.TextAlign = ContentAlignment.MiddleCenter;
            left.Controls.Add(lblUser);

            string[] nav = { "房源管理", "客户管理", "房源综合查询", "带看记录", "合同管理", "跟进记录", "业绩统计", "用户管理", "操作日志" };
            int y = 100;
            foreach (string n in nav)
            {
                string name = n;
                Button b = new Button();
                b.Text = name;
                b.ForeColor = Color.White;
                b.BackColor = Color.FromArgb(24, 60, 110);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Font = new Font("微软雅黑", 10F);
                b.Height = 46;
                b.Width = 200;
                b.Location = new Point(0, y);
                b.Cursor = Cursors.Hand;
                Image img = AppIcons.Load(IconFor(name), 24);
                if (img != null)
                {
                    b.Image = img;
                    b.ImageAlign = ContentAlignment.MiddleLeft;
                    b.TextImageRelation = TextImageRelation.ImageBeforeText;
                    b.TextAlign = ContentAlignment.MiddleLeft;
                    b.Padding = new Padding(14, 0, 0, 0);
                }
                b.Click += delegate { OpenByName(name); };
                left.Controls.Add(b);
                b.BringToFront();
                y += 46;
            }

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.BackColor = Color.White;
            Controls.Add(content);
            content.BringToFront();

            Label h = new Label();
            h.Text = "数据概览";
            h.Font = new Font("微软雅黑", 16F, FontStyle.Bold);
            h.ForeColor = Color.FromArgb(30, 90, 160);
            h.AutoSize = true;
            h.Location = new Point(32, 24);
            content.Controls.Add(h);

            lblCounts = new Label();
            lblCounts.Font = new Font("微软雅黑", 11F);
            lblCounts.Location = new Point(34, 70);
            lblCounts.Size = new Size(720, 300);
            content.Controls.Add(lblCounts);

            Label hint = new Label();
            hint.Text = "用法：点上方菜单或左侧按钮进入模块；列表里可 新增 / 修改 / 删除，双击一行也能改。\n"
                      + "带看、合同、跟进三张表的外键在下拉框里显示的是客户名、小区名、业务员姓名，不是编号。\n"
                      + "删除被引用的记录（比如还有带看记录的房源）会提示外键约束拦截，先删子记录再删主记录。";
            hint.ForeColor = Color.Gray;
            hint.Location = new Point(34, 380);
            hint.Size = new Size(760, 80);
            content.Controls.Add(hint);

            Button btnRefresh = new Button();
            btnRefresh.Text = "刷新统计";
            btnRefresh.Location = new Point(34, 470);
            btnRefresh.Size = new Size(110, 32);
            btnRefresh.Click += delegate { RefreshCounts(); };
            content.Controls.Add(btnRefresh);

            StatusStrip ss = new StatusStrip();
            lblStatus = new ToolStripStatusLabel("就绪");
            ss.Items.Add(lblStatus);
            Controls.Add(ss);

            Load += delegate
            {
                lblUser.Text = Session.RealName + "（" + Session.Role + "）\n" + Session.UserName;
                RefreshCounts();
            };

            // 从各模块窗口切回主界面时自动刷新概览条数，增删改后不用手动点“刷新统计”
            Activated += delegate { RefreshCounts(); };
        }

        private void OpenByName(string name)
        {
            switch (name)
            {
                case "房源管理": OpenForm(new FrmHouse()); break;
                case "客户管理": OpenForm(new FrmCustomer()); break;
                case "带看记录": OpenForm(new FrmVisitRecord()); break;
                case "合同管理": OpenForm(new FrmContract()); break;
                case "跟进记录": OpenForm(new FrmFollowRecord()); break;
                case "用户管理": OpenForm(new FrmUser()); break;
                case "操作日志": OpenForm(new FrmSysLog()); break;
                case "房源综合查询": OpenForm(new FrmHouseSearch()); break;
                case "业绩统计": OpenForm(new FrmStats()); break;
            }
        }

        private static string IconFor(string name)
        {
            switch (name)
            {
                case "房源管理": return "房源查询.png";
                case "客户管理": return "客户查询.png";
                case "房源综合查询": return "查找.png";
                case "合同管理": return "成交合同.png";
                case "业绩统计": return "业绩查询.png";
                default: return null;
            }
        }

        private void OpenForm(Form f)
        {
            f.Show(this);
            lblStatus.Text = "已打开：" + f.Text;
        }

        private void RefreshCounts()
        {
            string[] tables = { "Users", "Customer", "House", "VisitRecord", "Contract", "FollowRecord", "Commission", "SysLog" };
            string[] names = { "用户", "客户", "房源", "带看记录", "合同", "跟进记录", "佣金", "操作日志" };
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            string err = null;
            DBHelper.TestConnection(out err);
            if (err != null)
            {
                lblCounts.Text = "数据库连接失败：\n" + err;
                lblStatus.Text = "数据库未连接";
                return;
            }
            for (int i = 0; i < tables.Length; i++)
            {
                object n = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo." + tables[i]);
                sb.Append(names[i]).Append("：").Append(n).Append(" 条");
                sb.Append(i % 2 == 1 ? "\n" : "        ");
            }
            sb.Append("\n\n实例：(LocalDB)\\MSSQLLocalDB          数据库：HouseAgentDB");
            lblCounts.Text = sb.ToString();
            lblStatus.Text = "数据库连接正常";
        }
    }
}
