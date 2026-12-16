using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services;
using Service.Services.IServices;
using ToorBooking.Helpers;

namespace ToorBooking.Controllers
{
    internal class TourController
    {
        private readonly ITourService _tourService;

        public TourController(IUnitOfWork unit)
        {
            _tourService = new TourService(unit);
        }

        public void Create() => Execute(() =>
        {
            // 1. Soruş
            string name = ConsoleInput.ReadText("Turun adını daxil edin:");
            string destination = ConsoleInput.ReadText("İstiqaməti daxil edin:");
            DateTime startDate = ConsoleInput.ReadDate("Başlama tarixini daxil edin (gün.ay.il):");
            decimal price = ConsoleInput.ReadPrice("Qiyməti daxil edin:");
            int capacity = ConsoleInput.ReadInt("Tutumu daxil edin:");

            // 2. Servisi çağır
            _tourService.Create(new Tour
            {
                Name = name,
                Destination = destination,
                StartDate = startDate,
                Price = price,
                Capacity = capacity
            });

            // 3. Nəticəni göstər
            ConsoleColorHelper.Green(ResponseMessage.TourCreated);
        });
        public void GetAll() => Execute(() =>
        {
            var tours = _tourService.GetAll();
            if (tours.Count == 0)
            {
                ConsoleColorHelper.Yellow(ResponseMessage.TourListEmpty);
                return;
            }

            foreach (var tour in tours)
                Show(tour);
        });

        public void GetById() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Turun Id-sini daxil edin:");
            Show(_tourService.GetById(id));
        });

        private static void Show(Tour tour)
        {
            ConsoleColorHelper.Green(
                $"{tour.Id}. {tour.Name} | {tour.Destination} | {tour.StartDate:dd.MM.yyyy} | {tour.Price:0.00} AZN | Tutum: {tour.Capacity}");
        }
        private static void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (InputCancelledException ex)
            {
                ConsoleColorHelper.Yellow(ex.Message);
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);      // servis xəta atdı}

            }
        }

    }
}