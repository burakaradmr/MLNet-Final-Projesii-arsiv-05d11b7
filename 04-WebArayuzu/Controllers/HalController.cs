using AutoMapper;
using _04_WebArayuzu.Models;
using _04_WebArayuzu.Repositories;
using _04_WebArayuzu.Services;
using _04_WebArayuzu.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace _04_WebArayuzu.Controllers;

// ============================================================
//  HAL SATIŞ FİYATI CONTROLLER
//  Gerçek hal faturalarından öğrenilmiş model:
//    yalnızca ürün adı -> beklenen TL/kg
//  Kullanıcı gerçek fiyatı da girerse "ucuza mı gitti" uyarısı çıkar.
//  Final: beklenen fiyat üretildiyse tahmin veritabanına kaydedilir.
// ============================================================

public class HalController : Controller
{
    private readonly TahminServisi _tahmin;
    private readonly GenericRepository<TahminKaydi> _kayitRepo;
    private readonly IMapper _mapper;

    // Formdaki ürün listesi (veri setindeki ürünler)
    public static readonly string[] Urunler = { "KEREVIZ", "KARALAHANA", "PIRASA", "BROKOLI", "KARNABAHAR", "BEYAZ LAHANA" };

    public HalController(TahminServisi tahmin, GenericRepository<TahminKaydi> kayitRepo, IMapper mapper)
    {
        _tahmin = tahmin;
        _kayitRepo = kayitRepo;
        _mapper = mapper;
    }

    // GET /Hal
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Aktif"] = "hal";
        return View(new HalFormu { Sevkiyat = _tahmin.BugunkuSevkiyat() });
    }

    // POST /Hal
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(HalFormu form)
    {
        ViewData["Aktif"] = "hal";
        form.Sevkiyat = _tahmin.BugunkuSevkiyat();

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        // Model tahmini: beklenen TL/kg
        float? beklenenOlası = _tahmin.HalTahmin(form.Urun);
        if (!beklenenOlası.HasValue)
        {
            form.Uyari = "Bu ürün için geçmiş satış verisi yok. Fiyat tahmini üretilemez.";
            form.TahminYapildi = true;
            return View(form);
        }
        float beklenen = beklenenOlası.Value;
        form.BeklenenFiyat = beklenen;
        form.TahminiGelir = beklenen * form.Kg;

        // Kullanıcı gerçek fiyatı girdiyse anomali kontrolü yap.
        // Konsol projesindeki kuralın aynısı: beklenenin %20 altı = uyarı.
        if (form.GercekFiyat.HasValue)
        {
            float gercek = form.GercekFiyat.Value;
            if (gercek < beklenen * 0.80f)
            {
                float sapma = (1 - gercek / beklenen) * 100;
                form.Uyari = $"UYARI: Bu fiyat beklenenin %{sapma:F0} altında. Mal ucuza gidiyor olabilir.";
            }
        }

        form.TahminYapildi = true;

        var girdi = $"{form.Urun} · {form.Kg:F0} kg" +
                    (form.GercekFiyat.HasValue ? $" · gerçek {form.GercekFiyat:F2} TL/kg" : "");
        var sonuc = $"Beklenen {beklenen:F2} TL/kg · tahmini gelir {form.TahminiGelir:F2} TL" +
                    (string.IsNullOrEmpty(form.Uyari) ? "" : " · " + form.Uyari);

        var kayit = _mapper.Map<TahminKaydi>(new TahminKaydiModel
        {
            Tur = "Hal Fiyatı",
            Girdi = girdi,
            Sonuc = sonuc,
            IsActive = true,
            Created = DateTime.Now,
            Updated = DateTime.Now
        });
        await _kayitRepo.AddAsync(kayit);

        return View(form);
    }
}
