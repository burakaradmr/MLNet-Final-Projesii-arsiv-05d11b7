using System.ComponentModel.DataAnnotations;

namespace _04_WebArayuzu.Models;

// ============================================================
//  TAHMİN KAYDI (veritabanı tablosu)
//  Yapılan her başarılı tahmin bu tabloya bir satır olarak yazılır:
//    Tur    : hangi sayfa (Sınav Notu / Duygu Analizi / Hal Fiyatı)
//    Girdi  : formdan gelen değerlerin kısa özeti
//    Sonuc  : modelin ürettiği tahmin
// ============================================================

public class TahminKaydi : BaseEntity
{
    [MaxLength(40)]
    public string Tur { get; set; } = "";

    [MaxLength(500)]
    public string Girdi { get; set; } = "";

    [MaxLength(300)]
    public string Sonuc { get; set; } = "";
}
