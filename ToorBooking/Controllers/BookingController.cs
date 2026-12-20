using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services;
using Service.Services.IServices;
using ToorBooking.Helpers;
using Domain.Enums;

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
            int tourId = ConsoleInput.ReadInt("Turun Id-sini daxil edin:", _bookingService.CheckTourForBooking);
            string customerName = ConsoleInput.ReadText("Müştərinin adını daxil edin:", validate: _bookingService.CheckCustomerName);
            int seatCount = ConsoleInput.ReadInt("Yer sayını daxil edin:", seats => _bookingService.CheckSeatCount(tourId, seats));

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
            ShowList(_bookingService.GetAll(), ResponseMessage.BookingListEmpty);
        });

        public void GetById() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Rezervasiyanın Id-sini daxil edin:", id => _bookingService.GetById(id));
            Show(_bookingService.GetById(id));
        });

        public void Update() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Yenilənəcək rezervasiyanın Id-sini daxil edin:", _bookingService.CheckBookingEditable);
            var booking = _bookingService.GetById(id);
            Show(booking);
            ConsoleColorHelper.Yellow(ResponseMessage.KeepOldValueHint);

            string customerName = ConsoleInput.ReadText($"Yeni ad ({booking.CustomerName}):", booking.CustomerName, _bookingService.CheckCustomerName);
            int seatCount = ConsoleInput.ReadInt($"Yeni yer sayı ({booking.SeatCount}):", seats => _bookingService.CheckSeatCount(booking.TourId, seats, id), booking.SeatCount);

            _bookingService.Update(id, new Booking
            {
                TourId = booking.TourId,
                CustomerName = customerName,
                SeatCount = seatCount
            });

            ConsoleColorHelper.Green(ResponseMessage.BookingUpdated);
        });

        public void Delete() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Silinəcək rezervasiyanın Id-sini daxil edin:", id => _bookingService.GetById(id));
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
            int id = ConsoleInput.ReadInt("Ləğv ediləcək rezervasiyanın Id-sini daxil edin:", id => _bookingService.GetById(id));

            if (_bookingService.CancelBooking(id))
                ConsoleColorHelper.Green(ResponseMessage.BookingCancelled);
            else
                ConsoleColorHelper.Yellow(ResponseMessage.BookingAlreadyCancelled);
        });
        public void GetByTour() => Execute(() =>
        {
            int tourId = ConsoleInput.ReadInt("Turun Id-sini daxil edin:");
            ShowList(_bookingService.GetBookingsByTour(tourId), ResponseMessage.BookingNotFound);
        });

        public void Search() => Execute(() =>
        {
            string customerName = ConsoleInput.ReadText("Müştərinin adını və ya bir hissəsini daxil edin:");
            ShowList(_bookingService.SearchBookings(customerName), ResponseMessage.BookingNotFound);
        });
        private static void ShowList(List<Booking> bookings, string emptyMessage)
        {
            if (bookings.Count == 0)
            {
                ConsoleColorHelper.Yellow(emptyMessage);
                return;
            }

            foreach (var booking in bookings)
                Show(booking);
        }
        public void Filter() => Execute(() =>
        {
            ConsoleColorHelper.Yellow("Meyar istəmirsinizsə, boş buraxıb Enter basın.");
            BookingStatus? status = ConsoleInput.ReadOptionalStatus();
            DateTime? createdFrom = ConsoleInput.ReadOptionalDate("Bu tarixdən (gün.ay.il):");
            DateTime? createdTo = ConsoleInput.ReadOptionalDate("Bu tarixədək (gün.ay.il):");
            bool ascending = ConsoleInput.ReadSortOrder();

            var bookings = _bookingService.FilterBookings(status, createdFrom, createdTo, ascending);

            ShowList(bookings, ResponseMessage.BookingNotFound);
        });
        private static void Show(Booking booking)
        {
            ConsoleColorHelper.Green(
                $"{booking.Id}. {booking.CustomerName} | Tur: {booking.Tour.Name} | Yer: {booking.SeatCount} | Məbləğ: {booking.TotalPrice:0.00} AZN | {booking.Status} | {booking.CreatedAt:dd.MM.yyyy HH:mm}");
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