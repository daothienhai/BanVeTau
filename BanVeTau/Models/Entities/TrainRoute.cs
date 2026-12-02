using System.ComponentModel.DataAnnotations;

namespace BanVeTau.Models.Entities
{
    /// <summary>
    /// Tuyến tàu: đi từ ga A đến ga B.
    /// (Đặt tên TrainRoute để không trùng với thuộc tính [Route] của ASP.NET Core)
    /// </summary>
    public class TrainRoute
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Code { get; set; } = string.Empty;   // VD: HN-SG

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;   // VD: Hà Nội - Sài Gòn

        public int DepartureStationId { get; set; }
        public Station? DepartureStation { get; set; }

        public int ArrivalStationId { get; set; }
        public Station? ArrivalStation { get; set; }

        [Range(1, 5000)]
        public int DistanceKm { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
}
