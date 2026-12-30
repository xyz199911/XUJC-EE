using System;
using System.Windows.Forms;
using HouseAgentSystem.DBL;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += delegate (object s, System.Threading.ThreadExceptionEventArgs e)
            {
                MessageBox.Show("程序异常：" + e.Exception.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += delegate (object s, UnhandledExceptionEventArgs e)
            {
                Exception ex = e.ExceptionObject as Exception;
                MessageBox.Show("程序异常：" + (ex == null ? "未知错误" : ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            // 首次运行：自动建库、建表、填演示数据（数据库不存在时才执行，可重复运行）
            string err;
            if (!DbInitializer.Ensure(out err))
            {
                MessageBox.Show(
                    "数据库初始化失败，程序可能无法使用。\n\n" + err,
                    "初始化失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            FrmLogin login = new FrmLogin();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FrmMain());
            }
        }
    }
}
