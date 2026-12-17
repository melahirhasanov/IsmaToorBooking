using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services;
using Service.Services.IServices;
using ToorBooking.Helpers;

namespace ToorBooking.Controllers
{
    internal class BookingController
    {
        private readonly IBookingService _bookingService;

        public BookingController(IUnitOfWork unit)
        {
            _bookingService = new BookingService(unit);
        }

        public void Create() => Execute(() =>
        {
            int tourId = ConsoleInput.ReadInt("Turun Id-sini daxil edin:");
            string customerName = ConsoleInput.ReadText("Müştərinin adını daxil edin:");
            int seatCount = ConsoleInput.ReadInt("Yer sayını daxil edin:");

            _bookingService.Create(new Booking
            {
                TourId = tourId,
                CustomerName = customerName,
                SeatCount = seatCount
            });

            ConsoleColorHelper.Green(ResponseMessage.BookingCreated);
        });

        public void GetAll() => Execute(() =>
        {
            var bookings = _bookingService.GetAll();
            if (bookings.Count == 0)
            {
                ConsoleColorHelper.Yellow(ResponseMessage.BookingListEmpty);
                return;
            }

            foreach (var booking in bookings)
                Show(booking);
        });

        public void GetById() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Rezervasiyanın Id-sini daxil edin:");
            Show(_bookingService.GetById(id));
        });

        public void Update() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Yenilənəcək rezervasiyanın Id-sini daxil edin:");
            var booking = _bookingService.GetById(id);
            Show(booking);
            ConsoleColorHelper.Yellow(ResponseMessage.KeepOldValueHint);

            int tourId = ConsoleInput.ReadInt($"Yeni turun Id-si ({booking.TourId}):", defaultValue: booking.TourId);
            string customerName = ConsoleInput.ReadText($"Yeni ad ({booking.CustomerName}):", booking.CustomerName);
            int seatCount = ConsoleInput.ReadInt($"Yeni yer sayı ({booking.SeatCount}):", defaultValue: booking.SeatCount);

            _bookingService.Update(id, new Booking
            {
                TourId = tourId,
                CustomerName = customerName,
                SeatCount = seatCount
            });

            ConsoleColorHelper.Green(ResponseMessage.BookingUpdated);
        });

        public void Delete() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Silinəcək rezervasiyanın Id-sini daxil edin:");
            Show(_bookingService.GetById(id));

            if (!ConsoleInput.Confirm(ResponseMessage.ConfirmDelete))
            {
                ConsoleColorHelper.Yellow(ResponseMessage.DeleteCancelled);
                return;
            }

            _bookingService.Delete(id);
            ConsoleColorHelper.Green(ResponseMessage.BookingDeleted);
        });
        public void Cancel() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Ləğv ediləcək rezervasiyanın Id-sini daxil edin:");

            if (_bookingService.CancelBooking(id))
                ConsoleColorHelper.Green(ResponseMessage.BookingCancelled);
            else
                ConsoleColorHelper.Yellow(ResponseMessage.BookingAlreadyCancelled);
        });

        private static void Show(Booking booking)
        {
            ConsoleColorHelper.Green(
                $"{booking.Id}. {booking.CustomerName} | Tur: {booking.Tour.Name} | Yer: {booking.SeatCount} | {booking.Status} | {booking.CreatedAt:dd.MM.yyyy HH:mm}");
        }

        private static void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (InputCancelledException ex)
            {
                ConsoleColorHelper.Yellow(ex.Message);
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }
    }
}