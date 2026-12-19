using Domain.Models;
using Domain.Enums;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
        void Create(Booking booking);
        List<Booking> GetAll();
        Booking GetById(int id);
        void Update(int id, Booking booking);
        void Delete(int id);
        bool CancelBooking(int bookingId);

        List<Booking> GetBookingsByTour(int tourId);
        List<Booking> SearchBookings(string customerName);
        List<Booking> FilterBookings(BookingStatus? status, DateTime? createdFrom, DateTime? createdTo, bool ascending);
    }
}
