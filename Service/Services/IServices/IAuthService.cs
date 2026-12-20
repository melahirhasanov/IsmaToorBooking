using Domain.Models;

namespace Service.Services.IServices
{
    public interface IAuthService
    {
        void Register(string fullName, string email, string password, string confirmPassword);
        User Login(string email, string password);
        void CheckFullName(string fullName);
        void CheckEmail(string email);
        void CheckPassword(string password);
        void CheckPasswordConfirmation(string password, string confirmPassword);
    }
}