using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Exceptions;
using Service.Services.IServices;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using Domain.Dtos;
namespace Service.Services
{
    public class TourService : ITourService
    {
        private readonly IUnitOfWork _unit;

        public TourService(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public void Create(Tour tour)
        {
            Validate(tour);
            tour.Name = tour.Name.Trim();
            tour.Destination = tour.Destination.Trim();

            _unit.TourRepository.Create(tour);
            _unit.SaveChanges();
        }

        public List<Tour> GetAll()
        {
            return _unit.TourRepository.GetAll();
        }

        public Tour GetById(int id)
        {
            var tour = _unit.TourRepository.GetById(id);
            if (tour is null)
                throw new NotFoundException($"{id} ID-li tur tapılmadı");

            return tour;
        }

        public void Update(int id, Tour tour)
        {
            var existing = GetById(id);
            Validate(tour);

            int booked = _unit.BookingRepository.GetActiveSeatCount(id);
            if (tour.Capacity < booked)
                throw new ValidationException($"Tutum {booked}-dən az ola bilməz, artıq {booked} yer tutulub");

            existing.Name = tour.Name.Trim();
            existing.Destination = tour.Destination.Trim();
            existing.StartDate = tour.StartDate;
            existing.Price = tour.Price;
            existing.Capacity = tour.Capacity;

            _unit.SaveChanges();
        }

        public void Delete(int id)
        {
            var tour = GetById(id);
            if (_unit.BookingRepository.AnyByTour(id))
                throw new TourHasBookingsException("Bu turun rezervasiyaları var, silmək olmaz");

            _unit.TourRepository.Delete(tour);
            _unit.SaveChanges();
        }
        public int GetAvailableSeats(int tourId)
        {
            var tour = GetById(tourId);      
          return tour.Capacity-_unit.BookingRepository.GetActiveSeatCount(tourId);
        }
        public List<Tour> SearchTours(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ValidationException("Axtarış mətni boş ola bilməz");
            return _unit.TourRepository.SearchTours(keyword.Trim());
        }
  
public List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice,
    DateTime? startFrom, DateTime? startTo, bool ascending)
        {
            if (minPrice > maxPrice)
                throw new ValidationException("Minimum qiymət maksimumdan böyük ola bilməz");

            if (startFrom > startTo)
                throw new ValidationException("Başlanğıc tarix son tarixdən böyük ola bilməz");

            return _unit.TourRepository.Filter(destination?.Trim(), minPrice, maxPrice,
                startFrom, startTo, ascending);
        }
        public List<TourBookedSeats> GetMostBookedTours(int topCount)
        {
            if (topCount <= 0)
                throw new ValidationException("Say müsbət olmalıdır");

            return _unit.TourRepository.GetMostBooked(topCount);
        }
        private static void Validate(Tour tour)
        {
            if (string.IsNullOrWhiteSpace(tour.Name))
                throw new ValidationException("Turun adı boş ola bilməz");
            if (string.IsNullOrWhiteSpace(tour.Destination))
                throw new ValidationException("İstiqamət boş ola bilməz");
            if (tour.Price <= 0)
                throw new ValidationException("Qiymət müsbət olmalıdır");
            if (tour.Capacity <= 0)
                throw new ValidationException("Tutum müsbət olmalıdır");
            if (tour.Name.Trim().Length > 150)
                throw new ValidationException("Turun adı 150 simvoldan uzun ola bilməz");
            if (tour.Destination.Trim().Length > 100)
                throw new ValidationException("İstiqamət 100 simvoldan uzun ola bilməz");
        }
    }
}
