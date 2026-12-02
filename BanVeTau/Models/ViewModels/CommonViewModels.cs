namespace BanVeTau.Models.ViewModels
{
    /// <summary>Định dạng JSON thống nhất trả về cho các lời gọi Ajax (theo ví dụ Bài 7).</summary>
    public class JsonResponseViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
    }

    /// <summary>Một dòng trong danh sách người dùng (trang quản trị)</summary>
    public class UserItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool IsLocked { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public int StatusCode { get; set; } = 500;
        public string Title { get; set; } = "Đã xảy ra lỗi";
        public string Message { get; set; } = "Hệ thống gặp sự cố khi xử lý yêu cầu. Vui lòng thử lại sau.";
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
