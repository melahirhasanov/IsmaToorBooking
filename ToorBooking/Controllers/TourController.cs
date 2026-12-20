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
            string name = ConsoleInput.ReadText("Turun adını daxil edin:", validate: _tourService.CheckName);
            string destination = ConsoleInput.ReadText("İstiqaməti daxil edin:", validate: _tourService.CheckDestination);
            DateTime startDate = ConsoleInput.ReadDate("Başlama tarixini daxil edin (gün.ay.il):", validate: date => _tourService.CheckStartDate(date));
            decimal price = ConsoleInput.ReadPrice("Qiyməti daxil edin:", validate: _tourService.CheckPrice);
            int capacity = ConsoleInput.ReadInt("Tutumu daxil edin:", capacity => _tourService.CheckCapacity(capacity));

            _tourService.Create(new Tour
            {
                Name = name,
                Destination = destination,
                StartDate = startDate,
                Price = price,
                Capacity = capacity
            });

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
            int id = ConsoleInput.ReadInt("Turun Id-sini daxil edin:", id => _tourService.GetById(id));
            Show(_tourService.GetById(id));
        });
        public void Update() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Yenilənəcək Turun Id-sini daxil edin:", id => _tourService.GetById(id));
            var tour = _tourService.GetById(id);
            string name = ConsoleInput.ReadText($"Yeni ad ({tour.Name}):", tour.Name, _tourService.CheckName);
            string destination = ConsoleInput.ReadText($"Yeni istiqamət ({tour.Destination}):", tour.Destination, _tourService.CheckDestination);
            DateTime startDate = ConsoleInput.ReadDate($"Yeni tarix ({tour.StartDate:dd.MM.yyyy}):", tour.StartDate, date => _tourService.CheckStartDate(date, tour.StartDate));
            decimal price = ConsoleInput.ReadPrice($"Yeni qiymət ({tour.Price:0.00}):", tour.Price, _tourService.CheckPrice);
            int capacity = ConsoleInput.ReadInt($"Yeni tutum ({tour.Capacity}):", capacity => _tourService.CheckCapacity(capacity, id), tour.Capacity);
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
        int id = ConsoleInput.ReadInt("Silinəcək turun Id-sini daxil edin:", id => _tourService.GetById(id));
        Show(_tourService.GetById(id));

        if (!ConsoleInput.Confirm(ResponseMessage.ConfirmDelete))
        {
            ConsoleColorHelper.Yellow(ResponseMessage.DeleteCancelled);
            return;
        }

        _tourService.Delete(id);
        ConsoleColorHelper.Green(ResponseMessage.TourDeleted);
    });
        public void GetAvailableSeats() => Execute(() =>
        {
            int id = ConsoleInput.ReadInt("Turun Id-sini daxil edin:", id => _tourService.GetById(id));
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
            int topCount = ConsoleInput.ReadInt("Neçə tur göstərilsin?");

            var tours = _tourService.GetMostBookedTours(topCount);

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
                ConsoleColorHelper.Red(ex.Message);

            }
        }

    }
}