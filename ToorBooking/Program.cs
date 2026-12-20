using Domain.Models;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using System.Text;
using ToorBooking.Controllers;
using ToorBooking.Helpers;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
using IUnitOfWork unit = new UnitOfWork(new AppDbContext());
var tourController = new TourController(unit);
var bookingController = new BookingController(unit);
var authController = new AuthController(unit);

while (true)
{
    User? currentUser = LoginMenu();
    if (currentUser is null)
        return;

    if (!MainMenu(currentUser))
        return;
}

User? LoginMenu()
{
    while (true)
    {
        ConsoleColorHelper.Yellow("\n========== XOŞ GƏLMİSİNİZ ==========");
        Console.WriteLine("1 - Qeydiyyat");
        Console.WriteLine("2 - Daxil ol");
        Console.WriteLine("0 - Çıxış");
        ConsoleColorHelper.Magenta("Seçim edin:");

        switch (ConsoleInput.ReadLineOrExit())
        {
            case "1": authController.Register(); break;
            case "2":
                User? user = authController.Login();
                if (user is not null)
                    return user;
                break;
            case "0": return null;
            default: ConsoleColorHelper.Red(ResponseMessage.InvalidOption); break;
        }
    }
}

bool MainMenu(User user)
{
    while (true)
    {
        ConsoleColorHelper.Yellow($"\n========== ƏSAS MENYU ({user.FullName}) ==========");
        Console.WriteLine("1 - Turlar");
        Console.WriteLine("2 - Rezervasiyalar");
        Console.WriteLine("3 - Hesabdan çıx");
        Console.WriteLine("0 - Çıxış");
        ConsoleColorHelper.Magenta("Seçim edin:");

        switch (ConsoleInput.ReadLineOrExit())
        {
            case "1": TourMenu(); break;
            case "2": BookingMenu(); break;
            case "3":
                ConsoleColorHelper.Green("Hesabdan çıxdınız.");
                return true;
            case "0": return false;
            default: ConsoleColorHelper.Red(ResponseMessage.InvalidOption); break;
        }
    }
}

void TourMenu()
{
    while (true)
    {
        ConsoleColorHelper.Yellow("\n========== TUR MENYUSU ==========");
        Console.WriteLine("1 - Tur yarat");
        Console.WriteLine("2 - Bütün turları göstər");
        Console.WriteLine("3 - Turu Id ilə göstər");
        Console.WriteLine("4 - Turu yenilə");
        Console.WriteLine("5 - Turu sil");
        Console.WriteLine("6 - Boş yerləri göstər");
        Console.WriteLine("7 - Tur axtar");
        Console.WriteLine("8 - Turları filtrlə");
        Console.WriteLine("9 - Ən çox rezerv olunan turlar");
        Console.WriteLine("0 - Geri");
        ConsoleColorHelper.Magenta("Seçim edin:");

        switch (ConsoleInput.ReadLineOrExit())
        {
            case "1": tourController.Create(); break;
            case "2": tourController.GetAll(); break;
            case "3": tourController.GetById(); break;
            case "4": tourController.Update(); break;
            case "5": tourController.Delete(); break;
            case "6": tourController.GetAvailableSeats(); break;
            case "7": tourController.Search(); break;
            case "8": tourController.Filter(); break;
            case "9": tourController.GetMostBooked(); break;

            case "0": return;             // əsas menyuya qayıdır
            default: ConsoleColorHelper.Red(ResponseMessage.InvalidOption); break;
        }
    }
}

void BookingMenu()
{
    while (true)
    {
        ConsoleColorHelper.Yellow("\n========== REZERVASİYA MENYUSU ==========");
        Console.WriteLine("1 - Rezervasiya yarat");
        Console.WriteLine("2 - Bütün rezervasiyaları göstər");
        Console.WriteLine("3 - Rezervasiyanı Id ilə göstər");
        Console.WriteLine("4 - Rezervasiyanı yenilə");
        Console.WriteLine("5 - Rezervasiyanı sil");
        Console.WriteLine("6 - Rezervasiyanı ləğv et");
        Console.WriteLine("7 - Turun rezervasiyalarını göstər");
        Console.WriteLine("8 - Müştəri adına görə axtar");
        Console.WriteLine("9 - Rezervasiyaları filtrlə");
        Console.WriteLine("0 - Geri");
        ConsoleColorHelper.Magenta("Seçim edin:");

        switch (ConsoleInput.ReadLineOrExit())
        {
            case "1": bookingController.Create(); break;
            case "2": bookingController.GetAll(); break;
            case "3": bookingController.GetById(); break;
            case "4": bookingController.Update(); break;
            case "5": bookingController.Delete(); break;
            case "6": bookingController.Cancel(); break;
            case "7": bookingController.GetByTour(); break;
            case "8": bookingController.Search(); break;
                case "9": bookingController.Filter(); break;
            case "0": return;
            default: ConsoleColorHelper.Red(ResponseMessage.InvalidOption); break;
        }
    }
}
