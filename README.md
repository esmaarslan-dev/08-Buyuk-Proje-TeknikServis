# Akıllı Teknik Servis, Arıza ve Stok Yönetim Sistemi (ERP / CRM)

ASP.NET Core 11 Web API, N-Tier (Çok Katmanlı) Mimari, SQL Server, ASP.NET Core MVC Yönetim Paneli ve Flutter Mobil Uygulaması (Android & iOS) kullanılarak geliştirilmiş uçtan uca kurumsal teknik servis ve yedek parça stok yönetim platformudur.

## Sistem Mimarisi ve Akış Diyagramı
![Sistem Mimarisi](mimari-diyagram.png)

## Uygulama Ekran Görüntüleri
### Web Yönetim Paneli (ASP.NET Core MVC + Bootstrap 5)
![Web Paneli](ekran-web.png)

### Mobil Uygulama (Flutter — Material 3 & Cupertino)
![Mobil Uygulama](ekran-mobil.png)

## Kullanılan Teknolojiler ve Mimari Standartlar
* **Backend:** C#, ASP.NET Core Web API, Entity Framework Core, SQL Server
* **Mimari:** N-Tier (Entities, DataAccess, Business, WebAPI, WebUI, xUnit Tests)
* **Web Arayüzü:** ASP.NET Core MVC, Bootstrap 5, SweetAlert2, AOS Animations
* **Mobil Uygulama:** Flutter (Dart), Material 3 & Cupertino, Hero Animations
* **Siber Güvenlik:** BCrypt Tuzlu Şifreleme, JWT Bearer Token, Rol Bazlı Yetkilendirme, IPS / Rate Limiting Middleware, Global Exception Handling, Audit Logging, User Secrets
* **Test & Dokümantasyon:** Swagger (OpenAPI), xUnit & EF Core InMemory Unit Testleri

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza klonlayın.
2. `TeknikServis.WebAPI` klasöründe `dotnet user-secrets` ile SQL Server bağlantı adresini (`ConnectionStrings:DefaultConnection`) ve `Jwt:Key` anahtarını tanımlayın.
3. `dotnet ef database update --project TeknikServis.DataAccess --startup-project TeknikServis.WebAPI` komutuyla veritabanını oluşturun.
4. `dotnet run --project TeknikServis.WebAPI` ve `dotnet run --project TeknikServis.WebUI` komutlarıyla sunucuları başlatın.
