using System.ComponentModel.DataAnnotations;

namespace BanVeTau.Models.Entities
{
    /// <summary>Ga tàu</summary>
    public class Station
    {
        public int Id { get; set; }

        [Required, StringLength(10)]
        public string Code { get; set; } = string.Empty;   // VD: HNO, SGO

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;   // VD: Ga Hà Nội

        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Address { get; set; }

        // Các tuyến xuất phát / kết thúc tại ga này
        public ICollection<TrainRoute> DepartureRoutes { get; set; } = new List<TrainRoute>();
        public ICollection<TrainRoute> ArrivalRoutes { get; set; } = new List<TrainRoute>();
    }
}
