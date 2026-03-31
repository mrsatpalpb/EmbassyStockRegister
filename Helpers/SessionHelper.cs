using EmbassyStockRegister.Models;

namespace EmbassyStockRegister.Helpers
{
    public static class SessionHelper
    {
        public static User? CurrentUser { get; set; }
        public static string CurrentUsername => CurrentUser?.FullName ?? "Unknown";
        public static bool IsAdmin => CurrentUser?.Role == "Admin";
    }
}
