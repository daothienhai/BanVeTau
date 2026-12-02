namespace BanVeTau.Constants
{
    /// <summary>
    /// Tên các vai trò (Role) trong hệ thống. Dùng hằng số để tránh gõ sai chuỗi.
    /// </summary>
    public static class AppRoles
    {
        public const string Admin = "Admin";        // Quản trị viên
        public const string Staff = "Staff";        // Nhân viên bán vé
        public const string Customer = "Customer";  // Khách hàng

        // Dùng cho [Authorize(Roles = ...)]
        public const string AdminOrStaff = Admin + "," + Staff;

        public static readonly string[] All = { Admin, Staff, Customer };

        public static string DisplayName(string role) => role switch
        {
            Admin => "Quản trị viên",
            Staff => "Nhân viên bán vé",
            Customer => "Khách hàng",
            _ => role
        };
    }
}
