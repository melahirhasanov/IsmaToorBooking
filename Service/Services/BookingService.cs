using Domain.Enums;
using Domain.Models;
using Repository.Repositories.IRepositories;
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
            Validate(booking);
            var tour = GetTour(booking.TourId);
            CheckCapacity(tour, booking.SeatCount);

            booking.CustomerName = booking.CustomerName.Trim();
            booking.Status = BookingStatus.Active;
            booking.CreatedAt = DateTime.Now;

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
            var existing = GetById(id);
            Validate(booking);
            var tour = GetTour(booking.TourId);

            if (existing.Status == BookingStatus.Active)
                CheckCapacity(tour, booking.SeatCount, existing.Id);

            existing.TourId = booking.TourId;
            existing.CustomerName = booking.CustomerName.Trim();
            existing.SeatCount = booking.SeatCount;

            _unit.SaveChanges();
        }

        public void Delete(int id)
        {
            var booking = GetById(id);
            _unit.BookingRepository.Delete(booking);
            _unit.SaveChanges();
        }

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
                return false;                            // artıq ləğv edilib, heç nə dəyişmə

            booking.Status = BookingStatus.Cancelled;
            _unit.SaveChanges();
            return true;                                 // indi ləğv etdik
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
        private static void Validate(Booking booking)
        {
            if (string.IsNullOrWhiteSpace(booking.CustomerName))
                throw new ValidationException("Müştərinin adı boş ola bilməz");

            if (booking.SeatCount <= 0)
                throw new ValidationException("Yer sayı müsbət tam ədəd olmalıdır");
            if (booking.CustomerName.Trim().Length > 100)
                throw new ValidationException("Müştərinin adı 100 simvoldan uzun ola bilməz");
        }
    }
}