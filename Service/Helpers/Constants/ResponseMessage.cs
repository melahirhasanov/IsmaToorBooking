namespace Service.Helpers.Constants
{
    public static class ResponseMessage
    {
        // Ümumi
        public const string InvalidFormat = "Yanlış format! Zəhmət olmasa düzgün rəqəm daxil edin.";
        public const string InvalidOption = "Yanlış seçim! Menyudakı rəqəmlərdən birini daxil edin.";
        public const string NumberTooLarge = "Daxil edilən rəqəm çox böyükdür.";
        public const string FieldCannotBeEmpty = "Bu sahə boş ola bilməz.";
        public const string InvalidPriceFormat = "Yanlış format! Qiyməti 12, 12.5 və ya 12,50 şəklində daxil edin.";
        public const string PriceMustBePositive = "Qiymət 0-dan böyük olmalıdır.";
        public const string InvalidDateFormat = "Yanlış tarix! Tarixi gün.ay.il şəklində daxil edin, məsələn 25.12.2026.";
        public const string CancelHint = "(ləğv etmək üçün \"q\" yazın)";
        public const string OperationCancelled = "Əməliyyat ləğv edildi.";
        public const string TooManyAttempts = "{0} dəfə səhv giriş edildi. Əməliyyat dayandırıldı.";
        public const string ConfirmInvalid = "Zəhmət olmasa \"b\" (bəli) və ya \"x\" (xeyr) daxil edin.";

        // Tur
        public const string TourCreated = "Tur uğurla yaradıldı.";
        public const string TourListEmpty = "Tur siyahısı boşdur.";
        public const string TourUpdated = "Tur uğurla yeniləndi.";
        public const string TourDeleted = "Tur uğurla silindi.";

        public const string KeepOldValueHint = "Dəyişmək istəmədiyiniz sahəni boş buraxın, köhnə dəyər qalacaq.";
        public const string ConfirmDelete = "Silmək istədiyinizə əminsiniz?";
        public const string DeleteCancelled = "Silinmə ləğv edildi.";
        // Rezervasiya
        public const string BookingCreated = "Rezervasiya uğurla yaradıldı.";
        public const string BookingListEmpty = "Rezervasiya siyahısı boşdur.";
        public const string BookingUpdated = "Rezervasiya uğurla yeniləndi.";
        public const string BookingDeleted = "Rezervasiya uğurla silindi.";
        public const string AvailableSeats = "Boş yer sayı: {0}";
        public const string BookingCancelled = "Rezervasiya ləğv edildi, yerlər boşaldı.";
        public const string BookingAlreadyCancelled = "Bu rezervasiya artıq ləğv edilib.";
        public const string BookingNotFound = "Uyğun rezervasiya tapılmadı.";
        public const string TourNotFound = "Uyğun tur tapılmadı.";
        public const string InvalidCredentials = "E-poçt və ya şifrə yanlışdır";
    }
}