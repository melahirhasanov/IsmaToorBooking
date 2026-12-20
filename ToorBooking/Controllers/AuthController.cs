using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Exceptions;
using Service.Services;
using Service.Services.IServices;
using ToorBooking.Helpers;

namespace ToorBooking.Controllers
{
    internal class AuthController
    {
        private readonly IAuthService _authService;

        public AuthController(IUnitOfWork unit)
        {
            _authService = new AuthService(unit);
        }

        public void Register() => Execute(() =>
        {
            // 1. Soruş
            string fullName = ConsoleInput.ReadRawText("Ad və soyad:");
            string email = ConsoleInput.ReadRawText("E-poçt:");
            string password = ConsoleInput.ReadPassword("Şifrə:");
            string confirmPassword = ConsoleInput.ReadPassword("Şifrəni təkrar daxil edin:");

            // 2. Servisi çağır
            _authService.Register(fullName, email, password, confirmPassword);

            // 3. Göstər
            ConsoleColorHelper.Green("Qeydiyyat uğurla tamamlandı. İndi daxil ola bilərsiniz.");
        });

        public User? Login()
        {
            User? user = null;

            Execute(() =>
            {
                string email = ConsoleInput.ReadRawText("E-poçt:");
                string password = ConsoleInput.ReadPassword("Şifrə:");

                user = _authService.Login(email, password);

                ConsoleColorHelper.Green($"Xoş gəldiniz, {user.FullName}!");
            });

            return user;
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
