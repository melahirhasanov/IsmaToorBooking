using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;

namespace Repository.Repositories.IRepositories
{
    public interface IBookingRepository:IBaseRepository<Booking>
    {
        int GetActiveSeatCount(int tourId, int? excludeBookingId = null);
        bool AnyActiveByTour(int tourId);
        List<Booking> GetByTour(int tourId);
        List<Booking> SearchByCustomer(string customerName);
        List<Booking> Filter(BookingStatus? status, DateTime? createdFrom, DateTime? createdTo, bool ascending);

    }
}
