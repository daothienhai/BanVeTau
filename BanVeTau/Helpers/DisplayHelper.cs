using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace BanVeTau.Helpers
{
    /// <summary>Các hàm định dạng hiển thị dùng chung trong View.</summary>
    public static class DisplayHelper
    {
        private static readonly CultureInfo Vi = new("vi-VN");

        public static string Money(decimal value) => value.ToString("N0", Vi) + " đ";

        public static string DateTimeText(DateTime value) => value.ToString("dd/MM/yyyy HH:mm");

        public static string DateText(DateTime value) => value.ToString("dd/MM/yyyy");

        public static string Duration(DateTime from, DateTime to)
        {
            var span = to - from;
            return $"{(int)span.TotalHours} giờ {span.Minutes:00} phút";
        }

        /// <summary>Lấy tên hiển thị [Display(Name=...)] của giá trị enum.</summary>
        public static string EnumName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
        }
    }
}
