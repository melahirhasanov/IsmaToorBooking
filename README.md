# ToorBooking

Tur rezervasiyası üçün konsol tətbiqi. C#, .NET 10, Entity Framework Core (Code First) və SQL Server ilə yazılıb.

## Arxitektura

| Layihə | Qat | Vəzifəsi |
|---|---|---|
| `Domain` | Domain | Entity-lər (`Tour`, `Booking`, `User`), `BookingStatus` enum-u, DTO |
| `Repository` | Data | `AppDbContext`, migration-lar, `BaseRepository<T>`, repository-lər, `UnitOfWork` |
| `Service` | Biznes məntiqi | `TourService`, `BookingService`, `AuthService`, yoxlamalar, exception-lar |
| `ToorBooking` | Təqdimat (konsol) | Controller-lər, menyular, daxiletmə köməkçiləri |

Asılılıq istiqaməti: `ToorBooking → Service → Repository → Domain`.

## Funksiyalar

**Turlar:** yaratmaq, hamısını göstərmək, Id ilə göstərmək, yeniləmək, silmək, boş yer sayı, ad və ya istiqamətə görə axtarış, filtr (istiqamət, qiymət aralığı, tarix aralığı; qiymətə görə ASC/DESC), ən çox rezerv olunan turlar.

**Rezervasiyalar:** yaratmaq, hamısını göstərmək, Id ilə göstərmək, yeniləmək, silmək, ləğv etmək, turun rezervasiyaları, müştəri adına görə axtarış, filtr (status, yaradılma tarixi aralığı; yer sayına görə ASC/DESC).

**Hesab:** qeydiyyat və giriş. Şifrə BCrypt ilə hash olunaraq saxlanır. E-poçt böyük-kiçik hərfdən asılı olmayaraq unikaldır (SQL-də də unikal indeks var).

## Biznes qaydaları

- Tur keçmiş tarixlə yaradılmır, tarixi keçmişə dəyişdirilmir. Eyni ad, istiqamət və tarixli tur təkrar yaradılmır. Tutum 1–500, qiymət 1 000 000 AZN-dək olur.
- Başlamış tura yeni rezervasiya edilmir və yer sayı artırılmır.
- Müştəri adında yalnız hərflər, boşluq, "-" və "'" ola bilər. Mətnlərdəki artıq boşluqlar silinir.
- Yeni rezervasiya `Active` statusu ilə yaranır, yer sayı müsbət olmalıdır.
- Aktiv rezervasiyaların yer cəmi turun tutumunu keçə bilməz (yaradanda və yeniləyəndə).
- Rezervasiyanın turu dəyişdirilmir: yeniləmədə yalnız müştəri adı və yer sayı dəyişir (öz turunda boş yer qədər).
- Ləğv edilmiş rezervasiya yerləri boşaldır; təkrar ləğv heç nəyi dəyişmir; ləğv edilmiş rezervasiya yenilənmir.
- Rezervasiyanın məbləği alındığı andakı qiymətlə saxlanır. Turun qiyməti dəyişsə, köhnə rezervasiyalar dəyişmir; yer sayı artırılanda yalnız yeni yerlər yeni qiymətlə hesablanır, azaldılanda isə orta qiymətlə azalır.
- Aktiv rezervasiyası olan tur silinmir; yalnız ləğv edilmiş rezervasiyaları varsa, onlarla birlikdə silinir. Tutum tutulmuş yerlərdən az edilə bilməz.

## İşə salmaq

1. SQL Server Express (`localhost\SQLEXPRESS`) işləməlidir. Bağlantı sətri `Repository/Data/AppDbContext.cs` faylındadır.
2. Bazanı yaratmaq və ya son migration-ları tətbiq etmək üçün Package Manager Console-da (Default project: `Repository`):
   ```
   Update-Database
   ```
3. Startup project olaraq `ToorBooking`-i seçib işə salın.

Proqram açılanda əvvəl qeydiyyatdan keçməli və ya daxil olmalısınız. Əsas menyudan hesabdan çıxıb başqa istifadəçi ilə daxil olmaq olar. İstənilən sualda `q` yazmaq əməliyyatı ləğv edir.
