using AutoMapper;
using _04_WebArayuzu.Models;
using _04_WebArayuzu.Repositories;
using _04_WebArayuzu.Services;
using _04_WebArayuzu.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace _04_WebArayuzu.Controllers;

// ============================================================
//  SINAV NOTU CONTROLLER
//  Girdi : studytime, failures, higher, absences, G1, G2
//  Çıktı : G3 tahmini (0-20 ve 0-100 karşılığı)
//
//  Model 0-20 ölçeğiyle eğitildiği için formda girilen 0-100 notlar
//  burada 0-20'ye çevrilir; tahmin sonucu tekrar 100'lük ölçekte gösterilir.
//  Final: başarılı tahmin AutoMapper + GenericRepository ile kaydedilir.
// ============================================================

public class NotController : Controller
{
    private readonly TahminServisi _servis;
    private readonly GenericRepository<TahminKaydi> _kayitRepo;
    private readonly IMapper _mapper;

    public NotController(TahminServisi servis, GenericRepository<TahminKaydi> kayitRepo, IMapper mapper)
    {
        _servis = servis;
        _kayitRepo = kayitRepo;
        _mapper = mapper;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Aktif"] = "not";
        return View(new NotFormu());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(NotFormu form)
    {
        ViewData["Aktif"] = "not";

        if (!ModelState.IsValid) return View(form);

        var ogrenci = new Ogrenci
        {
            studytime = form.Studytime,
            failures = form.Failures,
            higher = form.Higher ? 1f : 0f,
            absences = form.Absences,
            G1 = form.G1 / 5f,   // 0-100 -> 0-20
            G2 = form.G2 / 5f
        };

        float tahmin = _servis.NotTahmin(ogrenci);

        form.TahminiG3 = tahmin;
        form.TahminiYuzluk = tahmin * 5f;
        form.TahminYapildi = true;

        // ViewModel -> entity dönüşümü AutoMapper (MapProfile) ile yapılır.
        var kayit = _mapper.Map<TahminKaydi>(new TahminKaydiModel
        {
            Tur = "Sınav Notu",
            Girdi = $"Çalışma {form.Studytime} · Başarısızlık {form.Failures} · Devamsızlık {form.Absences} · G1 {form.G1:F0} · G2 {form.G2:F0}",
            Sonuc = $"G3 {tahmin:F1}/20 ({tahmin * 5f:F0}/100)",
            IsActive = true,
            Created = DateTime.Now,
            Updated = DateTime.Now
        });
        await _kayitRepo.AddAsync(kayit);

        return View(form);
    }
}
