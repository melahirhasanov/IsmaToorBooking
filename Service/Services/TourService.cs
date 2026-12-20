using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers;
using Service.Helpers.Exceptions;
using Service.Services.IServices;
using System.Collections.Generic;
using Domain.Dtos;
namespace Service.Services
{
    public class TourService : ITourService
    {
        private const decimal MaxPrice = 1_000_000m;
        private const int MaxCapacity = 500;

        private readonly IUnitOfWork _unit;

        public TourService(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public void Create(Tour tour)
        {
            tour.Name = TextHelper.Normalize(tour.Name);
            tour.Destination = TextHelper.Normalize(tour.Destination);
            CheckName(tour.Name);
            CheckDestination(tour.Destination);
            CheckStartDate(tour.StartDate);
            CheckPrice(tour.Price);
            CheckCapacity(tour.Capacity);
            EnsureNotDuplicate(tour);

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
            tour.Name = TextHelper.Normalize(tour.Name);
            tour.Destination = TextHelper.Normalize(tour.Destination);
            CheckName(tour.Name);
            CheckDestination(tour.Destination);
            CheckStartDate(tour.StartDate, existing.StartDate);
            CheckPrice(tour.Price);
            CheckCapacity(tour.Capacity, id);
            EnsureNotDuplicate(tour, id);

            existing.Name = tour.Name;
            existing.Destination = tour.Destination;
            existing.StartDate = tour.StartDate;
            existing.Price = tour.Price;
            existing.Capacity = tour.Capacity;

            _unit.SaveChanges();
        }

        public void Delete(int id)
        {
            var tour = GetById(id);
            if (_unit.BookingRepository.AnyActiveByTour(id))
                throw new TourHasBookingsException("Bu turun aktiv rezervasiyaları var, silmək olmaz");

            foreach (var booking in _unit.BookingRepository.GetByTour(id))
                _unit.BookingRepository.Delete(booking);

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
        private void EnsureNotDuplicate(Tour tour, int? excludeId = null)
        {
            if (_unit.TourRepository.Exists(tour.Name, tour.Destination, tour.StartDate, excludeId))
                throw new ValidationException("Bu adda, istiqamətdə və tarixdə tur artıq mövcuddur");
        }

        public void CheckName(string name)
        {
            name = TextHelper.Normalize(name);
            if (name.Length == 0)
                throw new ValidationException("Turun adı boş ola bilməz");
            if (name.Length > 150)
                throw new ValidationException("Turun adı 150 simvoldan uzun ola bilməz");
        }

        public void CheckDestination(string destination)
        {
            destination = TextHelper.Normalize(destination);
            if (destination.Length == 0)
                throw new ValidationException("İstiqamət boş ola bilməz");
            if (destination.Length > 100)
                throw new ValidationException("İstiqamət 100 simvoldan uzun ola bilməz");
        }

        public void CheckStartDate(DateTime startDate, DateTime? currentStartDate = null)
        {
            if (currentStartDate is not null && startDate.Date == currentStartDate.Value.Date)
                return;

            if (startDate.Date < DateTime.Today)
                throw new ValidationException(currentStartDate is null
                    ? "Turun başlama tarixi keçmişdə ola bilməz"
                    : "Turun tarixini keçmişə dəyişmək olmaz");
        }

        public void CheckPrice(decimal price)
        {
            if (price <= 0)
                throw new ValidationException("Qiymət müsbət olmalıdır");
            if (price > MaxPrice)
                throw new ValidationException($"Qiymət {MaxPrice:0.00} AZN-dən çox ola bilməz");
        }

        public void CheckCapacity(int capacity, int? tourId = null)
        {
            if (capacity <= 0)
                throw new ValidationException("Tutum müsbət olmalıdır");
            if (capacity > MaxCapacity)
                throw new ValidationException($"Tutum {MaxCapacity}-dən çox ola bilməz");

            if (tourId is not null)
            {
                int booked = _unit.BookingRepository.GetActiveSeatCount(tourId.Value);
                if (capacity < booked)
                    throw new ValidationException($"Tutum {booked}-dən az ola bilməz, artıq {booked} yer tutulub");
            }
        }
    }
}
