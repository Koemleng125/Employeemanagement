using EmployeeMNM.Models;

namespace EmployeeMNM.Utils
{
    /// <summary>
    /// Holds the currently logged-in user for the session.
    /// Simple static class — no persistence needed.
    /// </summary>
    public static class SessionManager
    {
        public static User CurrentUser { get; private set; }

        public static void Login(User user) => CurrentUser = user;
        public static void Logout() => CurrentUser = null;
        public static bool IsLoggedIn => CurrentUser != null;
        public static bool IsAdmin => CurrentUser?.Role == "Admin";
        public static bool IsManager => CurrentUser?.Role == "Manager" || IsAdmin;
    }
}
