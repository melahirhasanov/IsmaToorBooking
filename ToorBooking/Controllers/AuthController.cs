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
            string fullName = ConsoleInput.ReadRawText("Ad və soyad:", _authService.CheckFullName);
            string email = ConsoleInput.ReadRawText("E-poçt:", _authService.CheckEmail);
            string password = ConsoleInput.ReadPassword("Şifrə:", _authService.CheckPassword);
            string confirmPassword = ConsoleInput.ReadPassword("Şifrəni təkrar daxil edin:",
                confirm => _authService.CheckPasswordConfirmation(password, confirm));

            _authService.Register(fullName, email, password, confirmPassword);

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
