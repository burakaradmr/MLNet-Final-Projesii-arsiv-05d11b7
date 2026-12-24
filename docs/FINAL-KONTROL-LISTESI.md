# ML.NET Final — kontrol listesi (hoca sorularına kanıt)

Tarih: 24.12.2026 · Proje: `04-WebArayuzu` (tek ASP.NET Core MVC projesi, net7.0)

## İstenenler → dosya

| İstenen | Nerede | Nasıl |
|---|---|---|
| AutoMapper (hocanın düzeni) | `Mapping/MapProfile.cs` | `MapProfile : Profile`, `CreateMap<TahminKaydi, TahminKaydiModel>().ReverseMap()` |
| AutoMapper kaydı | `Program.cs` | `builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly())` |
| Controller'da dönüşüm | `Controllers/*.cs`, `Controllers/GecmisController.cs` | `_mapper.Map<TahminKaydi>(model)`, `_mapper.Map<List<TahminKaydiModel>>(kayitlar)` |
| Tek repository | `Repositories/GenericRepository.cs` | Tek sınıf: `GenericRepository<T>`; tablo başına ayrı repository **yok** |
| Repository kaydı | `Program.cs` | `builder.Services.AddScoped(typeof(GenericRepository<>))` |
| Repository aynı .NET projesinde | `04-WebArayuzu/Repositories/` | Ayrı class library / ayrı proje yok |
| Veritabanı (EF Core) | `Models/AppDbContext.cs`, `Models/BaseEntity.cs`, `Models/TahminKaydi.cs` | SQL Server; `TahminKayitlari` tablosu |
| Migration | `Migrations/20261224130747_InitialCreate*`, `db/01_create_database.sql` | `dotnet ef migrations add InitialCreate` + idempotent SQL betiği |
| Tahminlerin kaydı | `NotController`, `DuyguController`, `HalController` | Başarılı tahminden sonra `_kayitRepo.AddAsync(kayit)` |
| Geçmiş sayfası | `Controllers/GecmisController.cs`, `Views/Gecmis/Index.cshtml` | Liste + sayaç kartları + AJAX silme (`POST /Gecmis/Sil/{id}`) |
| CSRF | Tüm POST'larda `[ValidateAntiForgeryToken]`; AJAX'ta `RequestVerificationToken` başlığı | Tokensiz silme isteği 400 döner |

## Test durumu

**Bu makinede gerçekten çalıştırıldı (InMemory veritabanı, Release build):**

- `dotnet build MLNet-Final-Projesi.sln -c Release` → **6 proje, 0 hata, 0 uyarı**
- `UseInMemory=true dotnet bin/Release/net7.0/04-WebArayuzu.dll --urls http://127.0.0.1:5310`
- Ayrıca **gerçek .NET 7.0.20 runtime** ile (roll-forward olmadan) çalıştırıldı: Not POST 200, `/Gecmis` kaydı göründü
- `/`, `/Not`, `/Duygu`, `/Hal`, `/Gecmis` → 200
- Not / Duygu / Hal form POST'ları → 200, sonuç gösterildi, `/Gecmis` sayfasında 3 kayıt (tablo + sayaçlar) göründü
- AJAX `POST /Gecmis/Sil/{id}` (token başlıklı) → `{"basarili":true,"mesaj":"Kayıt silindi."}`, sayaç 3 → 2
- Tokensiz `POST /Gecmis/Sil/{id}` → 400
- Ekran görüntüsü: 1280×1400 masaüstünde sidebar, kartlar ve tablo taşmadan hizalı

**Bu makinede test edilemeyen:** SQL Server bu sunucuda kurulu değil (docker izni yok). Migration üretildi ve
`db/01_create_database.sql` çıkarıldı; Windows'ta LocalDB olan makinede `dotnet ef database update` ya da
uygulamayı ilk açılış (otomatik `Database.Migrate()`) ile gerçek tablo oluşur. Bu adım Windows'ta doğrulanmalı.

## Not

- AutoMapper: hocanın sürümü 16.2.0; aynı API'li **16.3.0** kullanıldı (16.2.0 için iki yüksek önemli CVE 16.3.0'da kapatıldı).
- `UseInMemory=true` yalnız test içindir; varsayılan `false`, yani uygulama SQL Server'a bağlanır.
- Bağlantı dizesi `appsettings.json` → `ConnectionStrings:DefaultConnection` (LocalDB). Sunucu/başka DB için ortam değişkeniyle ezilebilir.
