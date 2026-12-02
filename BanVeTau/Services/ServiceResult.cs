namespace BanVeTau.Services
{
    /// <summary>
    /// Kết quả trả về từ tầng Service: thành công hay thất bại kèm thông báo.
    /// Giúp Controller không phải bắt exception cho các lỗi nghiệp vụ thông thường.
    /// </summary>
    public class ServiceResult
    {
        public bool Succeeded { get; protected init; }
        public string Message { get; protected init; } = string.Empty;

        public static ServiceResult Success(string message = "Thao tác thành công.") =>
            new() { Succeeded = true, Message = message };

        public static ServiceResult Fail(string message) =>
            new() { Succeeded = false, Message = message };
    }

    /// <summary>Kết quả có kèm dữ liệu (VD: vé vừa đặt).</summary>
    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; private init; }

        public static ServiceResult<T> Success(T data, string message = "Thao tác thành công.") =>
            new() { Succeeded = true, Message = message, Data = data };

        public static new ServiceResult<T> Fail(string message) =>
            new() { Succeeded = false, Message = message };
    }
}
