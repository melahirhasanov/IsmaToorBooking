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
while (true)                              
{
    ConsoleColorHelper.Yellow("\n========== TUR MENYUSU ==========");
    Console.WriteLine("1 - Tur yarat");
    Console.WriteLine("2 - Bütün turları göstər");
    Console.WriteLine("3 - Turu Id ilə göstər");
    Console.WriteLine("4- Turda dəyişiklik edin");
    Console.WriteLine("5- Turu silin");
    Console.WriteLine("0 - Çıxış");
    ConsoleColorHelper.Magenta("Seçim edin:");

    switch (ConsoleInput.ReadLineOrExit())
    {
        case "1":
            tourController.Create();
            break;
        case "2":
            tourController.GetAll();
            break;
        case "3":
            tourController.GetById();
            break;
        case "4":
            tourController.Update();
            break;
        case "5":
            tourController.Delete();
            break;
        case "0":
            return;                       // proqram bitir
        default:
            ConsoleColorHelper.Red(ResponseMessage.InvalidOption);
            break;
    }
}
