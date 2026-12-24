# ML.NET Final Projesi

C# ve ML.NET ile geliştirilmiş üç makine öğrenmesi örneği ve ASP.NET Core MVC web uygulaması.

## Projeler

| Klasör | Problem | Veri ve yöntem |
|---|---|---|
| `01-SinavNotu` | Yıl sonu not tahmini (regresyon) | UCI Student Performance, 649 öğrenci; 6 özellik; SDCA / FastTree karşılaştırması |
| `02-DuyguAnalizi` | Olumlu/olumsuz metin sınıflandırması | UCI Sentiment Labelled Sentences, 3.000 İngilizce cümle; FeaturizeText + SDCA Logistic Regression |
| `03-HalFiyat` | Ürün bazlı TL/kg tahmini | Anonimleştirilmiş 7 fatura, 74 satış satırı; OneHotEncoding + SDCA |
| `04-WebArayuzu` | Web arayüzü | ASP.NET Core MVC; `/Not`, `/Duygu`, `/Hal`, `/Gecmis`; EF Core + GenericRepository + AutoMapper |
| `05-ModelEgitici` | Model eğitimi | Duygu ve hal modeli ZIP çıktıları; not modeli `01-SinavNotu` tarafından oluşturulur |

## Gereksinimler

- .NET 7 SDK
- ML.NET 4.0.2
- EF Core 7.0.20 (`SqlServer`, `InMemory`, `Design`) ve AutoMapper 16.3.0
- SQL Server ya da LocalDB (test için `UseInMemory=true` yeterli)
- İnternet erişimi (NuGet bağımlılıklarını indirmek için)

> .NET 7'nin destek süresi dolmuştur. Uzun süreli kullanım için desteklenen bir .NET sürümüne geçilmelidir.

## Derleme ve çalıştırma

```bash
dotnet build MLNet-Final-Projesi.sln -c Release
```

Konsol projeleri kendi dizinlerinden çalıştırılır:

```bash
cd 01-SinavNotu && dotnet run
cd ../02-DuyguAnalizi && dotnet run
cd ../03-HalFiyat && dotnet run
```

Web uygulaması:

```bash
cd 04-WebArayuzu
dotnet run --urls http://127.0.0.1:5300
```

Web uygulaması sınav notu ve duygu modellerini `Ml/Modeller` klasöründeki ZIP dosyalarından yükler. Hal fiyat modelini ise başlangıçta `veri/hal_satislari.csv` verileriyle eğitir. Yeni kullanıcı girdileri modeli otomatik olarak yeniden eğitmez.

## Veritabanı, Repository ve AutoMapper (final)

Hocanın `CoreMVC-db-uygulama` düzeni uygulanır: **her şey tek .NET projesinin içinde**, ayrı katman/proje yoktur.

- `Models/` — `BaseEntity`, `TahminKaydi` (tablo), `AppDbContext` (EF Core)
- `Repositories/GenericRepository.cs` — **tek repository**. Her tablo için ayrı sınıf yoktur; `GenericRepository<T>` bütün varlıklarda kullanılır (`GetAllAsync`, `GetByIdAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync`, `Where`).
- `Mapping/MapProfile.cs` — `MapProfile : Profile`, `CreateMap<TahminKaydi, TahminKaydiModel>().ReverseMap();`
- `ViewModels/TahminKaydiModel.cs` — ekran modeli; entity dönüşümü AutoMapper ile yapılır.
- `Controllers/` — `Not`, `Duygu`, `Hal` controller'ları başarılı tahmini `GenericRepository<TahminKaydi>` ile veritabanına yazar; `GecmisController` kayıtları listeler ve AJAX ile siler.
- `Program.cs` — `AddDbContext<AppDbContext>`, `AddScoped(typeof(GenericRepository<>))`, `AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly())`.

Tablo: `TahminKayitlari` (`Id`, `Tur`, `Girdi`, `Sonuc`, `IsActive`, `Created`, `Updated`). Yapılan her başarılı tahmin bu tabloya bir satır olarak yazılır; `/Gecmis` sayfası bunları listeler.

### Bağlantı ve migration

Varsayılan bağlantı dizesi `04-WebArayuzu/appsettings.json` içindedir (LocalDB):

```
Server=(localdb)\MSSQLLocalDB;Database=MLNetFinalDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

Açılışta şema otomatik hazırlanır (`Database.Migrate()`); SQL Server'da tablo yoksa migration uygulanır. Elle uygulamak için:

```bash
dotnet ef database update --project 04-WebArayuzu --startup-project 04-WebArayuzu
```

SQL betiği: `db/01_create_database.sql` (`dotnet ef migrations script --idempotent` ile üretilmiştir).

### Test modu (bellek içi veritabanı)

SQL Server olmadan denemek için:

```bash
cd 04-WebArayuzu
UseInMemory=true dotnet run --urls http://127.0.0.1:5300
```

`UseInMemory=true` iken EF Core InMemory sağlayıcısı kullanılır ve uygulama açılışta `EnsureCreated()` çalıştırır; veriler uygulama kapanınca silinir.

## Sınav notu tahmini

Kaynak: **UCI Student Performance** (`veri/student-por.csv`, 649 Portekiz lise öğrencisi).

- Girdiler: `studytime` (haftalık çalışma süresi kategorisi 1–4), `failures`, `higher`, `absences`, `G1`, `G2`
- Hedef: `G3` (0–20); arayüzde 100 üzerinden karşılığı da gösterilir
- Sabit eğitim/test ayrımında raporlanan sonuçlar:

| Model | R² | MAE (0–20) | RMSE (0–20) |
|---|---:|---:|---:|
| SDCA | 0,782 | 0,95 | 1,66 |
| FastTree | 0,754 | 1,09 | 1,76 |

Bu çalışmada SDCA, daha düşük test RMSE ile seçilmiştir. Algoritmanın aynı test kümesine göre seçilmiş olması nedeniyle bu değerler bağımsız bir nihai değerlendirme olarak yorumlanmamalıdır. Sonuçlar Türkiye'deki öğrenciler için doğrulanmış bir tahmin sistemi değildir.

## Duygu analizi

İngilizce yorumlar sayısal özelliklere çevrilir ve ikili sınıflandırma yapılır. Raporlanan test doğruluğu yaklaşık %75,6'dır. `Predict()` yeni yorumlardan otomatik öğrenmez.

## Hal fiyatı tahmini

Model yalnızca **ürün adından** beklenen TL/kg değerini tahmin eder; kg bilgisi tahmini gelir hesabında kullanılır. Gerçek fiyatın beklenen değerin %80'inden düşük olması durumunda gösterilen uyarı **kural tabanlıdır**, ayrı bir anomali modeli değildir. Yedi faturadaki satırlar birbirine bağlı olduğundan satır bazlı çapraz doğrulama sonuçları iyimser olabilir.

Fatura işleme betiği, yerel PDF klasörü açıkça verilerek çalıştırılır:

```bash
python hal/fatura_ayikla.py <pdf_klasoru> [cikti.csv]
```

Betiğin ürettiği fatura kodları anonimdir. CSV'yi yayımlamadan önce kişisel ve ticari bilgileri ayrıca kontrol edin.

## Veri kaynakları ve atıf

Lisans ve kaynak açıklamaları: [veri/KAYNAK.md](veri/KAYNAK.md).

- Cortez, P. & Silva, A. (2008), *Using Data Mining to Predict Secondary School Student Performance*.
- [UCI Student Performance](https://archive.ics.uci.edu/dataset/320/student+performance).
- [UCI Sentiment Labelled Sentences](https://archive.ics.uci.edu/dataset/331/sentiment+labelled+sentences).

## Canlı uygulama

https://mlnet.burakkarademir.dev
