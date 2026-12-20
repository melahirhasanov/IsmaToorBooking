using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public ITourRepository TourRepository { get; }

        public IBookingRepository BookingRepository { get; }

        public IUserRepository UserRepository { get; }  

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            TourRepository = new TourRepository(_context);
            BookingRepository = new BookingRepository(_context);
            UserRepository = new UserRepository(_context);

        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public void SaveChanges()
        {
            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                // Uğursuz dəyişiklik yaddaşda qalmasın, yoxsa sonrakı əməliyyatlar da alınmaz
                _context.ChangeTracker.Clear();
                throw new InvalidOperationException("Məlumat bazada yadda saxlanmadı. Daxil etdiyiniz məlumatları yoxlayın.");
            }
        }
    }
}
