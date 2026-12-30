namespace HouseAgentSystem.Model
{
    /// <summary>当前登录用户信息。</summary>
    public static class Session
    {
        public static int UserId { get; set; }
        public static string UserName { get; set; }
        public static string RealName { get; set; }
        public static string Role { get; set; }

        public static bool IsAdmin
        {
            get { return Role == "管理员"; }
        }
    }
}
