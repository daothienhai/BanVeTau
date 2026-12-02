using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BanVeTau.Models.Entities
{
    /// <summary>
    /// Người dùng hệ thống, kế thừa IdentityUser (có sẵn Email, PasswordHash, PhoneNumber...)
    /// và bổ sung thêm họ tên, ngày tạo.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = AppClock.Now;

        // Vé do khách hàng này đặt
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
