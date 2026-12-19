using Domain.Enums;
using Domain.Dtos;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    public class TourRepository:BaseRepository<Tour>, ITourRepository
    {
        public TourRepository(AppDbContext context) : base(context)
        {
    }
        public List<Tour> SearchTours(string keyword) 
        {
            return _dbSet.Where(t=>t.Name.Contains(keyword)||t.Destination.Contains(keyword)).ToList();

        }
        
        

        public List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice,
    DateTime? startFrom, DateTime? startTo, bool ascending)
        {
            IQueryable<Tour> query = _dbSet;
            if (!string.IsNullOrWhiteSpace(destination))
                query = query.Where(t => t.Destination.Contains(destination));

            if (minPrice is not null)
                query = query.Where(t => t.Price >= minPrice);

            if (maxPrice is not null)
                query = query.Where(t => t.Price <= maxPrice);

            if (startFrom is not null)
                query = query.Where(t => t.StartDate >= startFrom);

            if (startTo is not null)
                query = query.Where(t => t.StartDate <= startTo);
            query=ascending 
        ? query.OrderBy(t => t.Price)
        : query.OrderByDescending(t => t.Price);

            return query.ToList();

        }
        public List<TourBookedSeats> GetMostBooked(int topCount)
        {
            return _dbSet.Select(t=>new TourBookedSeats
            {
                TourName=t.Name,
                BookedSeats=t.Bookings.Where(b=>b.Status==BookingStatus.Active).Sum(b=>b.SeatCount)
            }).Where(x=>x.BookedSeats>0).OrderByDescending(x => x.BookedSeats)
        .Take(topCount)
        .ToList();
        }


    }
}
