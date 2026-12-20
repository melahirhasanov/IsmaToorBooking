using System.Globalization;
using System.Text.RegularExpressions;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Domain.Enums;
using System.Text;
namespace ToorBooking.Helpers
{
    internal static class ConsoleInput
    {
        private const int MaxAttempts = 5;
        private const string CancelCommand = "q";
        private const string DateFormat = "dd.MM.yyyy";

        private static readonly Regex PricePattern = new(@"^[0-9]+([.,][0-9]{1,2})?$");
        
        public static string ReadLineOrExit()
        {
            string? input = Console.ReadLine();
            if (input is null)
            {
                ConsoleColorHelper.Cyan("Proqramdan çıxılır...");
                Environment.Exit(0);
            }

            return input.Trim();
        }

        public static BookingStatus? ReadOptionalStatus() =>
    Ask<BookingStatus?>("Status (1 - Aktiv, 2 - Ləğv edilmiş, boş - hamısı):", null, input =>
    {
        if (input.Length == 0) return null;
        if (input == "1") return BookingStatus.Active;
        if (input == "2") return BookingStatus.Cancelled;
        throw new ValidationException(ResponseMessage.InvalidOption);
    });
        public static bool TryParseInt(string input, out int value) =>
            int.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out value);

        public static int ReadInt(string prompt, Action<int>? validate = null, int? defaultValue = null) =>
            Ask(prompt, defaultValue?.ToString(CultureInfo.InvariantCulture), input =>
            {
                int value = ParseInt(input);
                validate?.Invoke(value);
                return value;
            });
        public static string? ReadOptionalText(string prompt) =>
    Ask<string?>(prompt, null, input => input.Length == 0 ? null : input);

        public static decimal? ReadOptionalPrice(string prompt) =>
            Ask<decimal?>(prompt, null, input => input.Length == 0 ? null : ParsePrice(input));

        public static DateTime? ReadOptionalDate(string prompt) =>
            Ask<DateTime?>(prompt, null, input => input.Length == 0 ? null : ParseDate(input));

        public static bool ReadSortOrder() =>
            ReadInt("Sıralama: 1 - artan, 2 - azalan", value =>
            {
                if (value != 1 && value != 2)
                    throw new ValidationException(ResponseMessage.InvalidOption);
            }) == 1;

        public static decimal ReadPrice(string prompt, decimal? defaultValue = null, Action<decimal>? validate = null) =>
            Ask(prompt, defaultValue?.ToString(CultureInfo.InvariantCulture), input =>
            {
                decimal value = ParsePrice(input);
                validate?.Invoke(value);
                return value;
            });

        public static string ReadText(string prompt, string? defaultValue = null, Action<string>? validate = null) =>
            Ask(prompt, defaultValue, input =>
            {
                string value = ParseText(input);
                validate?.Invoke(value);
                return value;
            });

        public static DateTime ReadDate(string prompt, DateTime? defaultValue = null, Action<DateTime>? validate = null) =>
            Ask(prompt, defaultValue?.ToString(DateFormat, CultureInfo.InvariantCulture), input =>
            {
                DateTime value = ParseDate(input);
                validate?.Invoke(value);
                return value;
            });

        public static string ReadRawText(string prompt, Action<string>? validate = null) =>
            Ask(prompt, null, input =>
            {
                validate?.Invoke(input);
                return input;
            });

        public static string ReadPassword(string prompt, Action<string>? validate = null)
        {
            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                string password = ReadMaskedInput(prompt);

                try
                {
                    validate?.Invoke(password);
                    return password;
                }
                catch (ValidationException ex)
                {
                    ConsoleColorHelper.Red($"{ex.Message} (cəhd {attempt}/{MaxAttempts})");
                }
            }

            throw new InputCancelledException(string.Format(ResponseMessage.TooManyAttempts, MaxAttempts));
        }

        private static string ReadMaskedInput(string prompt)
        {
            ConsoleColorHelper.Blue($"{prompt} {ResponseMessage.CancelHint}");

            string input;
            if (Console.IsInputRedirected)
            {
                input = ReadLineOrExit();
            }
            else
            {
                var password = new StringBuilder();
                while (true)
                {
                    ConsoleKeyInfo key = Console.ReadKey(intercept: true);

                    if (key.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        break;
                    }

                    if (key.Key == ConsoleKey.Backspace)
                    {
                        if (password.Length > 0)
                        {
                            password.Length--;
                            Console.Write("\b \b");
                        }
                        continue;
                    }

                    if (!char.IsControl(key.KeyChar))
                    {
                        password.Append(key.KeyChar);
                        Console.Write('*');
                    }
                }
                input = password.ToString();
            }

            if (input.Equals(CancelCommand, StringComparison.OrdinalIgnoreCase))
                throw new InputCancelledException(ResponseMessage.OperationCancelled);

            return input;
        }
        public static bool Confirm(string question)
        {
            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                ConsoleColorHelper.Yellow($"{question} (b - bəli / x - xeyr):");
                string input = ReadLineOrExit().ToLowerInvariant();

                if (input is "b" or "bəli" or "beli") return true;
                if (input is "x" or "xeyr" or CancelCommand) return false;

                ConsoleColorHelper.Red($"{ResponseMessage.ConfirmInvalid} (cəhd {attempt}/{MaxAttempts})");
            }

            throw new InputCancelledException(string.Format(ResponseMessage.TooManyAttempts, MaxAttempts));
        }

        private static T Ask<T>(string prompt, string? defaultInput, Func<string, T> parse)
        {
            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                ConsoleColorHelper.Blue($"{prompt} {ResponseMessage.CancelHint}");
                string input = ReadLineOrExit();

                if (input.Equals(CancelCommand, StringComparison.OrdinalIgnoreCase))
                    throw new InputCancelledException(ResponseMessage.OperationCancelled);

                if (input.Length == 0 && defaultInput is not null)
                    input = defaultInput;

                try
                {
                    return parse(input);
                }
                catch (Exception ex) when (ex is ValidationException or NotFoundException or CapacityExceededException)
                {
                    ConsoleColorHelper.Red($"{ex.Message} (cəhd {attempt}/{MaxAttempts})");
                }
            }

            throw new InputCancelledException(string.Format(ResponseMessage.TooManyAttempts, MaxAttempts));
        }

        private static string ParseText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ValidationException(ResponseMessage.FieldCannotBeEmpty);

            return input;
        }

        private static DateTime ParseDate(string input)
        {
            if (!DateTime.TryParseExact(input, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime value))
                throw new ValidationException(ResponseMessage.InvalidDateFormat);

            return value;
        }

        private static int ParseInt(string input)
        {
            if (input.Length == 0 || !input.All(char.IsAsciiDigit))
                throw new ValidationException(ResponseMessage.InvalidFormat);

            if (!TryParseInt(input, out int value))
                throw new ValidationException(ResponseMessage.NumberTooLarge);

            return value;
        }

        private static decimal ParsePrice(string input)
        {
            if (!PricePattern.IsMatch(input))
                throw new ValidationException(ResponseMessage.InvalidPriceFormat);

            if (!decimal.TryParse(input.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value))
                throw new ValidationException(ResponseMessage.NumberTooLarge);

            if (value <= 0)
                throw new ValidationException(ResponseMessage.PriceMustBePositive);

            return value;
        }
    }
}
