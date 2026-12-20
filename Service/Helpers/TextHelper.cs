using System.Text.RegularExpressions;

namespace Service.Helpers
{
    public static class TextHelper
    {
        private const string Letters = "A-Za-zÇçƏəĞğİıÖöŞşÜü";
        private static readonly Regex NamePartPattern = new($"^[{Letters}]+([-'][{Letters}]+)*$");

        public static string Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }

        public static bool IsValidName(string value)
        {
            string[] parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 && parts.All(NamePartPattern.IsMatch);
        }
    }
}
