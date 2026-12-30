using System;
using System.Drawing;
using System.Windows.Forms;
using HouseAgentSystem.BLL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>登录窗体：非空校验 + 图形验证码 + 数据库账号密码校验，通过后打开主窗体。</summary>
    public class FrmLogin : Form
    {
        private TextBox txtUser;
        private TextBox txtPwd;
        private TextBox txtCode;
        private PictureBox picCode;
        private string validCode = "";

        public FrmLogin()
        {
            Text = "房屋中介管理系统 - 登录";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(430, 340);
            Font = new Font("微软雅黑", 10F);
            BackColor = Color.White;

            Label title = new Label();
            title.Text = "房屋中介管理系统";
            title.Font = new Font("微软雅黑", 18F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 90, 160);
            title.AutoSize = true;
            title.Location = new Point(112, 28);
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = "HouseAgentDB  ·  (LocalDB)\\MSSQLLocalDB";
            sub.ForeColor = Color.Gray;
            sub.Font = new Font("微软雅黑", 8F);
            sub.AutoSize = true;
            sub.Location = new Point(104, 72);
            Controls.Add(sub);

            Label lblU = new Label();
            lblU.Text = "用户名";
            lblU.AutoSize = true;
            lblU.Location = new Point(70, 110);
            Controls.Add(lblU);

            txtUser = new TextBox();
            txtUser.Location = new Point(146, 106);
            txtUser.Size = new Size(200, 28);
            txtUser.Text = "admin";
            Controls.Add(txtUser);

            Label lblP = new Label();
            lblP.Text = "密  码";
            lblP.AutoSize = true;
            lblP.Location = new Point(70, 152);
            Controls.Add(lblP);

            txtPwd = new TextBox();
            txtPwd.Location = new Point(146, 148);
            txtPwd.Size = new Size(200, 28);
            txtPwd.UseSystemPasswordChar = true;
            txtPwd.Text = "123456";
            Controls.Add(txtPwd);

            Label lblC = new Label();
            lblC.Text = "验证码";
            lblC.AutoSize = true;
            lblC.Location = new Point(70, 194);
            Controls.Add(lblC);

            txtCode = new TextBox();
            txtCode.Location = new Point(146, 190);
            txtCode.Size = new Size(90, 28);
            Controls.Add(txtCode);

            picCode = new PictureBox();
            picCode.Location = new Point(246, 190);
            picCode.Size = new Size(100, 28);
            picCode.BorderStyle = BorderStyle.FixedSingle;
            picCode.Cursor = Cursors.Hand;
            picCode.SizeMode = PictureBoxSizeMode.StretchImage;
            picCode.Click += delegate { validCode = CreateCode(picCode); };
            Controls.Add(picCode);

            Label lblTipCode = new Label();
            lblTipCode.Text = "看不清？点图片换一张";
            lblTipCode.ForeColor = Color.Gray;
            lblTipCode.Font = new Font("微软雅黑", 8F);
            lblTipCode.AutoSize = true;
            lblTipCode.Location = new Point(246, 222);
            Controls.Add(lblTipCode);

            Button btnLogin = new Button();
            btnLogin.Text = "登 录";
            btnLogin.Location = new Point(146, 250);
            btnLogin.Size = new Size(96, 34);
            btnLogin.BackColor = Color.FromArgb(30, 90, 160);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Click += new EventHandler(DoLogin);
            Controls.Add(btnLogin);

            Button btnExit = new Button();
            btnExit.Text = "退 出";
            btnExit.Location = new Point(250, 250);
            btnExit.Size = new Size(96, 34);
            btnExit.Click += delegate { Close(); };
            Controls.Add(btnExit);

            Label lblTip = new Label();
            lblTip.Text = "演示账号：admin / 123456　或　wangli / 123456";
            lblTip.ForeColor = Color.Gray;
            lblTip.Font = new Font("微软雅黑", 8F);
            lblTip.AutoSize = true;
            lblTip.Location = new Point(70, 296);
            Controls.Add(lblTip);

            AcceptButton = btnLogin;
            CancelButton = btnExit;
            Load += delegate { validCode = CreateCode(picCode); };
        }

        /// <summary>生成 4 位图形验证码并画到 PictureBox 上。</summary>
        private string CreateCode(PictureBox box)
        {
            string pool = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
            Random rnd = new Random();
            string code = "";
            for (int i = 0; i < 4; i++)
            {
                code += pool[rnd.Next(pool.Length)];
            }

            Bitmap bmp = new Bitmap(box.Width < 20 ? 100 : box.Width, box.Height < 20 ? 28 : box.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(245, 248, 252));
                // 干扰线
                for (int i = 0; i < 6; i++)
                {
                    Pen pen = new Pen(Color.FromArgb(rnd.Next(120, 200), rnd.Next(120, 200), rnd.Next(120, 200)));
                    int x1 = rnd.Next(bmp.Width), y1 = rnd.Next(bmp.Height);
                    int x2 = rnd.Next(bmp.Width), y2 = rnd.Next(bmp.Height);
                    g.DrawLine(pen, x1, y1, x2, y2);
                }
                // 噪点
                for (int i = 0; i < 30; i++)
                {
                    bmp.SetPixel(rnd.Next(bmp.Width), rnd.Next(bmp.Height),
                        Color.FromArgb(rnd.Next(100, 220), rnd.Next(100, 220), rnd.Next(100, 220)));
                }
                // 字符
                Font font = new Font("Arial", 15F, FontStyle.Bold);
                for (int i = 0; i < code.Length; i++)
                {
                    g.DrawString(code[i].ToString(), font,
                        new SolidBrush(Color.FromArgb(rnd.Next(20, 90), rnd.Next(30, 90), rnd.Next(60, 140))),
                        new PointF(6 + i * 24, rnd.Next(2, 6)));
                }
            }
            box.Image = bmp;
            return code;
        }

        private void DoLogin(object sender, EventArgs e)
        {
            // 一、账号、密码非空
            if (txtUser.Text.Trim().Length == 0)
            {
                MessageBox.Show("请输入用户名。", "提示");
                txtUser.Focus();
                return;
            }
            if (txtPwd.Text.Trim().Length == 0)
            {
                MessageBox.Show("请输入密码。", "提示");
                txtPwd.Focus();
                return;
            }
            // 二、验证码非空并比对
            if (txtCode.Text.Trim().Length == 0)
            {
                MessageBox.Show("请输入验证码。", "提示");
                txtCode.Focus();
                return;
            }
            if (!string.Equals(txtCode.Text.Trim(), validCode, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("验证码不正确。", "提示");
                txtCode.Clear();
                validCode = CreateCode(picCode);
                txtCode.Focus();
                return;
            }
            // 三、数据库校验
            UserService service = new UserService();
            User user = service.FindByLogin(txtUser.Text.Trim(), txtPwd.Text.Trim());
            if (service.LastError != null)
            {
                MessageBox.Show("数据库访问出错：" + service.LastError
                    + "\n\n确认 (LocalDB)\\MSSQLLocalDB 实例和 HouseAgentDB 是否在线。", "错误");
                return;
            }
            if (user == null)
            {
                MessageBox.Show("用户名或密码不正确。", "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 四、记录登录用户，打开主窗体
            Session.UserId = user.UserId;
            Session.UserName = user.UserName;
            Session.RealName = user.RealName;
            Session.Role = user.Role;
            new SysLogService().Write(user.UserId, "登录", "Users", "用户 " + user.UserName + " 登录系统");

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
