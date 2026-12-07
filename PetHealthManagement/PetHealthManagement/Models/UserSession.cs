namespace PetHealthManagement.Models
{
    /// <summary>
    /// Lưu thông tin phiên đăng nhập hiện tại để dùng chung giữa các Form.
    /// </summary>
    public static class UserSession
    {
        public static string Username { get; private set; } = string.Empty;
        public static string FullName { get; private set; } = string.Empty;
        public static string Role { get; private set; } = string.Empty;
        public static bool IsAuthenticated => !string.IsNullOrWhiteSpace(Username);

        public static void SignIn(string username, string fullName, string role)
        {
            Username = username;
            FullName = fullName;
            Role = role;
        }

        public static void SignOut()
        {
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
        }
    }
}
