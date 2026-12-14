using Domain.Enums;

namespace Domain.Models
{
    public class Booking : BaseEntity
    {
        public int TourId { get; set; }
        public ICollection<Tour> Tours { get; set; } = new List<Tour>();

        public string CustomerName { get; set; } = string.Empty;
        public int SeatCount { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}