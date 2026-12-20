using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dtos;
namespace Service.Services.IServices
{
    public  interface ITourService
    {
        void Create(Tour tour);
        List<Tour> GetAll();
        Tour GetById(int id);
        void Update(int id, Tour tour);
        void Delete(int id);
        int GetAvailableSeats(int tourId);
        List<Tour> SearchTours(string keyword);
        List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice,
    DateTime? startFrom, DateTime? startTo, bool ascending);
        List<TourBookedSeats> GetMostBookedTours(int topCount);
        void CheckName(string name);
        void CheckDestination(string destination);
        void CheckStartDate(DateTime startDate, DateTime? currentStartDate = null);
        void CheckPrice(decimal price);
        void CheckCapacity(int capacity, int? tourId = null);
    }
}
