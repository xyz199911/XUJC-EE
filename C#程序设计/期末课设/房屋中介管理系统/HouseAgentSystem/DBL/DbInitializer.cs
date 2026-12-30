using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace HouseAgentSystem.DBL
{
    /// <summary>
    /// 数据库自初始化器：程序启动时自动完成「建库 → 建表 → 加约束 → 填演示数据」。
    /// 目的：整个项目拷贝到任何一台装了 VS2022（含 LocalDB）的电脑上都能直接运行，
    /// 无需手动附加 mdf / ldf，也无需手动执行建表脚本。
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>从连接串里解析出服务器名；配置缺失时回退到 LocalDB。</summary>
        private static string GetServer()
        {
            try
            {
                string cs = ConfigurationManager.ConnectionStrings["HouseAgentDB"].ConnectionString;
                SqlConnectionStringBuilder b = new SqlConnectionStringBuilder(cs);
                if (!string.IsNullOrEmpty(b.DataSource)) return b.DataSource;
            }
            catch { }
            return @"(LocalDB)\MSSQLLocalDB";
        }

        /// <summary>确保数据库就绪。返回 true 表示成功，false 时 error 里有原因。</summary>
        public static bool Ensure(out string error)
        {
            error = null;
            string server = GetServer();
            string masterConn = "Data Source=" + server + ";Initial Catalog=master;Integrated Security=True;Connect Timeout=5";

            // 1. 先试着连一次；连不上就尝试启动/创建 LocalDB 实例
            if (!TryPing(masterConn))
            {
                TryStartLocalDb(server);
                if (!TryPing(masterConn))
                {
                    error = "无法连接数据库实例 " + server + "。\n\n请确认已安装 Visual Studio 的" +
                            "“数据存储和处理”工作负荷（其中包含 SQL Server LocalDB）。";
                    return false;
                }
            }

            // 2. 执行内嵌初始化脚本（按 GO 分批）
            try
            {
                string script = ReadEmbeddedScript();
                ExecuteScript(masterConn, script);
            }
            catch (Exception ex)
            {
                error = "数据库初始化失败：" + ex.Message;
                return false;
            }

            // 3. 复核 8 张表
            try
            {
                string dbConn = "Data Source=" + server + ";Initial Catalog=HouseAgentDB;Integrated Security=True;Connect Timeout=5";
                using (SqlConnection conn = new SqlConnection(dbConn))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM sys.tables", conn))
                {
                    conn.Open();
                    int n = Convert.ToInt32(cmd.ExecuteScalar());
                    if (n < 8)
                    {
                        error = "数据库已创建，但表数量不足（预期 8，实际 " + n + "）。";
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                error = "数据库核验失败：" + ex.Message;
                return false;
            }

            return true;
        }

        private static bool TryPing(string conn)
        {
            try
            {
                using (SqlConnection c = new SqlConnection(conn))
                {
                    c.Open();
                }
                return true;
            }
            catch { return false; }
        }

        private static void TryStartLocalDb(string server)
        {
            try
            {
                string exe = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    @"Microsoft SQL Server\150\Tools\Binn\SqlLocalDB.exe");
                if (!File.Exists(exe))
                {
                    exe = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                        @"Microsoft SQL Server\150\Tools\Binn\SqlLocalDB.exe");
                }
                if (!File.Exists(exe)) return;

                string instance = server;
                int i = instance.IndexOf('\\');
                if (i >= 0) instance = instance.Substring(i + 1);

                RunHidden(exe, "start " + instance);
            }
            catch { }
        }

        private static void RunHidden(string exe, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo(exe, args);
            psi.CreateNoWindow = true;
            psi.UseShellExecute = false;
            psi.WindowStyle = ProcessWindowStyle.Hidden;
            using (Process p = Process.Start(psi)) { }
        }

        private static string ReadEmbeddedScript()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            string name = "HouseAgentSystem.HouseAgentDB.sql";
            using (Stream s = asm.GetManifestResourceStream(name))
            {
                if (s == null)
                {
                    // 兜底：按“以 .sql 结尾”的资源名找
                    foreach (string n in asm.GetManifestResourceNames())
                    {
                        if (n.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
                        {
                            using (Stream s2 = asm.GetManifestResourceStream(n))
                            using (StreamReader r = new StreamReader(s2, System.Text.Encoding.UTF8))
                            {
                                return r.ReadToEnd();
                            }
                        }
                    }
                    throw new InvalidOperationException("找不到内嵌的建库脚本资源。");
                }
                using (StreamReader r = new StreamReader(s, System.Text.Encoding.UTF8))
                {
                    return r.ReadToEnd();
                }
            }
        }

        private static void ExecuteScript(string conn, string script)
        {
            // 按“单独成行的 GO”切分批次；其余行原样拼接
            string normalized = script.Replace("\r\n", "\n").Replace("\r", "\n");
            var batches = new System.Collections.Generic.List<string>();
            var cur = new System.Text.StringBuilder();
            foreach (string line in normalized.Split('\n'))
            {
                string t = line.Trim();
                if (t.Equals("GO", StringComparison.OrdinalIgnoreCase))
                {
                    if (cur.Length > 0) { batches.Add(cur.ToString()); cur.Clear(); }
                    continue;
                }
                cur.AppendLine(line);
            }
            if (cur.Length > 0) batches.Add(cur.ToString());

            using (SqlConnection c = new SqlConnection(conn))
            {
                c.Open();
                foreach (string b in batches)
                {
                    if (b.Trim().Length == 0) continue;
                    using (SqlCommand cmd = new SqlCommand(b, c))
                    {
                        cmd.CommandTimeout = 120;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
