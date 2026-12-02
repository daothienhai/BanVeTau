using System.ComponentModel.DataAnnotations;

namespace BanVeTau.Models.Entities
{
    /// <summary>Đoàn tàu (VD: SE1, SE3...)</summary>
    public class Train
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Tổng số ghế của tàu. Ghế được đánh số từ 1 đến TotalSeats.</summary>
        [Range(10, 500)]
        public int TotalSeats { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
}
