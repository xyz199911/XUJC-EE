using System.Drawing;
using System.IO;

namespace HouseAgentSystem.UI
{
    /// <summary>
    /// 从 exe 同级的 Resources 目录加载按钮图标。
    /// 图片缺失时返回 null，界面自动回退为纯文字按钮，不影响运行。
    /// </summary>
    public static class AppIcons
    {
        private static string ResourceDir
        {
            get { return Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources"); }
        }

        /// <summary>按文件名加载原尺寸图片。</summary>
        public static Image Load(string fileName)
        {
            try
            {
                string path = Path.Combine(ResourceDir, fileName);
                if (File.Exists(path)) return Image.FromFile(path);
            }
            catch { }
            return null;
        }

        /// <summary>按文件名加载并缩放到指定正方形尺寸。</summary>
        public static Image Load(string fileName, int size)
        {
            Image img = Load(fileName);
            if (img == null) return null;
            return new Bitmap(img, new Size(size, size));
        }
    }
}
