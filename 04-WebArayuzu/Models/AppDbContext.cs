using Microsoft.EntityFrameworkCore;

namespace _04_WebArayuzu.Models;

// ============================================================
//  VERİTABANI BAĞLAMASI (EF Core)
//  Tek tablo: TahminKayitlari.
//  Bağlantı dizesi appsettings.json -> ConnectionStrings:DefaultConnection.
//  Test için UseInMemory=true verilirse bellek içi veritabanı kullanılır.
// ============================================================

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TahminKaydi> TahminKayitlari { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TahminKaydi>(varlik =>
        {
            varlik.ToTable("TahminKayitlari");
            varlik.Property(x => x.Tur).IsRequired().HasMaxLength(40);
            varlik.Property(x => x.Girdi).IsRequired().HasMaxLength(500);
            varlik.Property(x => x.Sonuc).IsRequired().HasMaxLength(300);
            varlik.HasIndex(x => x.Created);
        });
    }
}
