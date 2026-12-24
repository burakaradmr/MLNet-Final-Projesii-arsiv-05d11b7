using AutoMapper;
using _04_WebArayuzu.Models;
using _04_WebArayuzu.Repositories;
using _04_WebArayuzu.Services;
using _04_WebArayuzu.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace _04_WebArayuzu.Controllers;

// ============================================================
//  DUYGU ANALİZİ CONTROLLER
//  Kullanıcı İngilizce bir yorum yazar; model olumlu/olumsuz der.
//  Final: başarılı tahmin AutoMapper + GenericRepository ile kaydedilir.
// ============================================================

public class DuyguController : Controller
{
    private readonly TahminServisi _tahmin;
    private readonly GenericRepository<TahminKaydi> _kayitRepo;
    private readonly IMapper _mapper;

    public DuyguController(TahminServisi tahmin, GenericRepository<TahminKaydi> kayitRepo, IMapper mapper)
    {
        _tahmin = tahmin;
        _kayitRepo = kayitRepo;
        _mapper = mapper;
    }

    // GET /Duygu
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Aktif"] = "duygu";
        return View(new DuyguFormu());
    }

    // POST /Duygu
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DuyguFormu form)
    {
        ViewData["Aktif"] = "duygu";

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var (olumlu, guven) = _tahmin.DuyguTahmin(form.Yorum);

        form.Olumlu = olumlu;
        form.Guven = guven;
        form.TahminYapildi = true;

        // Girdi sütunu 500 karakter: uzun yorumu kısaltarak kaydediyoruz.
        var yorum = form.Yorum.Length > 480 ? form.Yorum[..480] + "…" : form.Yorum;
        var kayit = _mapper.Map<TahminKaydi>(new TahminKaydiModel
        {
            Tur = "Duygu Analizi",
            Girdi = yorum,
            Sonuc = $"{(olumlu ? "Olumlu" : "Olumsuz")} · güven %{guven * 100:F0}",
            IsActive = true,
            Created = DateTime.Now,
            Updated = DateTime.Now
        });
        await _kayitRepo.AddAsync(kayit);

        return View(form);
    }
}
