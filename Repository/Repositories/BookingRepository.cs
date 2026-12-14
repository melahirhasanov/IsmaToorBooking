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
    }
}
