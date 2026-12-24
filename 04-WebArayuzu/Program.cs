// ============================================================
//  UYGULAMANIN BAŞLANGIÇ DOSYASI
//  1) MVC + tahmin servisi (singleton) kurulur.
//  2) Final: EF Core (SQL Server) + tek GenericRepository<T> +
//     AutoMapper kayıtları hocanın CoreMVC düzenindeki gibi yapılır.
//  3) Açılışta veritabanı şeması hazırlanır (migration / InMemory).
// ============================================================

using System.Reflection;
using _04_WebArayuzu.Models;
using _04_WebArayuzu.Repositories;
using _04_WebArayuzu.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC altyapısı
builder.Services.AddControllersWithViews();

// Modelleri uygulama açılışında yükleyen servis (tek örnek)
builder.Services.AddSingleton<TahminServisi>();

// ---- Veritabanı: varsayılan SQL Server, test için UseInMemory=true ----
var useInMemory = builder.Configuration.GetValue<bool>("UseInMemory");

builder.Services.AddDbContext<AppDbContext>(secenek =>
{
    if (useInMemory)
        secenek.UseInMemoryDatabase("MLNetFinal");
    else
        secenek.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Tek repository: GenericRepository<T> bütün tablolarda kullanılır.
builder.Services.AddScoped(typeof(GenericRepository<>));

// AutoMapper: profil(lar) çalışan derlemeden taranır (hocanın kaydı).
builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

var app = builder.Build();

// Şemayı açılışta hazırla: gerçek SQL Server'da migration uygula,
// InMemory test modunda veritabanını oluştur. Hata olursa uygulama açılmaz.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (useInMemory)
        db.Database.EnsureCreated();
    else
        db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// Statik dosyalar: css, js ve model zip'leri
app.UseStaticFiles();

// Adres yönlendirme: /yakit -> YakitController
app.UseRouting();

// Varsayılan sayfa: Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
