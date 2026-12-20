using Domain.Enums;

namespace Domain.Models
{
    public class Booking : BaseEntity
    {
        public int TourId { get; set; }
        public Tour Tour { get; set; } = null!;

        public string CustomerName { get; set; } = string.Empty;
        public int SeatCount { get; set; }
        public decimal TotalPrice { get; set; }      // müştərinin ödədiyi məbləğ: alındığı andakı qiymətlə
        public BookingStatus Status { get; set; } = BookingStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}