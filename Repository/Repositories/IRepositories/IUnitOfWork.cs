namespace Repository.Repositories.IRepositories
{
    public interface IUnitOfWork : IDisposable
    {
        ITourRepository TourRepository { get; }
        IBookingRepository BookingRepository { get; }
        IUserRepository UserRepository { get; }
        void SaveChanges();
    }
}