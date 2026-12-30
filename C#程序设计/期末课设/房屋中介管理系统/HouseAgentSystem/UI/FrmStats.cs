using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HouseAgentSystem.DBL;

namespace HouseAgentSystem.UI
{
    /// <summary>业绩统计：房源结构、合同与佣金汇总、业务员业绩排行。</summary>
    public class FrmStats : Form
    {
        public FrmStats()
        {
            Text = "业绩统计 - 房屋中介管理系统";
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("微软雅黑", 9F);
            ClientSize = new Size(900, 560);

            Label title = new Label();
            title.Text = "经营数据总览";
            title.Font = new Font("微软雅黑", 16F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 90, 160);
            title.AutoSize = true;
            title.Location = new Point(24, 18);
            Controls.Add(title);

            string[] rows = new string[]
            {
                "房源总数 / 待租 / 待售 / 已租 / 已售",
                "客户总数",
                "合同总数 / 成交总额",
                "佣金总额 / 已收 / 未收"
            };
            for (int i = 0; i < rows.Length; i++)
            {
                Label l = new Label();
                l.Text = rows[i];
                l.ForeColor = Color.Gray;
                l.AutoSize = true;
                l.Location = new Point(26, 60 + i * 62);
                Controls.Add(l);

                Label v = new Label();
                v.Name = "v" + i;
                v.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
                v.ForeColor = Color.FromArgb(30, 90, 160);
                v.AutoSize = true;
                v.Location = new Point(26, 82 + i * 62);
                Controls.Add(v);
            }

            Label sub = new Label();
            sub.Text = "业务员业绩排行";
            sub.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            sub.ForeColor = Color.FromArgb(30, 90, 160);
            sub.AutoSize = true;
            sub.Location = new Point(26, 310);
            Controls.Add(sub);

            DataGridView grid = new DataGridView();
            grid.Location = new Point(26, 340);
            grid.Size = new Size(840, 190);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoGenerateColumns = true;
            grid.BackgroundColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(grid);

            Load += delegate { RefreshStats(grid); };
        }

        private void RefreshStats(DataGridView grid)
        {
            try
            {
                int house = Scalar("SELECT COUNT(*) FROM dbo.House");
                int houseDz = Scalar("SELECT COUNT(*) FROM dbo.House WHERE HouseStatus = N'待租'");
                int houseDs = Scalar("SELECT COUNT(*) FROM dbo.House WHERE HouseStatus = N'待售'");
                int houseYz = Scalar("SELECT COUNT(*) FROM dbo.House WHERE HouseStatus = N'已租'");
                int houseYs = Scalar("SELECT COUNT(*) FROM dbo.House WHERE HouseStatus = N'已售'");
                int cust = Scalar("SELECT COUNT(*) FROM dbo.Customer");
                int contract = Scalar("SELECT COUNT(*) FROM dbo.Contract");
                decimal deal = Decimal("SELECT ISNULL(SUM(DealPrice), 0) FROM dbo.Contract");
                decimal comm = Decimal("SELECT ISNULL(SUM(CommMoney), 0) FROM dbo.Commission");
                decimal commYs = Decimal("SELECT ISNULL(SUM(CommMoney), 0) FROM dbo.Commission WHERE Status = N'已收'");
                decimal commWs = Decimal("SELECT ISNULL(SUM(CommMoney), 0) FROM dbo.Commission WHERE Status = N'未收'");

                SetValue("v0", string.Format("{0} / {1} / {2} / {3} / {4}", house, houseDz, houseDs, houseYz, houseYs));
                SetValue("v1", cust.ToString());
                SetValue("v2", string.Format("{0} / ¥{1:N2}", contract, deal));
                SetValue("v3", string.Format("¥{0:N2} / ¥{1:N2} / ¥{2:N2}", comm, commYs, commWs));

                DataTable dt = DBHelper.ExecuteDataTable(
                    "SELECT u.RealName AS 业务员, " +
                    "(SELECT COUNT(*) FROM dbo.VisitRecord v WHERE v.UserId = u.UserId) AS 带看次数, " +
                    "(SELECT COUNT(*) FROM dbo.Contract c WHERE c.UserId = u.UserId) AS 成交单数, " +
                    "(SELECT ISNULL(SUM(cc.CommMoney), 0) FROM dbo.Commission cc " +
                    " JOIN dbo.Contract c2 ON c2.ContractId = cc.ContractId " +
                    " WHERE c2.UserId = u.UserId) AS 佣金合计 " +
                    "FROM dbo.Users u WHERE u.Role = N'业务员' ORDER BY 佣金合计 DESC");
                grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("统计失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int Scalar(string sql)
        {
            object o = DBHelper.ExecuteScalar(sql);
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        private decimal Decimal(string sql)
        {
            object o = DBHelper.ExecuteScalar(sql);
            return o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o);
        }

        private void SetValue(string name, string text)
        {
            foreach (Control c in Controls)
            {
                if (c.Name == name) c.Text = text;
            }
        }
    }
}
