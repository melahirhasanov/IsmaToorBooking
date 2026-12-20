using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dtos;
using Domain.Enums;

namespace Repository.Repositories.IRepositories
 {
        public interface ITourRepository : IBaseRepository<Tour>
        {
            List<Tour> SearchTours(string keyword);
        List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice,
DateTime? startFrom, DateTime? startTo, bool ascending);
        List<TourBookedSeats> GetMostBooked(int topCount);
        bool Exists(string name, string destination, DateTime startDate, int? excludeId = null);
    }

    }

