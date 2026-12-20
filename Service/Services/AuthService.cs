using System.Text.RegularExpressions;
using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services.IServices;

namespace Service.Services
{
    public class AuthService : IAuthService
    {
        // ── Qaydalar (şablonlar) ──
        private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        private readonly IUnitOfWork _unit;

        public AuthService(IUnitOfWork unit)
        {
            _unit = unit;
        }

        // ── REGISTER ──
        public void Register(string fullName, string email, string password, string confirmPassword)
        {
            fullName = ValidateFullName(fullName);
            email = ValidateEmail(email);
            ValidatePassword(password);

            if (string.IsNullOrWhiteSpace(confirmPassword))
                throw new ValidationException("Şifrənin təkrarı boş ola bilməz");
            if (password != confirmPassword)
                throw new ValidationException("Şifrələr eyni deyil");

            if (_unit.UserRepository.EmailExists(email))
                throw new ValidationException("Bu e-poçt artıq qeydiyyatdan keçib");

            _unit.UserRepository.Create(new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            });
            _unit.SaveChanges();
        }

        // ── LOGIN ──
        public User Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException("E-poçt boş ola bilməz");
            if (string.IsNullOrWhiteSpace(password))
                throw new ValidationException("Şifrə boş ola bilməz");

            var user = _unit.UserRepository.GetByEmail(email.Trim().ToLowerInvariant());

            if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new ValidationException(ResponseMessage.InvalidCredentials);

            return user;
        }

        // ── Ad Soyad ──
        private static string ValidateFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ValidationException("Ad və soyad boş ola bilməz");

            string[] parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new ValidationException("Ad və soyad ən az iki hissədən ibarət olmalıdır");
            if (fullName.Any(char.IsDigit))
                throw new ValidationException("Ad və soyadda rəqəm ola bilməz");

            if (!TextHelper.IsValidName(fullName))
                throw new ValidationException("Ad və soyadda yalnız Azərbaycan hərfləri, \"-\" və \"'\" ola bilər");

            string result = string.Join(' ', parts);
            if (result.Length > 100)
                throw new ValidationException("Ad və soyad 100 simvoldan uzun ola bilməz");

            return result;
        }

        // ── E-poçt ──
        private static string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException("E-poçt boş ola bilməz");

            email = email.Trim().ToLowerInvariant();

            if (!EmailPattern.IsMatch(email))
                throw new ValidationException("E-poçt formatı yanlışdır");
            if (email.Length > 150)
                throw new ValidationException("E-poçt 150 simvoldan uzun ola bilməz");

            return email;
        }

        // ── Şifrə ──
        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ValidationException("Şifrə boş ola bilməz");
            if (password.Length < 8)
                throw new ValidationException("Şifrə ən az 8 simvol olmalıdır");
            if (!password.Any(char.IsUpper))
                throw new ValidationException("Şifrədə ən az bir böyük hərf olmalıdır");
            if (!password.Any(char.IsLower))
                throw new ValidationException("Şifrədə ən az bir kiçik hərf olmalıdır");
            if (!password.Any(char.IsDigit))
                throw new ValidationException("Şifrədə ən az bir rəqəm olmalıdır");
            if (password.All(char.IsLetterOrDigit))
                throw new ValidationException("Şifrədə ən az bir xüsusi simvol olmalıdır (!, @, #, $ və s.)");
        }
    }
}