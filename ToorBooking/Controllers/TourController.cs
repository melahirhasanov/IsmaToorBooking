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
        public void Update() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Yenilənəcək Turun Id-sini daxil edin:");
            var tour = _tourService.GetById(id);
            string name = ConsoleInput.ReadText($"Yeni ad ({tour.Name}):", tour.Name);
            string destination = ConsoleInput.ReadText($"Yeni istiqamət ({tour.Destination}):", tour.Destination);
            DateTime startDate = ConsoleInput.ReadDate($"Yeni tarix ({tour.StartDate:dd.MM.yyyy}):", tour.StartDate);
            decimal price = ConsoleInput.ReadPrice($"Yeni qiymət ({tour.Price:0.00}):", tour.Price);
            int capacity = ConsoleInput.ReadInt($"Yeni tutum ({tour.Capacity}):", defaultValue: tour.Capacity);
            _tourService.Update(id, new Tour
            {
                Name = name,
                Destination = destination,
                StartDate = startDate,
                Price = price,
                Capacity = capacity
            });
            ConsoleColorHelper.Green(ResponseMessage.TourUpdated);
        });

    
    public void Delete() => Execute(() =>
    {
        int id = ConsoleInput.ReadInt("Silinəcək turun Id-sini daxil edin:");
        Show(_tourService.GetById(id));                          // nəyi sildiyini görsün

        if (!ConsoleInput.Confirm(ResponseMessage.ConfirmDelete))  // x dedi
        {
            ConsoleColorHelper.Yellow(ResponseMessage.DeleteCancelled);
            return;
        }

        _tourService.Delete(id);
        ConsoleColorHelper.Green(ResponseMessage.TourDeleted);
    });
        public void GetAviableSeatCount() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Turun Id-sini daxil edin:");
            int seats = _tourService.GetAvailableSeats(id);
            ConsoleColorHelper.Green(string.Format(ResponseMessage.AvailableSeats, seats));
        });
        public void Search()=>Execute(() =>
        {
            string keyword = ConsoleInput.ReadText("Turun adını və ya istiqamətini daxil edin:");
            var tours = _tourService.SearchTours(keyword);
            if(tours.Count == 0) {
                ConsoleColorHelper.Yellow(ResponseMessage.TourNotFound);
                return;
            }

            foreach (var tour in tours)
                Show(tour);
        });
        public void Filter() => Execute(() =>
        {
            // 1. Soruş
            ConsoleColorHelper.Yellow("Meyar istəmirsinizsə, boş buraxıb Enter basın.");
            string? destination = ConsoleInput.ReadOptionalText("İstiqamət:");
            decimal? minPrice = ConsoleInput.ReadOptionalPrice("Minimum qiymət:");
            decimal? maxPrice = ConsoleInput.ReadOptionalPrice("Maksimum qiymət:");
            DateTime? startFrom = ConsoleInput.ReadOptionalDate("Bu tarixdən (gün.ay.il):");
            DateTime? startTo = ConsoleInput.ReadOptionalDate("Bu tarixədək (gün.ay.il):");
            bool ascending = ConsoleInput.ReadSortOrder();
            var tours = _tourService.FilterTours(destination, minPrice, maxPrice, startFrom, startTo, ascending);
            if (tours.Count == 0)
            {
                ConsoleColorHelper.Yellow(ResponseMessage.TourNotFound);
                return;
            }

            foreach (var tour in tours)
                Show(tour);
        });
        public void GetMostBooked() => Execute(() =>
        {
            // 1. Soruş
            int topCount = ConsoleInput.ReadInt("Neçə tur göstərilsin?");

            // 2. Servisi çağır
            var tours = _tourService.GetMostBookedTours(topCount);

            // 3. Göstər
            if (tours.Count == 0)
            {
                ConsoleColorHelper.Yellow("Aktiv rezervasiyası olan tur yoxdur.");
                return;
            }

            int place = 1;
            foreach (var item in tours)
            {
                ConsoleColorHelper.Green($"{place}. {item.TourName} | Tutulmuş yer: {item.BookedSeats}");
                place++;
            }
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