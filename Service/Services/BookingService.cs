using Domain.Enums;
using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers;
using Service.Helpers.Exceptions;
using Service.Services.IServices;
using System;
using System.Collections.Generic;

namespace Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unit;

        public BookingService(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public void Create(Booking booking)
        {
            booking.CustomerName = TextHelper.Normalize(booking.CustomerName);
            CheckTourForBooking(booking.TourId);
            CheckCustomerName(booking.CustomerName);
            CheckSeatCount(booking.TourId, booking.SeatCount);
            var tour = GetTour(booking.TourId);

            booking.Status = BookingStatus.Active;
            booking.CreatedAt = DateTime.Now;
            booking.TotalPrice = booking.SeatCount * tour.Price;

            _unit.BookingRepository.Create(booking);
            _unit.SaveChanges();
        }

        public List<Booking> GetAll()
        {
            return _unit.BookingRepository.GetAll("Tour");
        }

        public Booking GetById(int id)
        {
            var booking = _unit.BookingRepository.GetById(id, "Tour");
            if (booking is null)
                throw new NotFoundException($"{id} ID-li rezervasiya tapılmadı");

            return booking;
        }

        public void Update(int id, Booking booking)
        {
            CheckBookingEditable(id);
            var existing = GetById(id);

            if (booking.TourId != existing.TourId)
                throw new ValidationException("Rezervasiyanın turunu dəyişmək olmaz. Başqa tur üçün yeni rezervasiya yaradın");

            booking.CustomerName = TextHelper.Normalize(booking.CustomerName);
            CheckCustomerName(booking.CustomerName);
            CheckSeatCount(existing.TourId, booking.SeatCount, existing.Id);
            var tour = GetTour(existing.TourId);

            existing.TotalPrice = CalculateNewTotal(existing, booking.SeatCount, tour.Price);
            existing.CustomerName = booking.CustomerName;
            existing.SeatCount = booking.SeatCount;

            _unit.SaveChanges();
        }

        public void Delete(int id)
        {
            var booking = GetById(id);
            _unit.BookingRepository.Delete(booking);
            _unit.SaveChanges();
        }

        private static decimal CalculateNewTotal(Booking existing, int newSeatCount, decimal currentPrice)
        {
            int addedSeats = newSeatCount - existing.SeatCount;

            if (addedSeats > 0)
                return existing.TotalPrice + addedSeats * currentPrice;

            if (addedSeats < 0)
            {
                decimal pricePerSeat = existing.TotalPrice / existing.SeatCount;
                return Math.Round(pricePerSeat * newSeatCount, 2);
            }

            return existing.TotalPrice;
        }

        private static bool HasStarted(Tour tour) => tour.StartDate.Date < DateTime.Today;

        private Tour GetTour(int tourId)
        {
            var tour = _unit.TourRepository.GetById(tourId);
            if (tour is null)
                throw new NotFoundException($"{tourId} ID-li tur tapılmadı");

            return tour;
        }

        private void CheckCapacity(Tour tour, int requestedSeats, int? excludeBookingId = null)
        {
            int booked = _unit.BookingRepository.GetActiveSeatCount(tour.Id, excludeBookingId);
            int available = tour.Capacity - booked;

            if (requestedSeats > available)
                throw new CapacityExceededException(
                    $"Kifayət qədər yer yoxdur. Boş yer: {available}, istənilən: {requestedSeats}");
        }
        public bool CancelBooking(int bookingId)
        {
            var booking = GetById(bookingId);
            if (booking.Status == BookingStatus.Cancelled)
                return false;

            booking.Status = BookingStatus.Cancelled;
            _unit.SaveChanges();
            return true;
        }
        public List<Booking> GetBookingsByTour(int tourId) { 
        GetTour(tourId);
            return _unit.BookingRepository.GetByTour(tourId);
        }
        public List<Booking> SearchBookings(string customerName)
{
    if (string.IsNullOrWhiteSpace(customerName))
        throw new ValidationException("Axtarış mətni boş ola bilməz");

    return _unit.BookingRepository.SearchByCustomer(customerName.Trim());
}
        public List<Booking> FilterBookings(BookingStatus? status, DateTime? createdFrom, DateTime? createdTo, bool ascending)
        {
            if (createdFrom > createdTo)
                throw new ValidationException("Başlanğıc tarix son tarixdən böyük ola bilməz");

            return _unit.BookingRepository.Filter(status, createdFrom, createdTo, ascending);
        }
        public void CheckTourForBooking(int tourId)
        {
            var tour = GetTour(tourId);

            if (HasStarted(tour))
                throw new ValidationException("Tur artıq başlayıb, rezervasiya etmək olmaz");

            int available = tour.Capacity - _unit.BookingRepository.GetActiveSeatCount(tourId);
            if (available <= 0)
                throw new CapacityExceededException("Bu turda boş yer qalmayıb");
        }

        public void CheckBookingEditable(int bookingId)
        {
            var booking = GetById(bookingId);

            if (booking.Status == BookingStatus.Cancelled)
                throw new ValidationException("Ləğv edilmiş rezervasiyanı yeniləmək olmaz");
        }

        public void CheckCustomerName(string customerName)
        {
            customerName = TextHelper.Normalize(customerName);

            if (customerName.Length == 0)
                throw new ValidationException("Müştərinin adı boş ola bilməz");
            if (customerName.Length > 100)
                throw new ValidationException("Müştərinin adı 100 simvoldan uzun ola bilməz");
            if (!TextHelper.IsValidName(customerName))
                throw new ValidationException("Müştərinin adında yalnız hərflər, boşluq, \"-\" və \"'\" ola bilər");
        }

        public void CheckSeatCount(int tourId, int seatCount, int? bookingId = null)
        {
            if (seatCount <= 0)
                throw new ValidationException("Yer sayı müsbət tam ədəd olmalıdır");

            var tour = GetTour(tourId);

            if (bookingId is not null)
            {
                var existing = GetById(bookingId.Value);
                if (seatCount > existing.SeatCount && HasStarted(tour))
                    throw new ValidationException("Tur artıq başlayıb, yer sayını artırmaq olmaz");
            }

            CheckCapacity(tour, seatCount, bookingId);
        }
    }
}