using Domain.Enums;
using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    public  class BookingRepository: BaseRepository<Booking>, IBookingRepository
    {
        public BookingRepository(AppDbContext context) : base(context)
        {

        }

        public bool AnyByTour(int tourId) { 
        
            return _dbSet.Any(b=>b.TourId== tourId);
        }

        public int GetActiveSeatCount(int tourId, int? excludeBookingId = null)
        {
            return _dbSet.Where(b=>b.TourId == tourId&&b.Status==BookingStatus.Active&&b.Id!=excludeBookingId).Sum(b=>b.SeatCount);
        }
    }
}
