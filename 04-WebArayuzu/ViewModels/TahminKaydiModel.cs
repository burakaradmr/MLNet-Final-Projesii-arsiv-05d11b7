using System.ComponentModel.DataAnnotations;

namespace _04_WebArayuzu.ViewModels;

// ============================================================
//  TAHMİN KAYDI VIEWMODEL'I
//  Veritabanı entity'si (TahminKaydi) ile ekranda gösterilen
//  model ayrı tutulur; dönüşümü AutoMapper (MapProfile) yapar.
// ============================================================

public class TahminKaydiModel : BaseModel
{
    [Display(Name = "Tür")]
    public string Tur { get; set; } = "";

    [Display(Name = "Girdi")]
    public string Girdi { get; set; } = "";

    [Display(Name = "Sonuç")]
    public string Sonuc { get; set; } = "";
}
