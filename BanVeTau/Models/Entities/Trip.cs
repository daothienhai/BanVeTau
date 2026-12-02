using System.ComponentModel.DataAnnotations;

namespace BanVeTau.Models.Entities
{
    /// <summary>
    /// Chuyến tàu = lịch trình cụ thể: tuyến nào, tàu nào, giờ đi/giờ đến, giá vé.
    /// </summary>
    public class Trip
    {
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string TripCode { get; set; } = string.Empty;  // VD: SE1-251201

        public int TrainRouteId { get; set; }
        public TrainRoute? TrainRoute { get; set; }

        public int TrainId { get; set; }
        public Train? Train { get; set; }

        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }

        public decimal TicketPrice { get; set; }

        public TripStatus Status { get; set; } = TripStatus.Open;

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
