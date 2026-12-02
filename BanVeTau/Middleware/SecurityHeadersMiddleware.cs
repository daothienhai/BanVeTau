namespace BanVeTau.Middleware
{
    /// <summary>
    /// Middleware tự viết: thêm các HTTP header bảo mật cơ bản vào mọi response.
    /// - X-Content-Type-Options: chặn trình duyệt tự đoán kiểu nội dung (MIME sniffing)
    /// - X-Frame-Options: chặn nhúng trang vào iframe (chống Clickjacking)
    /// - Referrer-Policy: hạn chế lộ URL khi chuyển sang trang khác
    /// </summary>
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers["X-Content-Type-Options"] = "nosniff";
                headers["X-Frame-Options"] = "DENY";
                headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                return Task.CompletedTask;
            });
            await _next(context);
        }
    }

    public static class SecurityHeadersMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
            app.UseMiddleware<SecurityHeadersMiddleware>();
    }
}
